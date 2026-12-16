using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using PixelPath;
public static class StudioScene {
 public const string Path="Assets/Scenes/VRStudio_Walkin.unity";
 public static string Create(){
  if(SceneManager.GetActiveScene().isDirty)return "dirty scene";
  if(System.IO.File.Exists(Path))return "exists";
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var origin=new GameObject("XR Origin").transform;origin.position=new Vector3(0,1.58f,-2.36f);
  var camera=new GameObject("Head").AddComponent<Camera>();camera.tag="MainCamera";
  camera.transform.SetParent(origin,false);camera.nearClipPlane=.03f;camera.farClipPlane=20;camera.fieldOfView=70;
  var sun=new GameObject("Studio key").AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(53,-32,0);
  var studio=new GameObject("Pixel Path").AddComponent<Studio>();
  var mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));
  AssetDatabase.CreateAsset(mat,"Assets/Path/Studio.mat");studio.surface=mat;
  EditorSceneManager.SaveScene(scene,Path);
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Path,true)};
  AssetDatabase.SaveAssets();return scene.path;
 }
}
