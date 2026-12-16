using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace PixelPath
{
    [Serializable]
    public struct Frame
    {
        public Vector3 position, angles, scale;
        public static Frame At(Vector3 p) => new Frame { position = p, scale = Vector3.one };
        public bool Valid() => position.sqrMagnitude < 100000 && angles.sqrMagnitude < 1e10 && scale.sqrMagnitude < 10000 && Mathf.Min(scale.x, scale.y, scale.z) > 0;
    }
    [Serializable]
    public class Part
    {
        public string id = Guid.NewGuid().ToString("N");
        public string group;
        public int shape, color; // lattice, box, sphere, cylinder
        public Frame pose;
    }
    [Serializable]
    public class Key
    {
        public string target;
        public int tick;
        public Frame pose;
    }
    [Serializable]
    public class Take
    {
        public string id = Guid.NewGuid().ToString("N"), name = "Clip 1";
        public int duration = 120, curve = 1;
        public float speed = 1;
        public bool loop = true;
        public List<Key> keys = new();
        public void Put(string id, int t, Frame f)
        {
            keys.RemoveAll(k => k.target == id && k.tick == t);
            keys.Add(new Key { target = id, tick = t, pose = f });
        }
        public Frame Sample(Part p, float time)
        {
            Key a = null, b = null;
            foreach (var k in keys)
                if (k.target == p.id)
                {
                    if (k.tick <= time && (a == null || k.tick > a.tick))
                        a = k;
                    if (k.tick > time && (b == null || k.tick < b.tick))
                        b = k;
                }
            if (a == null)
                return b?.pose ?? p.pose;
            if (b == null || curve == 0)
                return a.pose;
            float t = (time - a.tick) / (b.tick - a.tick);
            if (curve == 2)
                t = Mathf.SmoothStep(0, 1, t);
            return new Frame
            {
                position = Vector3.Lerp(a.pose.position, b.pose.position, t),
                scale = Vector3.Lerp(a.pose.scale, b.pose.scale, t),
                angles = Quaternion.Slerp(Quaternion.Euler(a.pose.angles), Quaternion.Euler(b.pose.angles), t).eulerAngles
            };
        }
    }
    [Serializable]
    public class Document
    {
        public int formatVersion = 1;
        public string projectId = Guid.NewGuid().ToString("N"), projectName, savedAtUtc;
        public Vector3Int dimensions = new(16, 16, 16);
        public List<Part> parts = new();
        public List<Take> clips = new() { new Take() };
        public int active;
        public Take Clip => clips[active];
        public static void Check(bool ok, string msg = "Invalid project data")
        {
            if (!ok)
                throw new InvalidDataException(msg);
        }
        public void Validate()
        {
            Check(formatVersion == 1 && Guid.TryParseExact(projectId, "N", out _) && !string.IsNullOrWhiteSpace(projectName) && projectName.Length <= 40);
            for (int i = 0; i < 3; i++)
                Check(dimensions[i] >= 1 && dimensions[i] <= 64);
            var ids = new HashSet<string>();
            var cells = new HashSet<Vector3Int>();
            foreach (var p in parts)
            {
                Check(Guid.TryParseExact(p.id, "N", out _) && ids.Add(p.id) && p.shape >= 0 && p.shape <= 3 && p.color >= 0 && p.color < 14 && p.pose.Valid());
                Check(string.IsNullOrEmpty(p.group) || Guid.TryParseExact(p.group, "N", out _));
                if (p.shape != 0)
                    continue;
                var pos = Vector3Int.RoundToInt(p.pose.position);
                var size = Vector3Int.RoundToInt(p.pose.scale);
                for (int i = 0; i < 3; i++)
                    Check(pos[i] == p.pose.position[i] && size[i] == p.pose.scale[i] && size[i] >= 1 && size[i] <= 4 && pos[i] >= 0 && pos[i] + size[i] <= dimensions[i], "Outside grid or size limits");
                for (int x = 0; x < size.x; x++)
                    for (int y = 0; y < size.y; y++)
                        for (int z = 0; z < size.z; z++)
                            Check(cells.Add(pos + new Vector3Int(x, y, z)), "Cell occupied");
            }
            Check(active >= 0 && active < clips.Count);
            var clipIds = new HashSet<string>();
            foreach (var c in clips)
            {
                Check(Guid.TryParseExact(c.id, "N", out _) && clipIds.Add(c.id) && c.duration >= 24 && c.duration <= 14400 && c.speed >= .25f && c.speed <= 4 && c.curve >= 0 && c.curve <= 2 && !string.IsNullOrWhiteSpace(c.name));
                var seen = new HashSet<(string, int)>();
                foreach (var k in c.keys)
                    Check(ids.Contains(k.target) && seen.Add((k.target, k.tick)) && k.tick >= 0 && k.tick <= c.duration && k.pose.Valid(), "Invalid key or duration");
            }
        }
        public static string Root => Application.isEditor ? "LocalProjects/Path" : Path.Combine(Application.persistentDataPath, "Projects");
        public static Document Read(string path)
        {
            var d = JsonUtility.FromJson<Document>(File.ReadAllText(path));
            d.Validate();
            return d;
        }
        public void Save(string root)
        {
            Validate();
            savedAtUtc = DateTime.UtcNow.ToString("O");
            string dir = Directory.CreateDirectory(Path.Combine(root, projectId)).FullName;
            string dest = Path.Combine(dir, "project.pxp"), tmp = dest + ".tmp";
            File.WriteAllText(tmp, JsonUtility.ToJson(this));
            Read(tmp);
            if (File.Exists(dest))
                File.Replace(tmp, dest, null);
            else
                File.Move(tmp, dest);
        }
    }
    public class Session
    {
        public Document doc;
        public bool dirty;
        // Store only the changed range of serialized data. The active clip is navigation
        // state, so keep it out of the byte offsets used for patches.
        struct Delta
        {
            public int start, beforeClip, afterClip;
            public string before, after;
            public Delta(string a, string b, int oldIndex, int newIndex)
            {
                beforeClip = oldIndex;
                afterClip = newIndex;
                int n = Math.Min(a.Length, b.Length), end = 0;
                start = 0;
                while (start < n && a[start] == b[start])
                    start++;
                while (end < n - start && a[a.Length - end - 1] == b[b.Length - end - 1])
                    end++;
                before = a.Substring(start, a.Length - start - end);
                after = b.Substring(start, b.Length - start - end);
            }
            public string Apply(string s, bool forward)
            {
                var remove = forward ? before : after;
                Document.Check(s.Substring(start, remove.Length) == remove, "History mismatch");
                return s.Remove(start, remove.Length).Insert(start, forward ? after : before);
            }
        }
        readonly List<Delta> undo = new(), redo = new();
        public string Snapshot() => JsonUtility.ToJson(doc);
        string Content()
        {
            var timestamp = doc.savedAtUtc;
            int index = doc.active;
            try
            {
                doc.savedAtUtc = "";
                doc.active = 0;
                return Snapshot();
            }
            finally { doc.savedAtUtc = timestamp; doc.active = index; }
        }
        void Restore(string json, int index)
        {
            var restored = JsonUtility.FromJson<Document>(json);
            restored.active = index;
            restored.savedAtUtc = doc.savedAtUtc;
            restored.Validate();
            doc = restored;
        }
        public void Change(Action op)
        {
            string old = Content();
            int index = doc.active;
            try
            {
                op();
                doc.Validate();
            }
            catch { Restore(old, index); throw; }
            var current = Content();
            if (current == old)
                return;
            undo.Add(new Delta(old, current, index, doc.active));
            if (undo.Count > 40)
                undo.RemoveAt(0);
            redo.Clear();
            dirty = true;
        }
        public void History(bool forward)
        {
            var src = forward ? redo : undo;
            if (src.Count == 0)
                return;
            var change = src.Last();
            Restore(change.Apply(Content(), forward), forward ? change.afterClip : change.beforeClip);
            (forward ? undo : redo).Add(change);
            src.RemoveAt(src.Count - 1);
            dirty = true;
        }
    }
}
