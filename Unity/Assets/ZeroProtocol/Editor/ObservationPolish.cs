using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
 public static class ObservationPolish {
  public static void Preview(){EditorSceneManager.OpenScene(Root+"/Scenes/R07_Art.unity");EditorApplication.isPlaying=true;}
  const string Root="Assets/ZeroProtocol/Generated";
  static Material metal,dark,trim;
  static Material Finish(string name,Color color,float smooth){
   string path=Root+"/Materials/"+name+".mat";
   var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(m,path);}
   m.color=color;m.SetFloat("_Metallic",.35f);m.SetFloat("_Glossiness",smooth);EditorUtility.SetDirty(m);return m;
  }
  static GameObject Asset(string name,Vector3 position,float yaw,float height){
   var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZeroProtocol/Models/Observation/"+name+".fbx");
   if(!source)throw new Exception("Missing actual Max FBX: "+name);
   var root=new GameObject(name);var model=(GameObject)PrefabUtility.InstantiatePrefab(source);model.transform.SetParent(root.transform,false);
   var rs=model.GetComponentsInChildren<Renderer>();if(rs.Length==0)throw new Exception("Empty FBX "+name);
   var bounds=rs[0].bounds;foreach(var r in rs)bounds.Encapsulate(r.bounds);
   if(bounds.size.y<=0)throw new Exception("Invalid FBX bounds");
   float scale=height/bounds.size.y;model.transform.localScale*=scale;model.transform.localPosition=new Vector3(-bounds.center.x,-bounds.min.y,-bounds.center.z)*scale;
   foreach(var r in rs){var mats=r.sharedMaterials;for(int i=0;i<mats.Length;i++){string n=mats[i]?mats[i].name:"";mats[i]=n.Contains("Dark")?dark:n.Contains("Light")?trim:metal;}r.sharedMaterials=mats;}
   root.transform.position=position;root.transform.rotation=Quaternion.Euler(0,yaw,0);return root;
  }
  public static void Build(){
   EditorSceneManager.OpenScene(Root+"/Scenes/R07.unity");
   metal=Finish("P_SatinSteel",new Color(.28f,.34f,.36f),.48f);dark=Finish("P_Charcoal",new Color(.035f,.055f,.065f),.24f);trim=Finish("P_TealTrim",new Color(.12f,.52f,.48f),.5f);
   foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
    if(t.name=="ObservationBench"||t.name=="BenchLeg")UnityEngine.Object.DestroyImmediate(t.gameObject);
   }
   foreach(float x in new[]{-8.3f,-1.7f}){
    var bench=Asset("ObservationBench",new Vector3(x,0,11.9f),0,.99f);
    var c=bench.AddComponent<BoxCollider>();c.center=new Vector3(0,.45f,0);c.size=new Vector3(1.9f,.9f,.64f);
   }
   foreach(float z in new[]{9f,11f,13f}){Asset("ObservationPanel",new Vector3(-9.84f,0,z),90,3);Asset("ObservationPanel",new Vector3(-.16f,0,z),-90,3);}
   Asset("ObservationDoorFrame",new Vector3(-5,0,8),0,2.8f);Asset("ObservationDoorFrame",new Vector3(-5,0,14),0,2.8f);
   foreach(var label in UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None)){
    if(label.text=="CONTROL / POWER"){label.text="CONTROL";label.characterSize=.032f;label.transform.position=new Vector3(-5,2.67f,8.23f);}
    if(label.text=="OBSERVATION"){label.characterSize=.032f;label.transform.position=new Vector3(-5,2.67f,7.77f);}
    if(label.text=="INCIDENT ARCHIVE"){label.text="ARCHIVE 07";label.characterSize=.032f;label.transform.position=new Vector3(-5,2.67f,13.77f);}
   }
   foreach(var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(l.name=="ObservationLight"){l.intensity=.85f;l.color=new Color(.65f,.78f,.85f);}
   for(int i=0;i<3;i++){
    var bar=GameObject.CreatePrimitive(PrimitiveType.Cube);bar.name="ObservationCeilingFixture";bar.transform.position=new Vector3(-5,3.08f,9+i*2);bar.transform.localScale=new Vector3(3,.08f,.18f);bar.GetComponent<Renderer>().sharedMaterial=trim;UnityEngine.Object.DestroyImmediate(bar.GetComponent<Collider>());
    var lamp=new GameObject("ObservationWarmPool");lamp.transform.position=new Vector3(-5,2.85f,9+i*2);var light=lamp.AddComponent<Light>();light.type=LightType.Point;light.color=new Color(1,.81f,.59f);light.intensity=.9f;light.range=4.5f;light.shadows=LightShadows.Soft;
   }
   RobotSetup.AddToScene();
   RobotArtSetup.Apply();
   DirectorySignSetup.Apply();
   FusePolish.Apply();
   InteriorDetail.Apply();
   AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),Root+"/Scenes/R07_Art.unity");
   Debug.Log("OBSERVATION_POLISH_BUILT actual FBX required; visual acceptance pending");
   var scenes=new System.Collections.Generic.List<EditorBuildSettingsScene>();
   scenes.Add(new EditorBuildSettingsScene(Root+"/Scenes/R07_Art.unity",true));
   foreach(var scene in EditorBuildSettings.scenes)if(scene.path!=Root+"/Scenes/R07_Art.unity")scenes.Add(scene);
   EditorBuildSettings.scenes=scenes.ToArray();
  }
 }
}
