using PixelPath;
using UnityEngine;
using System.IO;
using System;
public static class PathChecks
{
    [UnityEditor.MenuItem("Pixel Path/Check data")]
    public static void Check()
    {
        string dir = "Temp/PathTests/" + Guid.NewGuid().ToString("N");
        var s = new Session { doc = new Document { projectName = "Studio" } };
        var p = new Part { pose = Frame.At(Vector3.zero) };
        s.Change(() => s.doc.parts.Add(p));
        try
        {
            s.Change(() => s.doc.parts.Add(new Part { pose = p.pose }));
            throw new Exception("collision");
        }
        catch (InvalidDataException) { }
        Document.Check(s.doc.parts.Count == 1);
        s.History(false);
        Document.Check(s.doc.parts.Count == 0);
        s.History(true);
        Document.Check(s.doc.parts.Count == 1);
        s.Change(() => s.doc.projectName = "B");
        s.History(false);
        s.Change(() => s.doc.parts.Add(new Part { shape = 2, pose = Frame.At(Vector3.one) }));
        s.History(true);
        Document.Check(s.doc.projectName == "Studio");
        var d = s.doc;
        var ball = d.parts[1];
        d.Clip.Put(ball.id, 0, ball.pose);
        d.Clip.Put(ball.id, 24, Frame.At(Vector3.one * 3));
        Document.Check(d.Clip.Sample(ball, 12).position.x == 2);
        d.Clip.curve = 0;
        Document.Check(d.Clip.Sample(ball, 12).position.x == 1);
        d.Clip.curve = 2;
        Document.Check(d.Clip.Sample(ball, 6).position.x == 1.3125f);
        d.Save(dir);
        d.projectName = "Renamed";
        d.Save(dir);
        new Document { projectName = "Second" }.Save(dir);
        var copy = Document.Read(Path.Combine(dir, d.projectId, "project.pxp"));
        Document.Check(Directory.GetDirectories(dir).Length == 2 && copy.projectName == "Renamed" && copy.Clip.Sample(copy.parts[1], 24).position.x == 3);
        void Invalid(Action action)
        {
            bool invalid = false;
            try
            {
                action();
            }
            catch (Exception) { invalid = true; }
            Document.Check(invalid, "Expected rejection");
        }
        var boundary = new Document { projectName = "Boundary", dimensions = new Vector3Int(1, 64, 1) };
        boundary.parts.Add(new Part { pose = Frame.At(new Vector3(0, 63, 0)) });
        boundary.Validate();
        boundary.parts[0].pose.position.y = 64;
        Invalid(boundary.Validate);
        boundary.parts.Clear();
        boundary.dimensions.x = 65;
        Invalid(boundary.Validate);
        boundary.dimensions.x = 0;
        Invalid(boundary.Validate);
        var broken = Path.Combine(dir, "corrupt.pxp");
        File.WriteAllText(broken, "{!");
        Invalid(() => Document.Read(broken));
        var history = new Session { doc = copy };
        history.Change(() => history.doc.parts[1].color = 4);
        history.doc.Save(dir);
        history.History(false);
        Document.Check(history.doc.parts[1].color == 0);
        history.History(true);
        Document.Check(history.doc.parts[1].color == 4);
        var prior = history.Snapshot();
        Invalid(() => history.Change(() => history.doc.parts.Add(history.doc.parts[0])));
        Document.Check(prior == history.Snapshot());

        Debug.Log("T15 DATA PASS " + dir);
    }
}

