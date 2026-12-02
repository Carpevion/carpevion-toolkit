using UnityEditor; using UnityEngine; using System.Collections.Generic; using System.IO;
namespace Carpevion.ProjectDoctor {
 public static class Doctor {
 public static string[] Diagnose(){ var r=new List<string>(); r.Add("Unity: "+Application.unityVersion); r.Add("Target: "+EditorUserBuildSettings.activeBuildTarget); r.Add("Color space: "+PlayerSettings.colorSpace); r.Add("Enabled scenes: "+System.Array.FindAll(EditorBuildSettings.scenes,s=>s.enabled).Length); if(!System.Array.Exists(EditorBuildSettings.scenes,s=>s.enabled)) r.Add("WARNING: no enabled build scenes"); if(PlayerSettings.colorSpace==ColorSpace.Gamma)r.Add("Review Gamma color space for XR rendering"); return r.ToArray(); }
 [MenuItem("Carpevion/Project Doctor/Export report")] public static void Export(){ var p=EditorUtility.SaveFilePanel("Diagnostic report","","project-doctor","txt"); if(!string.IsNullOrEmpty(p))File.WriteAllLines(p,Diagnose()); }
 } }