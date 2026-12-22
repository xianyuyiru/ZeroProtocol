#if UNITY_EDITOR
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace ZeroProtocol {
 public sealed class RestartSmokeProbe:MonoBehaviour {
  GameSession before;float since;int step;
  void Start(){DontDestroyOnLoad(gameObject);since=Time.realtimeSinceStartup;}
  void Update(){try{
   if(Time.realtimeSinceStartup-since>30)throw new Exception("Restart timed out");
   var g=GameSession.Instance;if(!g)return;
   if(step==0&&Time.realtimeSinceStartup-since>1){before=g;g.StartMission();g.Pick("KEYCARD");g.PressPlate();g.SetModal("Pause");step=1;g.Restart();}
   else if(step==1&&g!=before){
    if(SceneManager.GetActiveScene().name!="R07_Art")throw new Exception("Wrong scene");
    if(g.State!=GameSession.Phase.Menu||g.Has("KEYCARD")||g.Pressure||g.Remaining!=900||Time.timeScale!=1)throw new Exception("Restart retained state");
    Debug.Log("RESTART_SMOKE_PASS: polished scene reload; menu, inventory, pressure, timer and timescale restored. Fixture test, not full manual run.");
    UnityEditor.EditorApplication.Exit(0);step=2;
   }
  }catch(Exception e){Debug.LogError(e);UnityEditor.EditorApplication.Exit(2);}}
 }
}
#endif
