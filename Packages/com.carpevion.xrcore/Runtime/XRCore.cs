using UnityEngine;
using UnityEngine.XR;
namespace Carpevion.XRCore {
 public interface IHeadPoseProvider { bool TryGetPose(out Pose pose); }
 public sealed class XRHeadPoseProvider : IHeadPoseProvider {
 public bool TryGetPose(out Pose pose) {
 var d=InputDevices.GetDeviceAtXRNode(XRNode.Head);
 pose=default;
 if(!d.isValid || !d.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 p) || !d.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion r)) return false;
 pose=new Pose(p,r); return true;
 } }
 public static class PoseMath { public static Pose Offset(Pose origin, Vector3 local) => new Pose(origin.position+origin.rotation*local,origin.rotation); }
}