using NUnit.Framework;
using UnityEngine.XR;
using System.Collections.Generic;
namespace Carpevion.Tests { public class XRCoreTests { [Test] public void RejectsNullList()=>Assert.Throws<System.ArgumentNullException>(()=>Carpevion.XRCore.XRDevices.GetConnected(null)); [Test] public void DeviceEnumerationAcceptsList()=>Assert.DoesNotThrow(()=>Carpevion.XRCore.XRDevices.GetConnected(new List<InputDevice>())); } }
