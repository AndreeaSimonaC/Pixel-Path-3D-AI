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
        float Unit => Mathf.Min(.075f, 1.52f / Mathf.Max(D.dimensions.x, D.dimensions.y, D.dimensions.z));
        Vector3 Origin => new Vector3((1 - D.dimensions.x) * .5f, .5f, (1 - D.dimensions.z) * .5f);
        Vector3 Center(Part p, Frame f) => Origin + f.position + (p.shape == 0 ? (f.scale - Vector3.one) * .5f : Vector3.zero);
        Frame Pose(Part p) => anim && preview ? C.Sample(p, tick) : p.pose;
        void Poses()
        {
            foreach (var p in D.parts)
            {
                var f = Pose(p);
                var t = objects[p.id];
                t.localPosition = Center(p, f);
                t.localRotation = Quaternion.Euler(f.angles);
                t.localScale = Vector3.Scale(f.scale, p.shape == 3 ? new Vector3(1, .5f, 1) : Vector3.one) * .975f;
            }
            if (needle)
                needle.localPosition = new Vector3(tick / C.duration * 1.25f - .625f, 0, -.024f);
            if (clock)
                clock.text = $"{tick / 24:0.00}s / {C.duration / 24f:0.00}s";
        }
        bool toolsClosed, propertiesClosed;
        void Workspace()
        {
            if (world)
            {
                world.gameObject.SetActive(false);
                Destroy(world.gameObject);
            }
            world = Node("Stage", transform, new Vector3(0, .98f, 0));
            world.localRotation = Quaternion.Euler(0, yaw, 0);
            board = Node("Cells", world, Vector3.zero);
            board.localScale = Vector3.one * Unit;
            var size = D.dimensions;
            Solid(board, new Vector3(0, -.045f, 0), new Vector3(size.x, .08f, size.z), 3);
            Solid(board, new Vector3(0, -.095f, 0), new Vector3(size.x, .02f, size.z), 6);
            var cone = new Vector3[8];
            var sides = new List<int>();
            for (int j = 0; j < 4; j++)
            {
                var v = new Vector3((j == 0 || j == 3 ? -.5f : .5f) * size.x * Unit, -.016f, (j < 2 ? -.5f : .5f) * size.z * Unit);
                cone[j] = v;
                cone[j + 4] = new Vector3(v.x * .48f, -.675f, v.z * .48f) + world.InverseTransformVector(Vector3.forward * .24f);
                int next = (j + 1) % 4;
                sides.AddRange(new[] { j, next, j + 4, next, next + 4, j + 4 });
            }
            var beam = Geometry(world, cone, sides.ToArray(), 6, true);
            beam.GetComponent<Renderer>().sharedMaterial = projection;
            beam.name = "Holographic projection";
            var dots = new List<Vector3>();
            var triangles = new List<int>();
            for (int x = 0; x < size.x; x++)
                for (int z = 0; z < size.z; z++)
                {
                    int n = dots.Count;
                    foreach (var v in new[] { Vector3.left, Vector3.forward, Vector3.right, Vector3.back })
                        dots.Add(new Vector3(x + Origin.x, layer + .01f, z + Origin.z) + v * .077f);
                    triangles.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
                }
            Geometry(board, dots.ToArray(), triangles.ToArray(), 11, true);
            if (!model)
                model = Node("Models", transform, world.position);
            model.gameObject.SetActive(true);
            model.rotation = world.rotation;
            model.localScale = board.localScale;
            var stale = new HashSet<string>(objects.Keys);
            foreach (var p in D.parts)
            {
                stale.Remove(p.id);
                if (!objects.TryGetValue(p.id, out var t))
                {
                    t = Solid(model, Vector3.zero, Vector3.one, p.color, new[] { PrimitiveType.Cube, PrimitiveType.Cube, PrimitiveType.Sphere, PrimitiveType.Cylinder }[p.shape], true);
                    objects[p.id] = t;
                    t.name = p.id;
                }
                t.GetComponent<Renderer>().sharedMaterial = objectPaint[p.color];
                bool highlight = Included(p);
                foreach (Transform edge in t)
                    edge.gameObject.SetActive(highlight);
                if (highlight && t.childCount == 0)
                    for (int j = 0; j < 3; j++)
                        foreach (float a in new[] { -.5f, .5f })
                            foreach (float b in new[] { -.5f, .5f })
                            {
                                var v = new Vector3();
                                v[(j + 1) % 3] = a;
                                v[(j + 2) % 3] = b;
                                var l = Vector3.one * .027f;
                                l[j] = 1.025f;
                                Solid(t, v, l, 10);
                            }
            }
            foreach (var id in stale)
            {
                objects[id].gameObject.SetActive(false);
                Destroy(objects[id].gameObject);
                objects.Remove(id);
            }
            if (toolsClosed)
            {
                panel = Node("Model handle", ui, new Vector3(-1.11f, 1.08f, -.48f));
                panel.localRotation = Quaternion.Euler(0, -31, 0);
                Button("Model", 0, 0, .32f, () => toolsClosed = false, false, .087f);
            }
            else
            {
                Panel("", -1.11f, 1.56f, -.48f, .693f, 1.04f, -31);
                panel.name = "Modeling tools";
                Button("-", .246f, .435f, .066f, () => toolsClosed = true, false, .068f).name = "Collapse tools";
                Label("<b>Model</b>", 0, .44f, .48f, .083f, .073f);
                string[] tools = { "Brush", "Erase", "Select" };
                for (int i = 0; i < 3; i++)
                {
                    int j = i;
                    float x = (j - 1) * .178f;
                    Button("", x, .326f, .159f, () => tool = j, j == tool, .119f).name = tools[j];
                    Symbol(tools[j], x, .348f, .068f);
                    Label(tools[j], x, .299f, .146f, .044f, .038f);
                }
                Label(shape == 0 ? "VOXEL GRID" : "FREE PLACEMENT", 0, .198f, .5f, .054f, .038f, 7);
                Row(.129f, .602f, new[] { "Voxel", "Box", "Ball", "Tube" }, i => { shape = i; tool = 0; }, shape, .074f);
                Label("PLACEMENT TARGET", 0, .043f, .5f, .049f, .035f, 12);
                Row(-.026f, .584f, new[] { "Layer", "Surface", "Free" }, i => mode = i, mode);
                Label(mode == 2 ? "DISTANCE" : "WORKING LAYER", 0, -.116f, .53f, .051f, .035f, 12);
                Row(-.191f, .552f, new[] { "Down", mode == 2 ? $"{range:F1} m" : "Y " + layer, "Up" }, i =>
                {
                    if (mode == 2)
                        range = Mathf.Clamp(range + (i - 1) * .1f, .2f, 3.8f);
                    else
                        layer = Mathf.Clamp(layer + i - 1, 0, size.y - 1);
                });
                Row(-.301f, .525f, new[] { "Turn L", "Turn R" }, i => yaw += i == 0 ? -15 : 15);
                Row(-.417f, .49f, new[] { "Undo", "Redo" }, i => { session.History(i == 1); tick = 0; preview = false; });
            }
            if (propertiesClosed)
            {
                panel = Node("Properties handle", ui, new Vector3(1.11f, 1.08f, -.48f));
                panel.localRotation = Quaternion.Euler(0, 31, 0);
                Button("Properties", 0, 0, .32f, () => propertiesClosed = false, false, .087f);
            }
            else
            {
                Panel("", 1.11f, 1.56f, -.48f, .693f, 1.04f, 31);
                panel.name = "Object properties";
                Button("-", .246f, .435f, .066f, () => propertiesClosed = true, false, .068f).name = "Collapse properties";
                Label("<b>" + new[] { "Color palette", "Hierarchy", "Transform" }[tab] + "</b>", -.021f, .44f, .444f, .079f, .066f);
                Row(.335f, .575f, new[] { "Color", "Objects", "Edit" }, i => tab = i, tab);
                var part = Current;
                if (tab == 0)
                {
                    for (int i = 0; i < 14; i++)
                    {
                        int j = i;
                        int slot = i < 4 ? i : i < 7 ? i + 1 : i < 10 ? i + 2 : i + 2;
                        float x = (slot % 4 - 1.5f) * .136f, y = .195f - slot / 4 * .128f;
                        Button("", x, y, .126f, () => color = j, false, .117f, i).name = "#" + palette[i];
                        if (i == color)
                            Stroke(x, y, .032f, .009f, i == 7 || i > 9 ? 3 : 13, new[] { -.8f, 0f, -.24f, -.48f, .79f, .58f });
                    }
                    Label("#" + palette[color], 0, -.294f, .46f, .067f, .05f, 12);
                    Button("Apply to selection", 0, -.403f, .488f, () => { if (part != null) session.Change(() => part.color = color); });
                }
                else if (tab == 1)
                {
                    listOffset = Mathf.Clamp(listOffset, 0, Math.Max(0, D.parts.Count - 1));
                    int n = 0;
                    foreach (var p in D.parts.Skip(listOffset).Take(5))
                    {
                        Button((Grouped(p) ? p.group.Substring(0, 3) + " / " : "") + new[] { "Voxel", "Box", "Sphere", "Cylinder" }[p.shape] + "  " + p.id.Substring(0, 5), 0, .211f - .102f * n++, .47f, () => { selected = p.id; tab = 2; }, p == part);
                    }
                    Row(-.327f, .46f, new[] { "Prev", "Next" }, i => listOffset = Mathf.Clamp(listOffset + (i == 0 ? -5 : 5), 0, Math.Max(0, D.parts.Count - 1)));
                }
                else if (part == null)
                    Label("Select an object", 0, 0, .49f, .12f);
                else
                {
                    Row(.217f, .51f, new[] { "Move", "Rotate", "Scale" }, i => operation = i, operation);
                    Row(.109f, .47f, new[] { "X", "Y", "Z" }, i => axis = i, axis);
                    var pose = Pose(part);
                    Label(new[] { pose.position, pose.angles, pose.scale }[operation].ToString("F1"), 0, 0, .49f, .076f);
                    Row(-.104f, .43f, new[] { "-", "+" }, i => Adjust(part, i * 2 - 1));
                    Button("Delete object", 0, -.207f, .45f, () => Remove(part));
                    if (!anim)
                        Row(-.324f, .49f, new[] { anchor == null ? "Link" : anchor == selected ? "Cancel" : "Join", groupEdit ? "Group" : "Single", "Leave" }, i =>
                        {
                            if (i == 0)
                                Link(part);
                            if (i == 1)
                                groupEdit = !groupEdit;
                            if (i == 2)
                                session.Change(() => part.group = null);
                        }, groupEdit ? 1 : -1, .067f);
                    if (anim)
                        Label("Edits set a key", 0, -.332f, .43f, .063f, .038f, 7);
                }
            }
            panel = Node("Shelf actions", ui, new Vector3(2.61f, 1.413f, -.519f));
            panel.localRotation = Quaternion.Euler(0, 54, 0);
            panel.localScale = Vector3.one * 1.23f;
            Solid(panel, new Vector3(0, -.271f, .15f), new Vector3(1.047f, .047f, .53f), 12);
            Solid(panel, new Vector3(0, -.303f, -.103f), new Vector3(1.047f, .014f, .021f), 4);
            for (int i = 0; i < 3; i++)
            {
                int j = i;
                int spine = new[] { 4, 8, 10 }[i];
                float y = .16f - i * .16f;
                Solid(panel, new Vector3(0, y, .163f), new Vector3(.82f, .146f, .31f), spine);
                Solid(panel, new Vector3(-.338f, y, 0), new Vector3(.127f, .134f, .044f), spine);
                for (int line = 0; line < 2; line++)
                    Solid(panel, new Vector3(-.372f + .062f * line, y, -.024f), new Vector3(.009f, .136f, .007f), 13);
                Button(new[] { "SAVE", anim ? "MODEL" : "ANIMATE", "EXIT" }[i], .06f, y, .666f, () =>
                {
                    switching = j == 1;
                    if (j == 0)
                        Save();
                    else if (j == 2)
                        Navigate(() => Go("welcome"));
                    else
                        Navigate(() => { anim = !anim; preview = anim; tick = 0; Go("work"); });
                }, false, .134f, 13);
            }
            Button(D.projectName + (session.dirty ? " *" : ""), 0, -.397f, .69f, () => Type("rename", D.projectName));
            if (XRSettings.isDeviceActive)
            {
                WristMenu(0);
                WristMenu(1);
            }
            if (anim)
                Timeline();
            Poses();
        }
        static Vector3 Abs(Vector3 x) => new Vector3(Mathf.Abs(x.x), Mathf.Abs(x.y), Mathf.Abs(x.z));
        void Adjust(Part p, int sign)
        {
            if (groupEdit && !anim && Grouped(p))
            {
                session.Change(() =>
                {
                    var pivot = p.pose.position;
                    float original = p.pose.scale[axis];
                    var parts = D.parts.Where(q => q.group == p.group).ToList();
                    bool gridGroup = parts.Any(q => q.shape == 0);
                    var direction = Vector3.zero;
                    direction[axis] = 1;
                    var turn = Quaternion.AngleAxis(sign * (gridGroup ? 90 : 15), direction);
                    foreach (var q in parts)
                    {
                        var v = q.pose;
                        if (operation == 0)
                            v.position += direction * sign * (gridGroup ? 1 : .25f);
                        if (operation == 1)
                        {
                            var center = Center(q, v) - Origin;
                            if (q.shape == 0)
                            {
                                v.scale = Vector3Int.RoundToInt(Abs(turn * v.scale));
                                v.position = Vector3Int.RoundToInt(pivot + turn * (center - pivot) - (v.scale - Vector3.one) * .5f);
                            }
                            else
                            {
                                v.position = pivot + turn * (v.position - pivot);
                                v.angles = (turn * Quaternion.Euler(v.angles)).eulerAngles;
                            }
                        }
                        if (operation == 2)
                        {
                            float change = sign * (gridGroup ? 1 : .25f);
                            float ratio = (original + change) / original;
                            v.scale[axis] += change;
                            v.position[axis] = pivot[axis] + (v.position[axis] - pivot[axis]) * ratio;
                            if (q.shape == 0)
                                v.position = Vector3Int.RoundToInt(v.position);
                        }
                        q.pose = v;
                    }
                });
                return;
            }
            var f = Pose(p);
            bool grid = p.shape == 0 && !anim;
            float step = grid ? 1 : .25f;
            if (operation == 0)
                f.position[axis] += step * sign;
            if (operation == 1)
            {
                f.angles[axis] += sign * (grid ? 90 : 15);
                if (grid)
                {
                    int i = (axis + 1) % 3, j = (axis + 2) % 3;
                    float a = f.scale[i];
                    f.scale[i] = f.scale[j];
                    f.scale[j] = a;
                    f.angles = Vector3.zero;
                }
            }
            if (operation == 2)
                f.scale[axis] += step * sign;
            session.Change(() => { if (anim) C.Put(p.id, Mathf.RoundToInt(tick), f); else p.pose = f; });
            preview = anim;
        }
        void Remove(Part p)
        {
            session.Change(() => { D.parts.Remove(p); foreach (var c in D.clips) c.keys.RemoveAll(k => k.target == p.id); });
            selected = "";
        }
    }
}
