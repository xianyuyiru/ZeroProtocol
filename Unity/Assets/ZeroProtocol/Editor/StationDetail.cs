using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using Id=ZeroProtocol.EquipmentDisplay.SystemId;
namespace ZeroProtocol.Editor {
 public static class StationDetail {
  static Transform root;
  static Material dark,steel,amber,ink;
  static Material Mat(string id){
   var m=AssetDatabase.LoadAssetAtPath<Material>("Assets/ZeroProtocol/Generated/Materials/"+id+".mat");
   if(!m)throw new System.Exception(id);
   return m;
  }
  static void Strip(Transform parent,Vector3 local,Vector3 scale,Material mat,float yaw=0){
   var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
   Object.DestroyImmediate(o.GetComponent<Collider>());
   o.name="Trim";o.transform.SetParent(parent,false);
   o.transform.localPosition=local;o.transform.localScale=scale;
   o.transform.localRotation=Quaternion.Euler(0,yaw,0);
   o.GetComponent<Renderer>().sharedMaterial=mat;
  }
  static void Panel(string label,Vector3 at,float yaw,float width,Id? id=null){
   var t=new GameObject("Panel_"+label).transform;
   t.SetParent(root,false);t.position=at;t.rotation=Quaternion.Euler(0,yaw,0);
   float h=width*.235f;
   Strip(t,Vector3.zero,new Vector3(width,h,.042f),steel);
   Strip(t,Vector3.back*.023f,new Vector3(width*.96f,h*.86f,.012f),dark);
   Strip(t,new Vector3(-width*.45f,0,-.031f),new Vector3(.012f,h*.66f,.006f),amber);
   var text=new GameObject("Readout").AddComponent<TextMesh>();
   text.transform.SetParent(t,false);text.transform.localPosition=Vector3.back*.034f;
   text.fontSize=52;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;
   text.characterSize=width*.022f;text.text=label;text.color=new Color(1,.72f,.26f);
   text.GetComponent<Renderer>().sharedMaterial=ink;
   if(id.HasValue){var display=t.gameObject.AddComponent<EquipmentDisplay>();display.systemId=id.Value;display.caption=text;}
  }
  static void AddBypass(){
   if(GameObject.Find("BypassHousing"))return;
   root=new GameObject("BypassHousing").transform;
   dark=Mat("P_Charcoal");steel=Mat("P_SatinSteel");amber=Mat("RobotAmber");ink=Mat("M_WorldText");
   Strip(root,new Vector3(9.75f,1.05f,-3.9f),new Vector3(.31f,.56f,.42f),steel);
   Strip(root,new Vector3(9.88f,1.05f,-3.9f),new Vector3(.055f,.85f,.69f),dark);
   Strip(root,new Vector3(9.18f,1.05f,-3.9f),new Vector3(.04f,.57f,.45f),dark);
   Panel("BYPASS",new Vector3(9.15f,1.25f,-3.9f),90,.4f);
   Strip(root,new Vector3(9.14f,.99f,-3.9f),new Vector3(.045f,.28f,.13f),steel);
   Strip(root,new Vector3(9.095f,.94f,-3.9f),new Vector3(.085f,.075f,.28f),amber);
  }
  public static void Apply(){
   AddBypass();
   if(GameObject.Find("StationDetail"))return;
   root=new GameObject("StationDetail").transform;
   dark=Mat("P_Charcoal");steel=Mat("P_SatinSteel");amber=Mat("RobotAmber");ink=Mat("M_WorldText");
   GameObject.Find("R07_World/Devices/PowerCabinet").transform.rotation=Quaternion.Euler(0,180,0);

   foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
    if(t.name=="ServerRack"&&t.position.z<0&&t.GetComponent<DeviceAction>())t.rotation=Quaternion.Euler(0,180,0);
   GameObject.Find("R07_World/Devices/CardReader").transform.rotation=Quaternion.Euler(0,90,0);
   Physics.SyncTransforms();
   Panel("GRID  /  FUSE",new Vector3(-8,1.604f,-4.879f),180,.74f,Id.Grid);
   Panel("SCAN  CARD",new Vector3(8.32f,1.43f,-2.4f),90,.44f,Id.Reader);
   Panel("FAN  REQUIRED",new Vector3(7.1f,1.15f,5.5f),0,.79f,Id.Cooling);
   Panel("PUSH  >",new Vector3(7.24f,.28f,-5.2f),90,.78f,Id.Pressure);
   Panel("EXIT  /  LOCK",new Vector3(9.486f,1.22f,1.08f),90,.5f,Id.Exit);
   Panel("LOG  A",new Vector3(-6.1f,1.15f,5.1f),0,.34f);
   Panel("LOG  B",new Vector3(-1.7f,1.15f,-5.92f),180,.34f);
   for(int side=-1;side<=1;side+=2){
    for(int i=0;i<9;i++)Strip(root,new Vector3(2.55f+i*.42f,.009f,-5.2f+side*.68f),new Vector3(.27f,.009f,.05f),amber);
    for(int i=0;i<2;i++)Strip(root,new Vector3(4.95f+i*.49f,.009f,-5.2f+side*.13f),new Vector3(.38f,.01f,.065f),amber,side*43);
   }
   Debug.Log("STATIONS "+root.childCount);
  }
  public static void Run(){
   EditorSceneManager.OpenScene("Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity");
   Apply();
   if(!EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene()))throw new System.Exception("Save failed");
   var player=Object.FindFirstObjectByType<PlayerController>();
   player.flashlight.intensity=1.1f;
   var cam=player.view;
   var rt=new RenderTexture(800,450,24);
   var old=RenderTexture.active;
   var tex=new Texture2D(800,450,TextureFormat.RGB24,false);
   foreach(var shot in new[]{
    ("reader",new Vector3(7,1.62f,-3),new Vector3(8.5f,1.18f,-2.4f)),
    ("grid",new Vector3(-7.5f,1.62f,-3.55f),new Vector3(-8,1,-5.3f)),
    ("cart",new Vector3(3,1.62f,-3),new Vector3(5.2f,.4f,-5.2f)),
    ("core",new Vector3(5,1.62f,2),new Vector3(5,1,6))}){
    cam.transform.position=shot.Item2;cam.transform.LookAt(shot.Item3);
    cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
    tex.ReadPixels(new Rect(0,0,800,450),0,0);tex.Apply();
    File.WriteAllBytes("ReviewEvidence/station-"+shot.Item1+".png",tex.EncodeToPNG());
   }
   cam.targetTexture=null;RenderTexture.active=old;Object.DestroyImmediate(rt);Object.DestroyImmediate(tex);
  }
 }
}