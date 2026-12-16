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
        readonly string[] palette = "287CAB 064059 042432 071B23 DB2B91 C71980 941F67 75DF95 2CAD24 0F500B FFC400 789DA7 96BBC7 E4F4F9".Split(' ');
        Material[] mats = new Material[14];
        Color[] ink = new Color[14];
        public Material surface;
        public GameObject entrance;
#if UNITY_EDITOR
        // Used only by GalleryAuthor. Reuse the production layout and assign saved
        // materials before serializing the entrance as a reusable prefab.
        public GameObject AuthorEntrance(Material[] paints)
        {
            mats=paints;
            for(int i=0;i<ink.Length;i++)ink[i]=paints[i].color;
            ui=Node("Welcome",transform,Vector3.zero);
            Menu();
            panel.name="Welcome panel";
            return ui.gameObject;
        }
#endif
        Material projection;
        void OnDestroy()
        {
            if (!Application.isPlaying)
                return;
            foreach (var glove in sleeves)
                glove?.Release();
            if (gloveMaterial)
                Destroy(gloveMaterial);
            if (projection)
                Destroy(projection);
            foreach (var m in disposable)
                if (m && Application.isPlaying)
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
                        eye.transform.parent.localPosition = new Vector3(0, 0, -2.62f);
            }
            for (int i = 0; i < 14; i++)
            {
                ColorUtility.TryParseHtmlString("#" + palette[i], out ink[i]);
                mats[i] = new Material(surface);
                mats[i].color = ink[i];
                objectPaint[i] = new Material(Resources.Load<Shader>("Facets"));
                objectPaint[i].color = ink[i];
            }
            projection = new Material(Resources.Load<Shader>("Projection"));
            objectPaint[14] = new Material(objectPaint[13]) { color = new Color(1f, .76f, .56f) };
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
            float a = w / 2, b = h / 2, k = Mathf.Min(a, b) * (large ? .184f : .17f);
            var pts = new List<Vector3> { Vector3.zero };
            foreach (int s in new[] { -1, 1 })
            {
                pts.Add(new Vector3(s * (a - k), -s * b));
                pts.Add(new Vector3(s * a, -s * (b - k)));
                if (large && page != "work")
                {
                    pts.Add(new Vector3(s * a, -s * b * .47f));
                    pts.Add(new Vector3(s * (a - k * .86f), -s * b * .16f));
                    pts.Add(new Vector3(s * (a - k * .86f), s * b * .16f));
                    pts.Add(new Vector3(s * a, s * b * .47f));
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
            Plate(0, 0, w, h, .014f, 3, true);
            Plate(0, 0, w - .012f, h - .012f, .004f, 2, true);
            float a = w * .5f, b = h * .5f, k = Mathf.Min(a, b) * .184f;
            float line = page == "work" ? .0055f : .009f;
            foreach (int d in new[] { -1, 1 })
            {
                float sx = d * a;
                if (d == 1)
                    Stroke(0, 0, 1, line, 13, new[] { -a + k, b, a - k, b, a, b - k }, new[] { -a, b - k, -a + k, b }, new[] { -a + k, -b, a - k, -b });
                if (page == "work")
                {
                    Stroke(0, 0, 1, line, 13, new[] { sx, b - k, sx, .55f * b });
                    Stroke(0, 0, 1, line * 1.35f, 4, new[] { sx, .55f * b, sx, -.45f * b });
                    Stroke(0, 0, 1, line * 1.4f, 7, new[] { sx, -.45f * b, sx, -b + k, sx - d * k, -b });
                }
                else
                {
                    float notch = d * (a - k * .86f);
                    Stroke(0, 0, 1, line, 13, new[] { sx, b - k, sx, .47f * b });
                    Stroke(0, 0, 1, line, 4, new[] { sx, .47f * b, notch, .16f * b, notch, -.16f * b, sx, -.47f * b });
                    Stroke(0, 0, 1, line, 7, new[] { sx, -.47f * b, sx, -b + k, sx - d * k, -b });
                }
            }
            if (title != "")
                Label("<b>" + title + "</b>", 0, h * .36f, w * .76f, h * .18f, Math.Min(page == "work" ? .071f : .104f, h * .147f));
        }
        Transform Button(string title, float x, float y, float w, Action action, bool on = false, float h = .078f, int color = 1)
        {
            Plate(x, y, w, h, -.002f, on ? 7 : title == "Cancel" ? 4 : 12);
            var t = Plate(x, y, w - Mathf.Min(.011f, h * .124f), h - Mathf.Min(.011f, h * .124f), -.004f, on ? 9 : color == 1 ? 2 : color);
            t.name = title;
            t.gameObject.AddComponent<BoxCollider>().size = new Vector3(w, h, .012f);
            actions[t] = action;
            if (title.Length != 0)
            {
                string display = title switch
                {
                    "Objects" => "Hierarchy",
                    "Ball" => "Sphere",
                    "Tube" => "Cylinder",
                    "Free" => "Free target",
                    "Turn L" => "Turn left",
                    "Turn R" => "Turn right",
                    _ => title
                };
                Label(color == 13 ? "<b>" + display + "</b>" : title == "GET STARTED" ? "<b>    GET STARTED</b>" : display, x, y, w * .91f, h * .83f, h * .55f, color == 13 ? 3 : 13);
            }
            if (on && title != "GET STARTED")
                Stroke(x, y - h * .39f, 1, .004f, 7, new[] { -w * .24f, 0f, w * .24f, 0f });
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
            if (hover)
            {
                hover.GetComponent<Renderer>().sharedMaterial = oldMat;
                hover = null;
            }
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
            if (entrance)
                entrance.SetActive(page == "welcome");
            if (page == "welcome" && entrance)
            {
                var start = entrance.GetComponentInChildren<BoxCollider>();
                actions[start.transform] = () => Go("modules");
            }
            else if (page == "work")
                Workspace();
            else
                Menu();
            panel = Node("Notice", ui, new Vector3(0, 2.32f, -.52f));
            status = Label(message, 0, 0, 1.6f, .095f, .052f, 10);
        }
    }
}
