using UnityEditor; using UnityEngine;
namespace Carpevion.EditorTools {
 public sealed class SelectionWindow:EditorWindow {
 [MenuItem("Carpevion/Editor Tools/Selection Inspector")]public static void Open(){GetWindow<SelectionWindow>("Selection Inspector");}
 void OnSelectionChange(){Repaint();}
 void OnGUI(){EditorGUILayout.LabelField("Selected objects",Selection.objects.Length.ToString()); foreach(var o in Selection.objects){EditorGUILayout.ObjectField(o,typeof(Object),true);} if(GUILayout.Button("Ping active selection") && Selection.activeObject!=null)EditorGUIUtility.PingObject(Selection.activeObject);}
 }
 public static class SelectionInfo { public static int Count=>Selection.objects.Length; }
 }