using UnityEditor;
using System.IO;
using System.Linq;
using UnityEngine;
public static class QuestBuild {
 const string log="experiments/runs/RUN-001/02_execute/output/android.txt";
 [MenuItem("Pixel Path/Build Quest APK")]
 public static void Start(){
  EditorUserBuildSettings.selectedBuildTargetGroup=BuildTargetGroup.Android;
  Directory.CreateDirectory("Builds");
  File.AppendAllText(log,"Build requested "+System.DateTime.Now+"\n");
  EditorApplication.delayCall+=Build;
 }
 static void Build(){
  try{
   var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
    scenes=new[]{StudioScene.Path},target=BuildTarget.Android,locationPathName="Builds/PixelPathT15.apk",options=BuildOptions.Development});
   File.AppendAllText(log,report.summary.result+" errors "+report.summary.totalErrors+" "+report.summary.totalTime+"\n");
   foreach(var step in report.steps)foreach(var m in step.messages.Where(m=>m.type!=LogType.Log))
    File.AppendAllText(log,m.content+"\n");
  }catch(System.Exception ex){File.AppendAllText(log,ex.ToString());}
 }
}

