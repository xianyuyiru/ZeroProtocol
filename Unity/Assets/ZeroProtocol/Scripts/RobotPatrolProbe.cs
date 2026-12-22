#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ZeroProtocol {
    public sealed class RobotPatrolProbe:MonoBehaviour {
        float began;bool initialized,done;PatrolRobot robot;readonly HashSet<int> visited=new HashSet<int>();
        Transform wheel;Quaternion firstWheel;bool wheelMoved;
        void Start(){began=Time.realtimeSinceStartup;}
        void Update(){if(done)return;
            if(Time.realtimeSinceStartup-began>65){Finish(false,"route did not complete within 65 seconds; visited="+string.Join(",",visited));return;}
            var g=GameSession.Instance;if(!g)return;
            if(!initialized&&Time.realtimeSinceStartup-began>1){initialized=true;robot=FindFirstObjectByType<PatrolRobot>();g.StartMission();FindFirstObjectByType<PlayerController>().RestorePose(new Vector3(-5,0,6),Vector3.zero,0,true);g.Pick("FUSE");for(int i=0;i<9;i++)for(int n=0;n<4&&g.Circuit.Masks[i]!=CircuitPuzzle.Solution[i];n++)g.Circuit.Rotate(i);g.RestorePower();}
            if(!initialized||robot.State==PatrolRobot.Mode.Dormant)return;
            if(!wheel){var wheels=robot.GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("WheelPivot_")).ToArray();if(wheels.Length!=4){Finish(false,"missing four actual FBX wheel pivots");return;}wheel=wheels[0];firstWheel=wheel.localRotation;}
            if(Quaternion.Angle(firstWheel,wheel.localRotation)>5)wheelMoved=true;
            if(!PatrolNavigation.Clear(robot.transform.position)){Finish(false,"robot intersects obstacle");return;}
            if(robot.Threatened){Finish(false,"player outside zone incorrectly detected");return;}
            int index=robot.Capture().waypoint;if(visited.Add(index))Debug.Log("ROBOT_ROUTE_WAYPOINT: "+index+" position="+robot.transform.position);
            if(visited.Count==robot.route.Length&&index==1&&Time.realtimeSinceStartup-began>10)Finish(wheelMoved,"all six patrol legs completed, no wall intersection or outside-zone detection; imported wheel pivots rotated="+wheelMoved);
        }
        void Finish(bool success,string message){done=true;if(success)Debug.Log("ROBOT_ROUTE_PASS: "+message);else Debug.LogError("ROBOT_ROUTE_FAIL: "+message);UnityEditor.EditorApplication.Exit(success?0:2);}
    }
}
#endif
