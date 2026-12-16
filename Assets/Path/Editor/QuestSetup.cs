using UnityEngine;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEditor.Build;
using System.Linq;

public static class QuestSetup {
 [MenuItem("Pixel Path/Configure Quest")]
 public static string Configure(){
  var g=BuildTargetGroup.Android;
  if(!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey,out XRGeneralSettingsPerBuildTarget cfg)){
   cfg=ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
   AssetDatabase.CreateAsset(cfg,"Assets/XR/Path XR.asset");
   EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey,cfg,true);
  }
  if(!cfg.HasSettingsForBuildTarget(g))cfg.CreateDefaultSettingsForBuildTarget(g);
  if(!cfg.HasManagerSettingsForBuildTarget(g))cfg.CreateDefaultManagerSettingsForBuildTarget(g);
  var manager=cfg.ManagerSettingsForBuildTarget(g);
  XRPackageMetadataStore.AssignLoader(manager,"UnityEngine.XR.OpenXR.OpenXRLoader",g);
  UnityEditor.XR.OpenXR.Features.FeatureHelpers.RefreshFeatures(g);
  var settings=OpenXRSettings.GetSettingsForBuildTargetGroup(g);
  var features=settings.GetFeatures<OpenXRFeature>();
  foreach(var f in features)if(new[]{"MetaQuestFeature","HandTracking","MetaHandTrackingAim","OculusTouchControllerProfile"}.Contains(f.GetType().Name)){
   f.enabled=true;EditorUtility.SetDirty(f);
  }
  PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel29;
  PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
  PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
  PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"org.pixelpath.t15");
  EditorUtility.SetDirty(cfg);EditorUtility.SetDirty(settings);EditorUtility.SetDirty(manager);
  AssetDatabase.SaveAssets();
  return manager.activeLoaders.Count+" loaders "+string.Join(",",features.Where(f=>f.enabled).Select(f=>f.GetType().Name));
 }
}
