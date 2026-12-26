using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Bablo;

public static class MakePlayer {
 [MenuItem("Babushka/Run gameplay checks")]
 public static void Check(){
  string path=Path.GetFullPath("Temp/BabloChecks/"+Guid.NewGuid().ToString("N"));
  var g=new Game(path);
  g.Draw();g.Pick(1);g.p.seen=true;g.Home();g.StartRun(224);g.Draw();
  g.Interact();
  if(g.bag.Count!=1||g.bag[0].id>10)throw new Exception("Starting weapon missing");
  var safe=g.room.props.Find(b=>b.kind==Kind.Safe);
  g.player=safe.pos;
  if(!g.Secure(safe)||g.Secure(safe))throw new Exception("Checkout transaction failed "+g.files.error);
  g=new Game(path);g.Pick(1);g.Pick(1);
  if(g.p.locker.Count!=1||g.p.parcel.Count!=0||g.p.trip!="")throw new Exception("JSON recovery failed");
  g.Equip(0);g.StartRun(123);g.Collect(11);g.End(1);g.End(1);g.Pick(1);
  if(g.p.hand.id!=0||g.p.relics.Count!=0||g.p.cash!=33)throw new Exception("Death accounting failed");
  g.StartRun(246);g.Collect(13);g.End(0);g.Pick(1);
  if(g.p.relics.Count!=1||g.p.escapes!=1)throw new Exception("Exit accounting failed");
  for(int i=1;i<=500;i++)if(!new Room(i,i%40+1,i*2).Valid())throw new Exception("Disconnected map "+i);
  Debug.Log("Babushka checks passed. Unity JSON, recovery, death, exit and 500 maps.");
 }
 [MenuItem("Babushka/Build Windows x64")]
 public static void Build(){
  Check();
  PlayerSettings.bundleVersion="0.3.0";
  string path="Build/Windows/BabushkaSIM.exe";
  Directory.CreateDirectory("Build/Windows");
  var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Game/Art/AppIcon.png");
  if(icon!=null)PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
    scenes=new[]{"Assets/_Game/Scenes/Boot.unity"},
    locationPathName=path,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None
  });
  if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Babushka build failed: "+report.summary.result);
  Debug.Log("Babushka player ready: "+path);
 }
}
