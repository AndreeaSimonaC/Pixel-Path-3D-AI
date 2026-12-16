using UnityEngine;
using UnityEngine.XR.Hands;
using System.Collections.Generic;

namespace PixelPath
{
    public partial class Studio
    {
        // The sleeve sections interpolate the XR hand skeleton directly. The same
        // topology is reused between tracking updates and by the editor pose test.
        sealed class Glove
        {
            const int Steps = 14;
            readonly Mesh mesh = new Mesh { name = "Fingerless glove" };
            readonly List<Vector3> vertices = new(1400);
            readonly List<Color> colors = new(1400);
            readonly List<int> faces = new(8200);
            readonly Color blue = Tint(.205f, .346f, .483f), lime = Tint(.745f, .965f, .258f), skin = Tint(1, .74f, .478f);
            static Color Tint(float r, float g, float b)
            {
                Color c = new Color(r, g, b);
                return QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c;
            }
            public Glove(Transform parent, Material paint)
            {
                mesh.MarkDynamic();
                parent.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                parent.gameObject.AddComponent<MeshRenderer>().sharedMaterial = paint;
            }
            public void Release() => Object.Destroy(mesh);
            void Section(Vector3 center, Vector3 direction, Vector3 across, float width, float depth, Color color, bool first = false)
            {
                var x = Vector3.ProjectOnPlane(across, direction).normalized;
                if (x.sqrMagnitude < .5f)
                    x = Vector3.Cross(direction, Vector3.up).normalized;
                var y = Vector3.Cross(direction, x).normalized;
                int start = vertices.Count;
                for (int i = 0; i < Steps; i++)
                {
                    float a = 2 * Mathf.PI * i / Steps;
                    vertices.Add(center + x * (width * Mathf.Cos(a)) + y * (depth * Mathf.Sin(a)));
                    if (ready)
                        continue;
                    colors.Add(color);
                    if (first)
                        continue;
                    int u = start + i, v = start + (i + 1) % Steps;
                    faces.Add(u - Steps);
                    faces.Add(v - Steps);
                    faces.Add(u);
                    faces.Add(u);
                    faces.Add(v - Steps);
                    faces.Add(v);
                }
            }
            bool ready;
            public void Pose(Vector3[] p)
            {
                vertices.Clear();
                var wrist = p[1];
                var across = (p[8] - p[23]).normalized;
                var knuckles = (p[8] + p[13] + p[18] + p[23]) * .25f;
                var axis = (knuckles - wrist).normalized;
                float w = Mathf.Clamp((p[8] - p[23]).magnitude * .67f, .032f, .054f);
                var palm = Vector3.Lerp(p[2], (knuckles + wrist) * .5f, .5f);
                Section(wrist - axis * .016f, axis, across, 0, 0, blue, true);
                Section(wrist - axis * .015f, axis, across, w * .74f, w * .46f, lime);
                Section(wrist - axis * .009f, axis, across, w * .76f, w * .48f, lime);
                Section(wrist - axis * .008f, axis, across, w * .74f, w * .46f, blue);
                Section(wrist, axis, across, w * .76f, w * .49f, blue);
                Section(palm, axis, across, w * 1.04f, w * .53f, blue);
                Section(Vector3.Lerp(palm, knuckles, .64f), axis, across, w * 1.07f, w * .414f, blue);
                Section(knuckles, axis, across, w, w * .358f, blue);
                Section(knuckles + axis * .009f, axis, across, w * .85f, w * .24f, blue);
                Section(knuckles + axis * .012f, axis, across, 0, 0, blue);
                for (int digit = 0; digit < 5; digit++)
                {
                    int i = digit == 0 ? 3 : 3 + 5 * digit;
                    var b = p[i];
                    var m = p[i + 1];
                    var d = p[i + 2];
                    var tip = p[i + 3];
                    Vector3 lateral = digit == 0 ? Vector3.Cross(axis, across) : across;
                    float r = w * (digit == 0 ? .291f : digit == 4 ? .21f : .247f);
                    var a = (m - b).normalized;
                    var v = (tip - d).normalized;
                    var basePoint = digit == 0 ? Vector3.Lerp(wrist, palm, .68f) + across * w * .45f : Vector3.Lerp(palm, b, .58f);
                    Section(basePoint, a, lateral, r * .7f, r * .65f, blue, true);
                    Section(Vector3.Lerp(basePoint, b, .68f), a, lateral, r * 1.24f, r * 1.16f, blue);
                    Section(b, a, lateral, r * 1.14f, r * 1.06f, blue);
                    Section((b + m) * .5f, a, lateral, r, r, blue);
                    Section(m, (d - b).normalized, lateral, r * .985f, r * .97f, blue);
                    Section(Vector3.Lerp(m, d, .68f), v, lateral, r * .928f, r * .93f, blue);
                    Section(d - v * .002f, v, lateral, r * .93f, r * .93f, blue);
                    Section(d - v * .001f, v, lateral, r * 1.036f, r * 1.036f, lime);
                    Section(d + v * .005f, v, lateral, r * 1.035f, r * 1.035f, lime);
                    Section(d + v * .006f, v, lateral, r * .84f, r * .84f, skin);
                    Section(Vector3.Lerp(d, tip, .69f), v, lateral, r * .794f, r * .8f, skin);
                    Section(Vector3.Lerp(d, tip, .9f), v, lateral, r * .59f, r * .59f, skin);
                    Section(tip, v, lateral, .0001f, .0001f, skin);
                }
                mesh.SetVertices(vertices);
                if (!ready)
                {
                    mesh.SetColors(colors);
                    mesh.SetTriangles(faces, 0);
                    ready = true;
                }
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
            }
        }
        readonly Glove[] sleeves = new Glove[2];
        readonly Vector3[][] joints = { new Vector3[27], new Vector3[27] };
        Material gloveMaterial;
        void ShowHand(int side)
        {
            if (!gloves[side])
            {
                if (!gloveMaterial)
                    gloveMaterial = new Material(Resources.Load<Shader>("Glove"));
                gloves[side] = Node(side == 0 ? "Left glove" : "Right glove", transform, Vector3.zero);
                sleeves[side] = new Glove(gloves[side], gloveMaterial);
            }
            gloves[side].gameObject.SetActive(true);
            var p = joints[side];
            sleeves[side].Pose(p);
            var t = wrists[side];
            if (!t)
                return;
            var anchor = p[1] + (p[1] - p[2]).normalized * .063f + Vector3.up * .016f;
            var target = Quaternion.LookRotation(anchor - eye.transform.position, Vector3.up);
            bool snap = !t.gameObject.activeSelf || Vector3.Distance(t.position, anchor) > .12f;
            float blend = snap ? 1 : 1 - Mathf.Exp(-32 * Time.deltaTime);
            t.position = Vector3.Lerp(t.position, anchor, blend);
            t.rotation = Quaternion.Slerp(t.rotation, target, blend);
            t.gameObject.SetActive(true);
        }
        int wristChoice;
        void WristMenu(int side)
        {
            float w = side == 0 ? .21f : .17f;
            panel = wrists[side] = Node(side == 0 ? "Left wrist tools" : "Right forearm history", ui, Vector3.down * 10);
            Plate(0, 0, w, .052f, .004f, side == 0 ? 7 : 4);
            Plate(0, 0, w - .003f, .049f, .002f, 3);
            if (side == 0)
                Row(0, w - .005f, new[] { "Model", "Edit", "Color" }, i =>
                {
                    wristChoice = i;
                    if (i == 0)
                    {
                        toolsClosed = !toolsClosed;
                        return;
                    }
                    bool same = i == 1 ? tab == 2 : tab == 0;
                    propertiesClosed = same && !propertiesClosed;
                    tab = i == 1 ? 2 : 0;
                }, wristChoice, .036f);
            else
                Row(0, w - .005f, new[] { "Undo", "Redo" }, i => { session.History(i == 1); tick = 0; preview = false; }, -1, .036f);
            panel.gameObject.SetActive(false);
        }
#if UNITY_EDITOR
  // Diagnostic input only. Press H in Play Mode to inspect the hand materials and menu reach.
  bool handPreview;
  void PreviewHands(){
   for(int side=0;side<2;side++){
    if(!handPreview){Hand(default,side);continue;}
    if(page=="work"&&!wrists[side])WristMenu(side);
    var p=joints[side];float sign=side==0?1:-1;
    var o=eye.transform.TransformPoint(new Vector3(-sign*.134f,.006f,.47f));
    Vector3 V(float x,float y,float z)=>o+eye.transform.rotation*new Vector3(sign*x,y,z);
    p[1]=o;p[2]=V(0,.048f,0);
    p[3]=V(.018f,.021f,0);p[4]=V(.044f,.045f,-.004f);p[5]=V(.062f,.068f,-.009f);p[6]=V(.07f,.09f,-.009f);
    for(int j=0;j<4;j++){
     int i=8+j*5;
     float x=.031f-j*.021f;
     float y=j==3?.076f:.087f;
     float len=new[]{.073f,.083f,.076f,.063f}[j];
     p[i]=V(x,y,0);p[i+1]=V(x*1.18f,y+len*.42f,-.002f);
     p[i+2]=V(x*1.32f,y+len*.70f,-.006f);p[i+3]=V(x*1.43f,y+len,-.014f);
    }
    ShowHand(side);
   }
  }
#endif
    }
}
