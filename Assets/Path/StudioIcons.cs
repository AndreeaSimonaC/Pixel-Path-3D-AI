using System;
using UnityEngine;
using System.Collections.Generic;
namespace PixelPath
{
    public partial class Studio
    {
        // Line art in panel-local units. Each glyph shares a single mesh and material.
        void Stroke(float x, float y, float scale, float width, int color, params float[][] paths)
        {
            var pts = new List<Vector3>();
            var tris = new List<int>();
            foreach (var path in paths)
                for (int i = 2; i < path.Length; i += 2)
                {
                    var a = new Vector3(path[i - 2], path[i - 1]) * scale;
                    var b = new Vector3(path[i], path[i + 1]) * scale;
                    var tangent = (b - a).normalized * width * .5f;
                    var d = new Vector3(-tangent.y, tangent.x);
                    int j = pts.Count;
                    pts.AddRange(new[] { a + d - tangent, b + d + tangent, b - d + tangent, a - d - tangent });
                    tris.AddRange(new[] { j, j + 1, j + 2, j + 2, j + 3, j });
                }
            Geometry(panel, pts.ToArray(), tris.ToArray(), color, true).localPosition = new Vector3(x, y, -.014f);
        }
        void Symbol(string id, float x, float y, float h, int c = 13)
        {
            float[] P(params float[] p) => p;
            void Draw(params float[][] paths) => Stroke(x, y, h * .34f, h * .058f, c, paths);
            var diamond = P(-1, 0, -.43f, .68f, .13f, 0, -.43f, -.68f, -1, 0);
            switch (id)
            {
                case "folder":
                    Draw(P(-1, -.66f, -1, .74f, -.3f, .74f, 0, .4f, 1, .4f, 1, -.66f, -1, -.66f), P(-1, .16f, 1, .16f));
                    break;
                case "back":
                    Draw(P(-.36f, .81f, -1, .22f, -.36f, -.38f), P(-.95f, .22f, .94f, .22f, .94f, -.68f, 0, -.68f));
                    break;
                case "Play":
                    Draw(P(-.52f, .72f, .68f, 0, -.52f, -.72f, -.52f, .72f));
                    break;
                case "Pause":
                    Draw(P(-.36f, -.76f, -.36f, .76f), P(.36f, -.76f, .36f, .76f));
                    break;
                case "Stop":
                    Draw(P(-.61f, -.61f, .61f, -.61f, .61f, .61f, -.61f, .61f, -.61f, -.61f));
                    break;
                case "Previous":
                case "Next":
                    float s = id == "Previous" ? 1 : -1;
                    Draw(P(.7f * s, .73f, -.37f * s, 0, .7f * s, -.73f, .7f * s, .73f), P(-.77f * s, .76f, -.77f * s, -.76f));
                    break;
                case "Set key":
                    Draw(diamond, P(.62f, .35f, .62f, -.35f), P(.3f, 0, .96f, 0));
                    break;
                case "Copy +1":
                    Draw(diamond, P(.16f, .6f, .37f, .8f, 1, 0, .37f, -.8f, .16f, -.6f));
                    break;
                case "Delete key":
                    Draw(diamond, P(.33f, .34f, .93f, -.34f), P(.33f, -.34f, .93f, .34f));
                    break;
                case "Add":
                    Draw(P(-.83f, 0, .83f, 0), P(0, .83f, 0, -.83f));
                    break;
                case "Name":
                    Draw(P(-.86f, -.85f, -.68f, -.26f, .5f, .92f, .89f, .53f, -.28f, -.67f, -.86f, -.85f), P(.28f, .7f, .67f, .31f));
                    break;
                case "Copy":
                    Draw(P(-.3f, -.87f, .88f, -.87f, .88f, .34f, -.3f, .34f, -.3f, -.87f), P(-.61f, -.25f, -.88f, -.25f, -.88f, .86f, .29f, .86f, .29f, .61f));
                    break;
                case "Del":
                    Draw(P(-.78f, .48f, .78f, .48f), P(-.22f, .83f, .22f, .83f), P(-.63f, .44f, -.51f, -.81f, .51f, -.81f, .63f, .44f), P(0, .12f, 0, -.46f));
                    break;
                case "Brush":
                    Draw(P(-.9f, -.91f, -.58f, -.35f, .53f, .91f, .86f, .59f, -.36f, -.57f, -.9f, -.91f));
                    break;
                case "Erase":
                    Draw(P(-.8f, -.29f, .19f, .8f, .87f, .18f, -.16f, -.89f, -.8f, -.29f), P(-.37f, .09f, .33f, -.49f), P(-.16f, -.89f, .94f, -.89f));
                    break;
                case "Select":
                    Draw(P(-.76f, .87f, .74f, .06f, .15f, -.09f, .54f, -.8f, .22f, -.96f, -.23f, -.28f, -.65f, -.76f, -.76f, .87f));
                    break;
            }
        }
        Transform Icon(string name, float x, float y, float h, Action act, string art = null)
        {
            var t = Button("", x, y, h, act, false, h, 2);
            t.name = name;
            Symbol(art ?? name, x, y, h);
            return t;
        }
    }
}
