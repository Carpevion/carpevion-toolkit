using UnityEditor; using UnityEngine; using System.IO; using System.Collections.Generic; using System.Linq;
namespace Carpevion.AssetAuditor {
 public static class Auditor {
 public static bool IsExcluded(string path,string[] prefixes)=>prefixes!=null && prefixes.Any(p=>!string.IsNullOrWhiteSpace(p) && (path==p.TrimEnd('/') || path.StartsWith(p.TrimEnd('/')+"/",System.StringComparison.Ordinal)));
 public static string[] Scan(string[] exclusions=null){ var rows=new List<string>(); foreach(var p in AssetDatabase.GetAllAssetPaths()){ if(!p.StartsWith("Assets/") || IsExcluded(p,exclusions) || AssetDatabase.IsValidFolder(p) || !File.Exists(p))continue; var size=new FileInfo(p).Length; if(size>=10*1024*1024)rows.Add(size+" bytes | "+p); if(AssetImporter.GetAtPath(p) is TextureImporter t && t.maxTextureSize>2048)rows.Add("Large texture limit | "+p); } return rows.ToArray(); }
 [MenuItem("Carpevion/Asset Auditor/Export report")] public static void Export(){var p=EditorUtility.SaveFilePanel("Asset report","","asset-audit","txt");if(!string.IsNullOrEmpty(p))File.WriteAllLines(p,Scan());}
 } }