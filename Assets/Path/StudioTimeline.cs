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
            Vector3 reference = new Vector3(0, 1.58f, -2.62f);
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
            Panel("", 0, .775f, -.76f, 1.52f, .407f, 0, 24);
            BringForward();
            panel.name = "Animation Timeline";
            Label("<b>Animation Timeline</b>", 0, .126f, .55f, .071f, .054f);
            Button("v", .705f, .124f, .065f, () => folded = true, false, .066f);
            Button("<", -.705f, .124f, .065f, () => Seek(tick - 1), false, .066f);
            Button(">", .705f, -.124f, .065f, () => Seek(tick + 1), false, .066f);
            Plate(0, -.128f, .34f, .074f, -.002f, 12);
            Plate(0, -.128f, .334f, .067f, -.005f, 2);
            clock = Label("", 0, -.128f, .307f, .058f, .038f);
            bool playButton = !playing;
            Icon("Previous", -.592f, .124f, .077f, () => KeyCommand(0));
            Icon(playing ? "Pause" : "Play", -.506f, .124f, .077f, () => { if (tick >= C.duration) tick = 0; preview = true; playing = playButton; });
            Icon("Stop", -.42f, .124f, .077f, () => Seek(0));
            Icon("Next", -.334f, .124f, .077f, () => KeyCommand(4));
            Icon("Set key", .353f, .124f, .082f, () => KeyCommand(1));
            Icon("Copy +1", .444f, .124f, .082f, () => KeyCommand(2));
            Icon("Delete key", .535f, .124f, .082f, () => KeyCommand(3));
            rail = Button("", 0, 0, 1.25f, () => { }, false, .013f);
            rail.GetComponent<BoxCollider>().size = new Vector3(1.25f, .088f, .012f);
            rail.GetComponent<Renderer>().sharedMaterial = mats[13];
            for (int j = 0; j <= 16; j++)
            {
                float x = (j / 16f - .5f) * 1.25f;
                Solid(panel, new Vector3(x, 0, -.009f), new Vector3(.005f, j % 4 == 0 ? .049f : .021f, .005f), j % 4 == 0 ? 0 : 12);
                if (j % 4 == 0)
                    Label((C.duration * j / 384f).ToString("F2"), x, -.054f, .183f, .04f, .031f);
            }
            needle = Solid(panel, Vector3.zero, new Vector3(.006f, .088f, .006f), 4);
            foreach (var k in C.keys.Where(k => k.target == selected))
            {
                float x = 1.25f * k.tick / C.duration - .625f;
                var mark = Solid(panel, new Vector3(x, 0, -.015f), Vector3.one * .034f, 4, PrimitiveType.Cube, true);
                mark.localRotation = Quaternion.Euler(0, 0, 45);
                actions[mark] = () => Seek(k.tick);
            }
            void KeyCommand(int i)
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
            }
            Panel("Clips", -.999f, .788f, -.912f, .573f, .53f, -32, 22);
            BringForward();
            clipOffset = Mathf.Clamp(clipOffset, 0, Math.Max(0, D.clips.Count - 2));
            int n = 0;
            foreach (var c in D.clips.Skip(clipOffset).Take(2))
            {
                float y = .081f - .088f * n++;
                var row = Button("", -.035f, y, .36f, () => { D.active = D.clips.IndexOf(c); tick = 0; preview = true; }, false, .074f);
                row.name = c.name;
                Label(c.name, -.035f, y, .33f, .068f, .041f, c == C ? 4 : 13);
            }
            Button("^", .18f, .081f, .063f, () => clipOffset--, false, .068f);
            Button("v", .18f, -.007f, .063f, () => clipOffset++, false, .068f).name = "Scroll clips";
            for (int j = 0; j < 4; j++)
            {
                int command = j;
                Icon(new[] { "Add", "Name", "Copy", "Del" }[j], (j - 1.5f) * .104f, -.143f, .084f, () => ClipCommand(command));
            }
            void ClipCommand(int i)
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
            }
            Panel("Settings", .999f, .788f, -.912f, .573f, .53f, 32, 22);
            BringForward();
            void Setting(string name, float y, string value, Action<int> change)
            {
                Label(name, -.109f, y, .237f, .062f, .035f);
                Button("-", .04f, y, .052f, () => change(-1), false, .059f);
                Label(value, .121f, y, .098f, .06f, .034f, 7);
                Button("+", .202f, y, .052f, () => change(1), false, .059f);
            }
            Setting("Duration", .112f, C.duration / 24 + "s", d => session.Change(() => C.duration += 24 * d));
            Setting("Playback Speed", .041f, C.speed + "x", d => session.Change(() => C.speed += .25f * d));
            Label("Interpolation", 0, -.023f, .356f, .053f, .036f);
            Row(-.083f, .468f, new[] { "Step", "Linear", "Smooth" }, i => session.Change(() => C.curve = i), C.curve, .058f);
            Label("Loop Animation", -.064f, -.176f, .311f, .061f, .037f);
            Button(C.loop ? "ON" : "OFF", .156f, -.176f, .109f, () => session.Change(() => C.loop = !C.loop), C.loop, .06f);
        }
    }
}
