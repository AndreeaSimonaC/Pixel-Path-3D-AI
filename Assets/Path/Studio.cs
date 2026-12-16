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
        [Serializable]
        class Room
        {
            public Group[] groups;
        }
        [Serializable]
        class Group
        {
            public int color; public Vector3[] points; public int[] indices;
        }
        readonly string[] palette = "287CAB 064059 042432 071B23 DB2B91 C71980 941F67 75DF95 2CAD24 0F500B FFC400 789DA7 96BBC7 E4F4F9".Split(' ');
        Material[] mats = new Material[14];
        Color[] ink = new Color[14];
        public Material surface;
        void OnDestroy()
        {
            foreach (var m in disposable)
                if (m)
                    Destroy(m);
            foreach (var m in mats)
                if (m)
                    Destroy(m);
            foreach (var m in objectPaint)
                if (m)
                    Destroy(m);
        }
        Transform ui, world, board, panel, cursor, needle, model;
        Material[] objectPaint = new Material[15];
        Camera eye;
        TextMeshPro clock, status;
        Dictionary<Transform, Action> actions = new();
        Dictionary<string, Transform> objects = new();
        List<Mesh> disposable = new();
        Transform Node(string label, Transform parent, Vector3 position)
        {
            var t = new GameObject(label).transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            return t;
        }
        Transform Solid(Transform parent, Vector3 pos, Vector3 size, int color, PrimitiveType type = PrimitiveType.Cube, bool hit = false)
        {
            var t = GameObject.CreatePrimitive(type).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localScale = size;
            t.GetComponent<Renderer>().sharedMaterial = mats[color];
            t.GetComponent<Collider>().enabled = hit;
            return t;
        }
        Transform Geometry(Transform parent, Vector3[] points, int[] indices, int color, bool temp = false)
        {
            var mesh = new Mesh { vertices = points, triangles = indices };
            mesh.RecalculateNormals();
            if (temp)
                disposable.Add(mesh);
            var t = Node("Surface", parent, Vector3.zero);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = mats[color];
            return t;
        }
        void Start()
        {
            eye = Camera.main;
            if (XRSettings.isDeviceActive)
            {
                var displays = new List<XRInputSubsystem>();
                SubsystemManager.GetSubsystems(displays);
                foreach (var sub in displays)
                    if (sub.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor))
                        eye.transform.parent.localPosition = new Vector3(0, 0, -2.36f);
            }
            for (int i = 0; i < 14; i++)
            {
                ColorUtility.TryParseHtmlString("#" + palette[i], out ink[i]);
                mats[i] = new Material(surface);
                mats[i].color = ink[i];
                objectPaint[i] = new Material(Resources.Load<Shader>("Facets"));
                objectPaint[i].color = ink[i];
            }
            objectPaint[14] = new Material(objectPaint[13]) { color = new Color(1f, .76f, .56f) };
            foreach (var g in JsonUtility.FromJson<Room>(Resources.Load<TextAsset>("Studio").text).groups)
                Geometry(transform, g.points, g.indices, g.color);
            panel = Node("Brand", transform, new Vector3(2.36f, 1.87f, 1.78f));
            panel.localRotation = Quaternion.Euler(0, 39, 0);
            Label("<b>PIXEL\nPATH <color=#DB2B91>3</color><color=#75DF95>D</color></b>", 0, 0, .81f, .55f, .21f);
            cursor = Solid(transform, Vector3.zero, Vector3.one * .015f, 10, PrimitiveType.Sphere);
            Rebuild();
        }
        TextMeshPro Label(string title, float x, float y, float w, float h, float size = .046f, int c = 13)
        {
            var t = Node(title, panel, new Vector3(x, y, -.012f));
            var l = t.gameObject.AddComponent<TextMeshPro>();
            l.rectTransform.sizeDelta = new Vector2(w, h);
            l.alignment = TextAlignmentOptions.Center;
            l.enableAutoSizing = true;
            l.fontSizeMin = .06f;
            l.fontSizeMax = size * 10;
            l.text = title;
            l.color = ink[c];
            l.textWrappingMode = TextWrappingModes.NoWrap;
            return l;
        }
        Transform Plate(float x, float y, float w, float h, float z, int color, bool large = false)
        {
            float a = w / 2, b = h / 2, k = Mathf.Min(a, b) * (large ? .18f : .34f);
            var pts = new List<Vector3> { Vector3.zero };
            foreach (int s in new[] { -1, 1 })
            {
                pts.Add(new Vector3(s * (a - k), -s * b));
                pts.Add(new Vector3(s * a, -s * (b - k)));
                if (large)
                {
                    pts.Add(new Vector3(s * a, -s * b * .5f));
                    pts.Add(new Vector3(s * (a - k * .36f), -s * b * .31f));
                    pts.Add(new Vector3(s * (a - k * .36f), s * b * .31f));
                    pts.Add(new Vector3(s * a, s * b * .5f));
                }
                pts.Add(new Vector3(s * a, s * (b - k)));
                pts.Add(new Vector3(s * (a - k), s * b));
            }
            var tri = new List<int>();
            for (int i = 1; i < pts.Count; i++)
                tri.AddRange(new[] { 0, i == pts.Count - 1 ? 1 : i + 1, i });
            var t = Geometry(panel, pts.ToArray(), tri.ToArray(), color, true);
            t.localPosition = new Vector3(x, y, z);
            return t;
        }
        void Panel(string title, float x, float y, float z, float w, float h, float yaw = 0, float tilt = 0)
        {
            panel = Node(title, ui, new Vector3(x, y, z));
            panel.localRotation = Quaternion.Euler(tilt, yaw, 0);
            Plate(0, 0, w, h, .006f, 12, true);
            Plate(0, 0, w - .009f, h - .009f, .004f, 2, true);
            foreach (int s in new[] { -1, 1 })
            {
                Solid(panel, new Vector3(s * (w / 2 - Mathf.Min(w, h) * .032f), 0, 0), new Vector3(.009f, h * .31f, .004f), 4);
                Solid(panel, new Vector3(s * w / 2, -h * .355f, 0), new Vector3(.01f, h * .11f, .004f), 7);
            }
            if (title != "")
                Label("<b>" + title + "</b>", 0, h * .36f, w * .82f, h * .18f, Math.Min(.075f, h * .145f));
        }
        Transform Button(string title, float x, float y, float w, Action action, bool on = false, float h = .078f, int color = 1)
        {
            Plate(x, y, w, h, -.002f, on ? 7 : 12);
            var t = Plate(x, y, w - .008f, h - .008f, -.004f, on ? 9 : color);
            t.name = title;
            t.gameObject.AddComponent<BoxCollider>().size = new Vector3(w, h, .012f);
            actions[t] = action;
            Label(title, x, y, w * .89f, h * .8f, h * .52f, color == 13 ? 3 : 13);
            return t;
        }
        void Row(float y, float span, string[] names, Action<int> press, int selected = -1, float height = .072f)
        {
            for (int i = 0; i < names.Length; i++)
            {
                int j = i;
                float w = span / names.Length;
                Button(names[i], (i - (names.Length - 1) * .5f) * w, y, w - .009f, () => press(j), i == selected, height);
            }
        }
        void Rebuild()
        {
            if (ui)
            {
                ui.gameObject.SetActive(false);
                Destroy(ui.gameObject);
            }
            foreach (var m in disposable)
                Destroy(m);
            disposable.Clear();
            actions.Clear();
            needle = null;
            clock = null;
            ui = Node("Controls", transform, Vector3.zero);
            if (world)
                world.gameObject.SetActive(page == "work");
            if (model)
                model.gameObject.SetActive(page == "work");
            if (page == "work")
                Workspace();
            else
                Menu();
            panel = Node("Notice", ui, new Vector3(0, 2.18f, -.28f));
            status = Label(message, 0, 0, 1.6f, .095f, .052f, 10);
        }
    }
}

