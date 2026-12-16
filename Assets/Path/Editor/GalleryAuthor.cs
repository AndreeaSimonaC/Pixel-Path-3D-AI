using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using System.Text;
using System.Collections.Generic;
using PixelPath;
public static class GalleryAuthor
{
    const string Dir = "Assets/Path/Art/";
    const string Prefab = Dir + "Walkin.prefab";
    // Slots 0–13 are the confirmed brand colors. The rest are lamp and prop finishes.
    const string Colors = "287CAB 064059 042432 071B23 DB2B91 C71980 941F67 75DF95 2CAD24 0F500B FFC400 789DA7 96BBC7 E4F4F9 75DF95 DB2B91 38B7ED E4F4F9 2CAD24 E88AAF 789DA7 4AE1CD FF971C 78462D B77040 064059 20415A 111A22";
    [MenuItem("Pixel Path/Author studio")]
    public static void Build()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != StudioScene.Path || scene.isDirty || Application.isPlaying)
            throw new System.Exception("Requires saved Walkin in Edit Mode");
        var mat = AssetDatabase.LoadAssetAtPath<Material>(Dir + "Gallery.mat");
        if (!mat)
        {
            mat = new Material(Shader.Find("PixelPath/Gallery"));
            AssetDatabase.CreateAsset(mat, Dir + "Gallery.mat");
        }
        var palette = System.Array.ConvertAll(Colors.Split(' '), hex =>
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            return QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color;
        });
        var root = new GameObject("Walkin");
        using (var reader = new BinaryReader(File.OpenRead(Dir + "Walkin.pproom")))
        {
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                string path = "";
                char c;
                while ((c = reader.ReadChar()) != 0)
                    path += c;
                Transform part = root.transform;
                foreach (string segment in path.Split('/'))
                {
                    var child = part.Find(segment);
                    if (!child)
                    {
                        child = new GameObject(segment).transform;
                        child.SetParent(part, false);
                    }
                    part = child;
                }
                int count = reader.ReadInt32() * 3;
                var positions = new Vector3[count];
                var colors = new Color[count];
                var mode = new Vector2[count];
                var indices = new int[count];
                var bounds = new Bounds();
                for (int i = 0; i < count;)
                {
                    byte index = reader.ReadByte();
                    for (int j = 0; j < 3; j++, i++)
                    {
                        positions[i] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                        if (i == 0)
                            bounds = new Bounds(positions[i], Vector3.zero);
                        else
                            bounds.Encapsulate(positions[i]);
                        colors[i] = palette[index];
                        mode[i] = new Vector2(index, 0);
                        indices[i] = i;
                    }
                }
                part.position = bounds.center;
                for (int i = 0; i < count; i++)
                    positions[i] -= bounds.center;
                string file = Dir + path.Replace('/', '_') + ".asset";
                var m = AssetDatabase.LoadAssetAtPath<Mesh>(file);
                bool fresh = !m;
                if (fresh)
                    m = new Mesh { name = part.name };
                else
                    m.Clear();
                m.vertices = positions;
                m.colors = colors;
                m.uv = mode;
                m.triangles = indices;
                m.RecalculateNormals();
                m.RecalculateBounds();
                if (fresh)
                    AssetDatabase.CreateAsset(m, file);
                else
                    EditorUtility.SetDirty(m);
                part.gameObject.AddComponent<MeshFilter>().sharedMesh = m;
                part.gameObject.AddComponent<MeshRenderer>().sharedMaterial = mat;
            }
        }
        var asset = PrefabUtility.SaveAsPrefabAsset(root, Prefab);
        Object.DestroyImmediate(root);
        if (!GameObject.Find("Walkin"))
            PrefabUtility.InstantiatePrefab(asset, scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        var view = SceneView.lastActiveSceneView;
        if (view)
            view.LookAtDirect(new Vector3(0, 1.39f, 0), Quaternion.Euler(5, 0, 0), 1.42f);
    }

    [MenuItem("Pixel Path/Author entry panel")]
    public static void Entry()
    {
        var scene = SceneManager.GetActiveScene();
        if (Application.isPlaying || scene.path != StudioScene.Path)
            throw new System.Exception("Open Walkin in Edit Mode");
        var studio = Object.FindFirstObjectByType<Studio>();
        if (!studio.entrance)
        {
            var temp = new GameObject("Panel factory");
            var paints = new Material[14];
            for (int i = 0; i < 14; i++)
            {
                string hex = Colors.Split(' ')[i];
                string file = Dir + "Ink_" + hex + ".mat";
                paints[i] = AssetDatabase.LoadAssetAtPath<Material>(file);
                if (paints[i])
                    continue;
                ColorUtility.TryParseHtmlString("#" + hex, out Color color);
                paints[i] = new Material(studio.surface) { color = color };
                AssetDatabase.CreateAsset(paints[i], file);
            }
            var go = temp.AddComponent<Studio>().AuthorEntrance(paints);
            int index = 0;
            foreach (var filter in go.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.GetComponent<TMPro.TextMeshPro>())
                    continue;
                var m = filter.sharedMesh;
                if (!m || AssetDatabase.Contains(m))
                    continue;
                m.name = "Entrance " + index;
                filter.name = filter.GetComponent<Collider>() ? "Get started" : m.name;
                string file = Dir + "Entrance_" + index++ + ".asset";
                var old = AssetDatabase.LoadAssetAtPath<Mesh>(file);
                if (old)
                {
                    EditorUtility.CopySerialized(m, old);
                    filter.sharedMesh = old;
                    EditorUtility.SetDirty(old);
                }
                else
                    AssetDatabase.CreateAsset(m, file);
            }
            go.GetComponentInChildren<BoxCollider>().name = "GET STARTED";
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, Dir + "Welcome.prefab");
            Object.DestroyImmediate(temp);
            studio.entrance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            EditorUtility.SetDirty(studio);
        }
        var pedestal = GameObject.Find("Walkin/Pedestal").transform;
        pedestal.localScale = new Vector3(.84f, 1, .84f);
        pedestal.position = new Vector3(0, 0, .24f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(pedestal);
        var cam = Camera.main.transform;
        cam.parent.position = new Vector3(0, 1.58f, -2.62f);
        cam.localRotation = Quaternion.Euler(5, 0, 0);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene);
        var view = SceneView.lastActiveSceneView;
        if (view)
            view.LookAtDirect(new Vector3(0, 1.39f, 0), Quaternion.Euler(5, 0, 0), 1.42f);
    }
}
