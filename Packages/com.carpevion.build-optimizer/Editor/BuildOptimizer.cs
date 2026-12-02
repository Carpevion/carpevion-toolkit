using UnityEditor; using UnityEngine; using System.Collections.Generic;
namespace Carpevion.BuildOptimizer {
 public static class Optimizer {
 public static string[] Recommend(){var r=new List<string>(); if(EditorUserBuildSettings.development)r.Add("Disable Development Build for production."); if(EditorUserBuildSettings.allowDebugging)r.Add("Disable script debugging for production."); if(PlayerSettings.colorSpace==ColorSpace.Gamma)r.Add("Evaluate linear color space; validate visual output."); r.Add("Profile CPU/GPU and memory on target hardware.");return r.ToArray();}
 [MenuItem("Carpevion/Build Optimizer/Review recommendations")]public static void Review(){EditorUtility.DisplayDialog("Build recommendations",string.Join("\n",Recommend()),"OK");}
 [MenuItem("Carpevion/Build Optimizer/Disable development flags")]public static void Apply(){if(!EditorUtility.DisplayDialog("Confirm build changes","Disable Development Build and script debugging?","Apply","Cancel"))return; EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.development=false;}
 } }