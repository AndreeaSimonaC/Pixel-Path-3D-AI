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
            folded = toolsClosed = propertiesClosed = false;
            saved = session.Snapshot();
            anchor = null;
            groupEdit = false;
            selected = doc.parts.FirstOrDefault()?.id;
            layer = tool = shape = mode = tab = listOffset = clipOffset = 0;
            tick = yaw = 0;
            preview = anim;
            Go("work");
        }
        bool switching;
        void Menu()
        {
            switch (page)
            {
                case "welcome":
                    Panel("", 0, 1.67f, -.5f, 1.48f, .94f);
                    Label("<b>WELCOME!</b>", 0, .241f, 1.22f, .189f, .16f);
                    Label("<i>Design your models.\nBring them to life.</i>", 0, .021f, 1.1f, .207f, .072f);
                    Button("GET STARTED", 0, -.228f, .83f, () => Go("modules"), true, .154f);
                    Geometry(panel, new[] { new Vector3(-.351f, -.183f, -.014f), new Vector3(-.274f, -.228f, -.014f), new Vector3(-.351f, -.273f, -.014f) }, new[] { 0, 1, 2 }, 13, true);
                    break;
                case "modules":
                case "model":
                    bool first = page == "modules";
                    Panel(first ? "SELECT MODULE" : "SELECT PROJECT", 0, 1.62f, -.47f, 1.51f, .93f);
                    Button(first ? "MODELING" : "NEW PROJECT", 0, .115f, .94f, () => { anim = false; if (first) Go("model"); else Type("new"); }, false, .134f);
                    Button(first ? "ANIMATION" : "LOAD PROJECT", 0, -.071f, .94f, () => { anim = first; Go("browser"); }, false, .134f);
                    Button("BACK", 0, -.292f, .39f, () => Go(first ? "welcome" : "modules"));
                    break;
                case "browser":
                    Panel("MY PROJECTS", 0, 1.61f, -.48f, 1.62f, 1.1f);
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
                        float y = .21f - row++ * .139f;
                        Symbol("folder", -.469f, y, .079f);
                        Label(item.projectName, -.08f, y, .65f, .087f, .058f);
                        Label(item.savedAtUtc?.Split('T')[0] ?? "", .38f, y, .288f, .075f, .038f, 12);
                        Button("", 0, y, 1.104f, () =>
                        {
                            if (anim && item.parts.Count == 0)
                                message = "Add objects in Modeling first";
                            else
                                Open(item, false);
                        }, false, .113f).name = item.projectName + "    " + item.savedAtUtc?.Split('T')[0];
                    }
                    Icon("BACK", .623f, .402f, .096f, () => Go(anim ? "modules" : "model"), "back");
                    if (offset > 0)
                        Button("Prev", -.35f, -.391f, .24f, () => offset -= 4);
                    if (offset + 4 < list.Count)
                        Button("Next", .35f, -.391f, .24f, () => offset += 4);
                    Label($"{Math.Min(offset + 4, list.Count)} / {list.Count}", 0, -.39f, .31f, .08f);
                    break;
                case "keyboard":
                    Panel("CHOOSE A NAME", 0, 1.56f, -.5f, 1.82f, 1.18f);
                    Plate(0, .255f, 1.29f, .126f, -.002f, 12);
                    Plate(0, .255f, 1.28f, .116f, -.004f, 3);
                    Label(entry + "_", 0, .255f, 1.21f, .1f, .067f, 13);
                    int r = 0;
                    foreach (var letters in new[] { "QWERTYUIOP", "ASDFGHJKL", "ZXCVBNM" })
                    {
                        string keys = upper ? letters : letters.ToLowerInvariant();
                        Row(.09f - r++ * .122f, .142f * keys.Length, keys.Select(ch => ch.ToString()).ToArray(), i => { if (entry.Length < 40) entry += keys[i]; }, -1, .097f);
                    }
                    Row(-.334f, 1.414f, new[] { "SHIFT", "SPACE", "BACK", "ENTER" }, i =>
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
                    Icon("Cancel", .724f, .437f, .1f, () => Go(purpose == "new" ? "model" : "work"), "back");
                    Label(entry.Length + " / 40", 0, -.465f, .45f, .069f, .043f, 12);
                    break;
                case "size":
                    Panel("CANVAS SIZE", 0, 1.58f, -.44f, 1.46f, 1f);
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
                    Panel(switching ? (anim ? "SAVE AND GO TO MODELING?" : "SAVE AND GO TO ANIMATION?") : "UNSAVED CHANGES", 0, 1.56f, -.42f, 1.59f, .69f);
                    Label(switching ? D.projectName : "Save before leaving?", 0, .046f, .92f, .092f);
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
