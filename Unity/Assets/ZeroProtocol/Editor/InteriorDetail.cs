using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
 public static class InteriorDetail {
  static Transform root;
  static Material dark,steel,trim,amber;
  static Material Load(string name){
   var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/ZeroProtocol/Generated/Materials/"+name+".mat");
   if(!mat)throw new System.Exception(name);
   return mat;
  }
  static void Part(string name,Vector3 pos,Vector3 size,Material mat,float angle=0){
   var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
   Object.DestroyImmediate(go.GetComponent<Collider>());
   go.name=name;go.transform.SetParent(root,false);
   go.transform.position=pos;go.transform.localScale=size;
   go.transform.rotation=Quaternion.Euler(0,0,angle);
   go.GetComponent<Renderer>().sharedMaterial=mat;
   go.isStatic=true;
  }
  public static void Apply(){
   var pod=GameObject.Find("R07_World/Devices/ContainmentPod");
   if(!pod||!pod.GetComponent<DeviceAction>())throw new System.Exception("Containment pod root missing");
   pod.transform.position=new Vector3(4.8f,0,6.85f);
   Physics.SyncTransforms();
   Debug.Log("POD_BOUNDS "+pod.GetComponent<Collider>().bounds);
   StationDetail.Apply();
   if(GameObject.Find("InteriorDetail"))return;
   root=new GameObject("InteriorDetail").transform;
   dark=Load("P_Charcoal");steel=Load("P_SatinSteel");trim=Load("P_TealTrim");amber=Load("RobotAmber");
   foreach(float x in new[]{-5f,5f})foreach(float z in new[]{-4.7f,4.7f}){
    var accent=z<0?amber:trim;
    foreach(int side in new[]{-1,1}){
     Part("ServiceRail",new Vector3(x+side*1.65f,3.09f,z),new Vector3(.11f,.12f,6.32f),dark);
     Part("ServiceConduit",new Vector3(x+side*1.65f,3.025f,z),new Vector3(.045f,.022f,6.28f),accent);
     float wall=x+side*4.86f;
     Part("WallSkirt",new Vector3(wall,.18f,z),new Vector3(.08f,.24f,6.3f),dark);
     Part("WallGuide",new Vector3(wall,.32f,z),new Vector3(.09f,.036f,6.3f),accent);
     Part("EntryMark",new Vector3(x+side*.72f,.006f,Mathf.Sign(z)*1.89f),new Vector3(.055f,.006f,1.32f),accent);
     float bay=z+side*1.38f;
     Part("CeilingCrossbar",new Vector3(x,3.075f,bay),new Vector3(3.4f,.105f,.36f),steel);
     Part("Recess",new Vector3(x,3.013f,bay),new Vector3(2.84f,.03f,.29f),dark);
     for(int i=-1;i<=1;i++)Part("Diffuser",new Vector3(x+i*.89f,2.993f,bay),new Vector3(.84f,.016f,.135f),accent);
    }
   }
   var fan=Object.FindFirstObjectByType<FanMotor>();
   var center=fan.rotor.position;
   var box=fan.GetComponent<BoxCollider>();
   center.z=box.bounds.min.z-.025f;
   for(int i=0;i<24;i++){
    float a=i*15*Mathf.Deg2Rad;
    Part("GuardRim",center+new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*.56f,new Vector3(.15f,.034f,.045f),steel,i*15+90);
   }
   for(int i=-4;i<=4;i++){
    float offset=i*.115f;
    Part("GuardWire",center+Vector3.right*offset,new Vector3(.012f,2*Mathf.Sqrt(.56f*.56f-offset*offset),.018f),steel);
   }
   Debug.Log("INTERIOR_DETAIL count="+root.childCount+" guard="+center);
  }
  public static void Run(){
   EditorSceneManager.OpenScene("Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity");
   Apply();
   if(!EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene()))throw new System.Exception("Scene save failed");
  }
 }
}