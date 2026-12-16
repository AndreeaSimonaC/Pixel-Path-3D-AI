#if UNITY_EDITOR

using System;
using System.IO;
using System.Linq;
using UnityEngine;
namespace PixelPath
{
    public partial class Studio
    {
        // Exercise the runtime controls without a headset. Start from the welcome page.
        public string RunScenario()
        {
            Document.Check(page == "welcome", "Start from welcome");
            string name = "CHECK " + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
            Hand(default, 0);
            Document.Check(!Pinch(0, .01f) && !Pinch(0, .04f) && Pinch(0, .01f) && !Pinch(0, .02f) && held[0]);
            Hand(default, 0);
            Document.Check(!Pinch(0, .01f) && !held[0]);
            void Click(string key)
            {
                var match = actions.FirstOrDefault(b => b.Key.name == key);
                Document.Check(match.Value != null, "Missing " + key + " on " + page);
                InvokeAction(match.Value);
                Physics.SyncTransforms();
            }
            void Stroke(int x, int z)
            {
                var target = board.TransformPoint(Origin + new Vector3(x, 0, z));
                Pointer(new Ray(target + Vector3.up * 2, Vector3.down), true, true, -1);
                Physics.SyncTransforms();
            }
            Click("GET STARTED");
            Click("MODELING");
            Click("NEW PROJECT");
            Click("SHIFT");
            Click("a");
            Click("SPACE");
            Click("BACK");
            Click("SHIFT");
            Document.Check(entry == "a");
            entry = new string('A', 40);
            Click("B");
            Document.Check(entry.Length == 40);
            entry = name;
            Click("ENTER");
            Click("CREATE");
            Stroke(5, 6);
            Click("Surface");
            Stroke(5, 6);
            Document.Check(D.parts[1].pose.position.y == 1);
            Click("Undo");
            Click("Layer");
            Stroke(6, 6);
            Document.Check(D.parts.Count == 2);
            var a = D.parts[0];
            var b = D.parts[1];
            Click("Objects");
            Click("Voxel  " + a.id.Substring(0, 5));
            Click("Link");
            Click("Objects");
            Click("Voxel  " + b.id.Substring(0, 5));
            Click("Join");
            Document.Check(Grouped(a) && a.group == b.group);
            Click("Move");
            Click("Y");
            Click("+");
            Document.Check(a.pose.position.y == 1 && b.pose.position.y == 1);
            Click("Rotate");
            Click("+");
            Document.Check(a.pose.position.z == 7);
            Click("Undo");
            Document.Check(D.parts[0].pose.position.z == 6);
            Click("Redo");
            Document.Check(D.parts[0].pose.position.z == 7);
            Click("SAVE");
            Click("Undo");
            Click("Redo");
            Click("ANIMATE");
            Click("Save");
            Click("Set key");
            Seek(24);
            Click("Move");
            Click("X");
            Click("+");
            Document.Check(C.keys.Count == 2);
            var expected = Current.pose.position.x + .125f;
            var hit = rail.TransformPoint(Vector3.zero);
            Pointer(new Ray(hit - rail.forward * .2f, rail.forward), true, true, -1);
            Document.Check(Mathf.Abs(tick - C.duration / 2f) < .01f, "Scrub failed");
            Pointer(new Ray(hit - rail.forward * .2f, rail.forward), false, false, -1);
            Seek(12);
            Document.Check(Mathf.Abs(Pose(Current).position.x - expected) < .001f);
            Click("Copy");
            Click("Name");
            entry = "Motion";
            Click("ENTER");
            Click("Delete key");
            Click("Stop");
            Click("Delete key");
            Document.Check(C.name == "Motion" && C.keys.Count == 1 && D.clips[0].keys.Count == 2);
            Click("Undo");
            Document.Check(C.keys.Count == 2);
            Click("SAVE");
            var id = D.projectId;
            Click("EXIT");
            Click("GET STARTED");
            Click("ANIMATION");
            Click(actions.First(pair => pair.Key.name.StartsWith(name)).Key.name);
            Document.Check(D.projectId == id && D.parts[0].group == D.parts[1].group && C.name == "Motion" && C.keys.Count == 2);
            return "PASS " + id + " " + name;
        }
    }
}




#endif
