using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Hands;
using UnityEngine.XR;
namespace PixelPath
{
    public partial class Studio : MonoBehaviour
    {
        string page = "welcome", entry = "", purpose = "", message = "", selected = "", saved = "";
        bool upper = true, anim, playing, preview;
        string anchor;
        bool groupEdit;
        bool Grouped(Part p) => !string.IsNullOrEmpty(p.group);
        bool Included(Part p) => p.id == selected || groupEdit && !anim && Grouped(p) && p.group == Current?.group;
        void Link(Part p)
        {
            if (anchor == null || D.parts.All(q => q.id != anchor))
            {
                anchor = p.id;
                message = "Select another object, then Join";
                return;
            }
            var first = D.parts.Find(q => q.id == anchor);
            if (first == p)
            {
                anchor = null;
                return;
            }
            session.Change(() =>
            {
                string group = Grouped(first) ? first.group : Guid.NewGuid().ToString("N");
                first.group = group;
                p.group = group;
            });
            groupEdit = true;
            anchor = null;
        }
        int offset, clipOffset, listOffset, axis, operation, shape, tool, color = 7, mode, layer, tab;
        float tick, yaw, range = 1.6f;
        Vector3Int dims = new(16, 16, 16);
        Session session = new();
        Document D => session.doc;
        Part Current => D?.parts.Find(p => p.id == selected);
        Take C => D.Clip;
        Action pending;
        void Go(string next)
        {
            page = next;
            playing = false;
            message = "";
            offset = 0;
        }
        void Type(string reason, string start = "")
        {
            purpose = reason;
            entry = start;
            Go("keyboard");
        }
        void Save()
        {
            D.Save(Document.Root);
            saved = session.Snapshot();
            session.dirty = false;
            message = "Saved " + D.projectName;
        }
        void Navigate(Action action)
        {
            if (session.dirty)
            {
                pending = action;
                Go("confirm");
            }
            else
                action();
        }
        void Open(Document doc, bool fresh)
        {
            session = new Session { doc = doc, dirty = fresh };
            folded = false;
            saved = session.Snapshot();
            anchor = null;
            groupEdit = false;
            selected = doc.parts.FirstOrDefault()?.id;
            layer = tool = shape = mode = tab = listOffset = clipOffset = 0;
            tick = yaw = 0;
            preview = anim;
            Go("work");
        }
        void Menu()
        {
            switch (page)
            {
                case "welcome":
                    Panel("", 0, 1.56f, -.21f, 1.14f, .72f);
                    Label("<b>WELCOME!</b>", 0, .178f, .96f, .15f, .12f);
                    Label("<i>Design your models.\nBring them to life.</i>", 0, 0, .92f, .19f, .065f);
                    Button("GET STARTED", 0, -.2f, .63f, () => Go("modules"), true, .122f);
                    Geometry(panel, new[] { new Vector3(-.292f, -.175f, -.01f), new Vector3(-.253f, -.2f, -.01f), new Vector3(-.292f, -.225f, -.01f) }, new[] { 0, 1, 2 }, 13, true);
                    break;
                case "modules":
                case "model":
                    bool first = page == "modules";
                    Panel(first ? "CHOOSE A MODULE" : "MODELING", 0, 1.55f, -.18f, 1.2f, .73f);
                    Button(first ? "MODELING" : "NEW PROJECT", 0, .1f, .77f, () => { anim = false; if (first) Go("model"); else Type("new"); }, false, .11f);
                    Button(first ? "ANIMATION" : "LOAD PROJECT", 0, -.048f, .77f, () => { anim = first; Go("browser"); }, false, .11f);
                    Button("BACK", 0, -.225f, .39f, () => Go(first ? "welcome" : "modules"));
                    break;
                case "browser":
                    Panel("MY PROJECTS", 0, 1.53f, -.13f, 1.48f, 1);
                    var list = new List<Document>();
                    int bad = 0;
                    try
                    {
                        Directory.CreateDirectory(Document.Root);
                        foreach (var file in Directory.GetFiles(Document.Root, "project.pxp", SearchOption.AllDirectories))
                        {
                            try
                            {
                                var d = Document.Read(file);
                                Document.Check(Path.GetFileName(Path.GetDirectoryName(file)) == d.projectId);
                                list.Add(d);
                            }
                            catch { bad++; }
                        }
                    }
                    catch (Exception e) { message = e.Message; }
                    if (bad > 0)
                        message = bad + " unreadable projects skipped";
                    if (list.Count == 0)
                        Label("Create a model in Modeling first", 0, 0, 1.15f, .11f);
                    int row = 0;
                    foreach (var item in list.OrderByDescending(x => x.savedAtUtc).Skip(offset).Take(4))
                    {
                        Button(item.projectName + "    " + item.savedAtUtc?.Split('T')[0], 0, .20f - row++ * .123f, 1.18f, () =>
                        {
                            if (anim && item.parts.Count == 0)
                                message = "Add objects in Modeling first";
                            else
                                Open(item, false);
                        }, false, .098f);
                    }
                    Row(-.354f, 1, new[] { "Prev", "BACK", "Next" }, i => { if (i == 1) Go(anim ? "modules" : "model"); else if (i == 0) offset = Math.Max(0, offset - 4); else if (offset + 4 < list.Count) offset += 4; });
                    break;
                case "keyboard":
                    Panel("CHOOSE A NAME", 0, 1.52f, -.24f, 1.62f, .98f);
                    Label(entry + "_", 0, .22f, 1.34f, .09f, .063f, 7);
                    int r = 0;
                    foreach (var letters in new[] { "QWERTYUIOP", "ASDFGHJKL", "ZXCVBNM" })
                    {
                        string keys = upper ? letters : letters.ToLowerInvariant();
                        Row(.084f - r++ * .112f, .133f * keys.Length, keys.Select(ch => ch.ToString()).ToArray(), i => { if (entry.Length < 40) entry += keys[i]; }, -1, .097f);
                    }
                    Row(-.277f, 1.34f, new[] { "SHIFT", "SPACE", "BACK", "ENTER" }, i =>
                    {
                        if (i == 0)
                            upper = !upper;
                        if (i == 1 && entry.Length < 40)
                            entry += " ";
                        if (i == 2 && entry.Length > 0)
                            entry = entry.Substring(0, entry.Length - 1);
                        if (i != 3)
                            return;
                        entry = entry.Trim();
                        Document.Check(entry.Length > 0, "Enter a name");
                        if (purpose == "new")
                        {
                            Go("size");
                            return;
                        }
                        session.Change(() => { if (purpose == "clip") C.name = entry; else D.projectName = entry; });
                        Go("work");
                    }, upper ? 0 : -1, .092f);
                    Button("Cancel", 0, -.402f, .36f, () => Go(purpose == "new" ? "model" : "work"), false, .062f);
                    break;
                case "size":
                    Panel("GRID DIMENSIONS", 0, 1.55f, -.2f, 1.22f, .9f);
                    for (int i = 0; i < 3; i++)
                    {
                        int j = i;
                        float y = .166f - i * .145f;
                        Label(new[] { "Width", "Height", "Length" }[i] + "   " + dims[i], 0, y, .54f, .096f, .059f);
                        foreach (int s in new[] { -1, 1 })
                            Button(s < 0 ? "-" : "+", s * .4f, y, .154f, () => dims[j] = Mathf.Clamp(dims[j] + s, 1, 64), false, .105f);
                    }
                    Row(-.315f, .92f, new[] { "BACK", "CREATE" }, i => { if (i == 0) Go("keyboard"); else Open(new Document { dimensions = dims, projectName = entry }, true); }, 1, .11f);
                    break;
                case "confirm":
                    Panel("UNSAVED CHANGES", 0, 1.56f, -.2f, 1.24f, .51f);
                    Label("Save before leaving?", 0, .046f, .92f, .092f);
                    Row(-.11f, 1.02f, new[] { "Save", "Discard", "Cancel" }, i =>
                    {
                        if (i == 2)
                        {
                            Go("work");
                            return;
                        }
                        if (i == 0)
                            Save();
                        else
                            Open(JsonUtility.FromJson<Document>(saved), false);
                        pending();
                    }, 0, .1f);
                    break;
            }
        }
    }
}

