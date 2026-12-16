using NUnit.Framework;
using UnityEditor;
namespace Carpevion.Tests { public class BuildOptimizerTests { [Test] public void EntryPointExists()=>Assert.IsNotNull(typeof(Carpevion.BuildOptimizer.BuildOptimizer).GetMethod("Report")); } }
