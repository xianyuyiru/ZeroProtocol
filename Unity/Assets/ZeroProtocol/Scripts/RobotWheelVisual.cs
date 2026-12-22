using System.Linq;
using UnityEngine;
namespace ZeroProtocol {
    public sealed class RobotWheelVisual:MonoBehaviour {
        Transform[] wheels;Vector3 previous;
        public int WheelCount=>wheels==null?0:wheels.Length;
        void OnEnable(){wheels=GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("WheelPivot_")).ToArray();previous=transform.position;}
        void LateUpdate(){
            Vector3 delta=transform.position-previous;previous=transform.position;
            if(delta.magnitude>1)return; // Loaded poses are not rolling motion.
            float angle=Vector3.Dot(delta,transform.forward)/.16f*Mathf.Rad2Deg;
            foreach(var wheel in wheels)wheel.Rotate(transform.right,angle,Space.World);
        }
    }
}
