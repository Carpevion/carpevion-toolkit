using NUnit.Framework;
using UnityEditor;
namespace Carpevion.Tests { public class ProjectDoctorTests { [Test] public void EntryPointExists()=>Assert.IsNotNull(typeof(Carpevion.ProjectDoctor.ProjectDoctor).GetMethod("Run")); } }
