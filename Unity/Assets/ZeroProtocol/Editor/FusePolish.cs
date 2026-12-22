using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
 public static class FusePolish {
  public static void Apply(){
   var drawer=UnityEngine.Object.FindFirstObjectByType<DrawerController>();var fuse=drawer.contents;
   var old=fuse.transform.Find("FuseVisual");if(old)UnityEngine.Object.DestroyImmediate(old.gameObject);
   Vector3 worldScale=fuse.transform.lossyScale;fuse.transform.localScale=new Vector3(fuse.transform.localScale.x/worldScale.x,fuse.transform.localScale.y/worldScale.y,fuse.transform.localScale.z/worldScale.z);fuse.GetComponent<BoxCollider>().size=new Vector3(.23f,.12f,.12f);
   var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZeroProtocol/Models/Fuse/Fuse.fbx");if(!source)throw new Exception("Real Fuse FBX missing");
   var model=(GameObject)PrefabUtility.InstantiatePrefab(source);model.name="FuseVisual";
   var rs=model.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
   float s=.28f/b.size.x;model.transform.localScale*=s;
   Debug.Log("FUSE_SOURCE_BOUNDS "+b);foreach(var r in rs)Debug.Log("FUSE_PART "+r.name+" "+r.bounds);
   model.transform.position=fuse.transform.position-b.center*s+Vector3.down*.024f;
   model.transform.SetParent(fuse.transform,true);
   foreach(var r in rs){var slots=r.sharedMaterials;for(int i=0;i<slots.Length;i++){
    string n=slots[i].name;string p="Assets/ZeroProtocol/Generated/Materials/"+n+".mat";
    var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(!m){m=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(m,p);}
    m.color=n.Contains("Ceramic")?new Color(.58f,.55f,.44f):n.Contains("Steel")?new Color(.42f,.50f,.55f):n.Contains("Amber")?new Color(.95f,.52f,.06f):new Color(.025f,.045f,.055f);
    m.SetFloat("_Metallic",n.Contains("Steel")?.85f:.05f);m.SetFloat("_Glossiness",n.Contains("Steel")?.65f:.25f);EditorUtility.SetDirty(m);slots[i]=m;
   }r.sharedMaterials=slots;}
   fuse.GetComponent<Renderer>().enabled=false;
   fuse.GetComponent<PickupItem>().prompt="Take ceramic fuse / power cabinet spare";
  }
  public static void Run(){EditorSceneManager.OpenScene("Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity");Apply();AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());Debug.Log("FUSE_MODEL_APPLIED real FBX; pickup collider preserved");
   var drawer=UnityEngine.Object.FindFirstObjectByType<DrawerController>();drawer.drawer.localPosition+=drawer.localTravel;drawer.contents.SetActive(true);
   var cam=GameObject.Find("PlayerCamera").GetComponent<Camera>();cam.transform.position=drawer.contents.transform.position+new Vector3(.20f,.60f,-.55f);cam.transform.LookAt(drawer.contents.transform.position);
   var rt=new RenderTexture(1024,768,24);var prior=RenderTexture.active;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var image=new Texture2D(1024,768,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1024,768),0,0);image.Apply();System.IO.Directory.CreateDirectory("ReviewEvidence");System.IO.File.WriteAllBytes("ReviewEvidence/fuse-editor.png",image.EncodeToPNG());cam.targetTexture=null;RenderTexture.active=prior;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
  }
 }
}

