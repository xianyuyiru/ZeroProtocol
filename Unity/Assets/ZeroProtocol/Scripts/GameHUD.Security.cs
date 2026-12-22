using UnityEngine;
namespace ZeroProtocol {
 public sealed partial class GameHUD {
  Camera monitor;
  RenderTexture feed;
  float feedUntil,nextMonitorFrame;
  public void StartSecurityFeed(){
   robot=FindFirstObjectByType<PatrolRobot>();
   if(!robot||monitor)return;
   var mount=new GameObject("ArchiveMonitor");
   mount.transform.SetParent(transform,false);
   mount.transform.position=new Vector3(-3.4f,2.35f,17.35f);
   monitor=mount.AddComponent<Camera>();
   monitor.fieldOfView=51;monitor.nearClipPlane=.08f;monitor.farClipPlane=25;
   monitor.clearFlags=CameraClearFlags.SolidColor;monitor.backgroundColor=Color.black;
   feed=new RenderTexture(512,288,16);
   monitor.targetTexture=feed;feedUntil=Time.time+7;
   TrackRobot();
  }
  void TrackRobot(){monitor.transform.LookAt(robot.transform.position+Vector3.up*.78f);}
  void LateUpdate(){
   if(!monitor)return;
   if(!robot||Time.time>=feedUntil||GameSession.Instance.State!=GameSession.Phase.Playing){CloseFeed();return;}
   monitor.enabled=GameSession.Instance.Modal=="" && Time.unscaledTime>=nextMonitorFrame;
   if(monitor.enabled){TrackRobot();nextMonitorFrame=Time.unscaledTime+(fastGraphics ? .06f:.032f);}
  }
  void CloseFeed(){
   if(monitor){monitor.enabled=false;monitor.targetTexture=null;Destroy(monitor.gameObject);}
   if(feed){feed.Release();Destroy(feed);feed=null;}
  }
  void OnDestroy(){CloseFeed();}
  void DrawSecurityFeed(GameSession g){
   if(!feed||g.Modal!="")return;
   Fill(new Rect(931,145,324,221),panel);
   GUI.DrawTexture(new Rect(937,151,312,175.5f),feed);
   Fill(new Rect(937,327,312*Mathf.Clamp01((feedUntil-Time.time)/7),2),teal);
   Label(944,333,303,30,FacilityText.Face?"监控 07   /   巡逻机器人上线":"CAM 07   /   SECURITY ONLINE",small);
  }
 }
}