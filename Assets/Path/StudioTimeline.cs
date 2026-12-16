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
        Transform rail;
        bool folded;
        void BringForward()
        {
            // Keep the wings ahead of the furthest rotated grid corner.
            Vector3 reference = new Vector3(0, 1.58f, -2.36f);
            panel.position = Vector3.Lerp(reference, panel.position, .63f);
            panel.localScale = Vector3.one * .63f;
        }
        void Seek(float t)
        {
            tick = Mathf.Clamp(t, 0, C.duration);
            preview = true;
            playing = false;
            Poses();
        }
        void Timeline()
        {
            tick = Math.Min(tick, C.duration);
            if (folded)
            {
                panel = Node("Timeline handle", ui, new Vector3(0, .88f, -.96f));
                Button("Show timeline", 0, 0, .53f, () => folded = false);
                return;
            }
            Panel("Animation Timeline", 0, .87f, -.66f, 1.42f, .49f, 0, 24);
            BringForward();
            Button("v", .64f, .156f, .056f, () => folded = true, false, .062f);
            clock = Label("", 0, .088f, .58f, .068f, .042f);
            bool playButton = !playing;
            Button(playing ? "Pause" : "Play", -.506f, .12f, .18f, () => { if (tick >= C.duration) tick = 0; preview = true; playing = playButton; });
            Button("Stop", .51f, .12f, .18f, () => Seek(0));
            rail = Button("", 0, 0, 1.25f, () => { }, false, .058f);
            needle = Solid(panel, Vector3.zero, new Vector3(.009f, .102f, .01f), 7);
            foreach (var k in C.keys.Where(k => k.target == selected))
            {
                float x = 1.25f * k.tick / C.duration - .625f;
                var mark = Solid(panel, new Vector3(x, 0, -.015f), Vector3.one * .034f, 4, PrimitiveType.Cube, true);
                mark.localRotation = Quaternion.Euler(0, 0, 45);
                actions[mark] = () => Seek(k.tick);
            }
            Row(-.137f, 1.23f, new[] { "Previous", "Set key", "Copy +1", "Delete key", "Next" }, i =>
            {
                var p = Current;
                Document.Check(p != null, "Select an object");
                int t = Mathf.RoundToInt(tick);
                var keys = C.keys.Where(k => k.target == selected).Select(k => k.tick);
                if (i == 0)
                {
                    Seek(keys.Where(k => k < tick).DefaultIfEmpty(0).Max());
                    return;
                }
                if (i == 4)
                {
                    Seek(keys.Where(k => k > tick).DefaultIfEmpty(C.duration).Min());
                    return;
                }
                if (i == 2)
                {
                    Document.Check(keys.Contains(t) && !keys.Contains(t + 1) && t < C.duration, "Select a key with a free next frame");
                    t++;
                }
                session.Change(() => { if (i == 3) C.keys.RemoveAll(k => k.target == selected && k.tick == t); else C.Put(selected, t, Pose(p)); });
                Seek(t);
            });
            Panel("Clips", -.969f, .87f, -.8f, .57f, .55f, -32, 22);
            BringForward();
            clipOffset = Mathf.Clamp(clipOffset, 0, Math.Max(0, D.clips.Count - 2));
            int n = 0;
            foreach (var c in D.clips.Skip(clipOffset).Take(2))
            {
                Button(c.name, 0, .101f - .084f * n++, .435f, () => { D.active = D.clips.IndexOf(c); tick = 0; preview = true; }, c == C, .069f);
            }
            Row(-.068f, .45f, new[] { "Prev", "Next" }, i => clipOffset += 2 * i - 1, -1, .063f);
            Row(-.176f, .51f, new[] { "Add", "Name", "Copy", "Del" }, i =>
            {
                if (i == 1)
                {
                    Type("clip", C.name);
                    return;
                }
                session.Change(() =>
                {
                    if (i == 3)
                    {
                        D.clips.Remove(C);
                        if (D.clips.Count == 0)
                            D.clips.Add(new Take());
                    }
                    else
                    {
                        var c = i == 0 ? new Take() : JsonUtility.FromJson<Take>(JsonUtility.ToJson(C));
                        c.id = Guid.NewGuid().ToString("N");
                        c.name = i == 0 ? "Clip " + (D.clips.Count + 1) : ("Copy " + C.name).Substring(0, Math.Min(40, 5 + C.name.Length));
                        D.clips.Add(c);
                    }
                    D.active = D.clips.Count - 1;
                });
                clipOffset = D.active - 1;
                tick = 0;
                preview = true;
            });
            Panel("Settings", .969f, .87f, -.8f, .57f, .55f, 32, 22);
            BringForward();
            Row(.104f, .475f, new[] { "-", C.duration / 24 + " sec", "+" }, i => session.Change(() => C.duration += 24 * (i - 1)), -1, .064f);
            Row(.024f, .475f, new[] { "-", C.speed + "x", "+" }, i => session.Change(() => C.speed += .25f * (i - 1)), -1, .064f);
            Row(-.059f, .5f, new[] { "Step", "Linear", "Smooth" }, i => session.Change(() => C.curve = i), C.curve, .064f);
            Button("Loop " + (C.loop ? "ON" : "OFF"), 0, -.16f, .36f, () => session.Change(() => C.loop = !C.loop), C.loop);
        }
    }
}

