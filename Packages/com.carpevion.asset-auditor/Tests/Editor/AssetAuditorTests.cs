using NUnit.Framework;
using UnityEditor;
namespace Carpevion.Tests { public class AssetAuditorTests { [Test] public void EntryPointExists()=>Assert.IsNotNull(typeof(Carpevion.AssetAuditor.AssetAuditor).GetMethod("Run")); } }
