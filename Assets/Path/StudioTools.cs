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
                clock.text = $"{tick / 24:0.00} / {C.duration / 24f:0.00} s";
        }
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
            for (int j = 0; j < 4; j++)
            {
                var v = new Vector3((j % 2 - .5f) * size.x * Unit, -.016f, (j / 2 - .5f) * size.z * Unit);
                var basePoint = new Vector3(v.x * .55f, -.7f, v.z * .55f);
                var strand = Solid(world, (basePoint + v) * .5f, new Vector3(.003f, .003f, (v - basePoint).magnitude), 6);
                strand.localRotation = Quaternion.LookRotation(v - basePoint);
            }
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
            Panel("Model", -1.05f, 1.56f, -.28f, .59f, .88f, -31);
            Row(.203f, .526f, new[] { "Brush", "Erase", "Select" }, i => tool = i, tool);
            Row(.096f, .526f, new[] { "Voxel", "Box", "Ball", "Tube" }, i => { shape = i; tool = 0; }, shape);
            Row(-.011f, .52f, new[] { "Layer", "Surface", "Free" }, i => mode = i, mode);
            Row(-.118f, .52f, new[] { "Down", mode == 2 ? $"{range:F1} m" : "Y " + layer, "Up" }, i =>
            {
                if (mode == 2)
                    range = Mathf.Clamp(range + (i - 1) * .1f, .2f, 3.8f);
                else
                    layer = Mathf.Clamp(layer + i - 1, 0, size.y - 1);
            });
            Row(-.227f, .5f, new[] { "Turn L", "Turn R" }, i => yaw += i == 0 ? -15 : 15);
            Row(-.333f, .49f, new[] { "Undo", "Redo" }, i => { session.History(i == 1); tick = 0; preview = false; });
            Panel("", 1.05f, 1.56f, -.28f, .59f, .88f, 31);
            Row(.339f, .48f, new[] { "Color", "Objects", "Edit" }, i => tab = i, tab);
            var part = Current;
            if (tab == 0)
            {
                for (int i = 0; i < 14; i++)
                {
                    int j = i;
                    Button(i == color ? "*" : "", ((i % 4) - 1.5f) * .118f, .203f - (i / 4) * .123f, .109f, () => color = j, false, .107f, i);
                }
                Button("Apply to selection", 0, -.303f, .45f, () => { if (part != null) session.Change(() => part.color = color); });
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
            panel = Node("Shelf actions", ui, new Vector3(1.74f, 1.51f, -.43f));
            panel.localRotation = Quaternion.Euler(0, 57, 0);
            for (int i = 0; i < 3; i++)
            {
                int j = i;
                Solid(panel, new Vector3(0, .16f - i * .16f, .12f), new Vector3(.637f, .15f, .23f), new[] { 4, 7, 10 }[i]);
                Button(new[] { "SAVE", anim ? "MODEL" : "ANIMATE", "EXIT" }[i], 0, .16f - i * .16f, .55f, () =>
                {
                    if (j == 0)
                        Save();
                    else if (j == 2)
                        Navigate(() => Go("welcome"));
                    else
                        Navigate(() => { anim = !anim; preview = anim; tick = 0; Go("work"); });
                }, false, .116f, 13);
            }
            Button(D.projectName + (session.dirty ? " *" : ""), 0, -.325f, .6f, () => Type("rename", D.projectName));
            if (XRSettings.isDeviceActive)
                for (int j = 0; j < 2; j++)
                {
                    panel = wrists[j] = Node("Wrist", ui, Vector3.down * 10);
                    if (j == 0)
                        Row(0, .27f, new[] { "Model", "Edit", "Color" }, i => { tab = i == 1 ? 2 : 0; if (i == 0) tool = 0; }, -1, .04f);
                    else
                        Row(0, .21f, new[] { "Undo", "Redo" }, i => session.History(i == 1), -1, .04f);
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
