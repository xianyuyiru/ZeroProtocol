using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
 public static class DirectorySignSetup {
  public static void Apply(){
   var sign=GameObject.Find("R07_World/Sign");if(!sign)throw new Exception("Existing Max sign missing");
   var texture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ZeroProtocol/Textures/T07_Directory.png");if(!texture)throw new Exception("Photoshop directory export missing");
   const string path="Assets/ZeroProtocol/Generated/Materials/M_Directory.mat";
   var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(!mat){mat=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(mat,path);}
   // Backlit information panel: preserve text contrast under the close flashlight.
   var shader=Shader.Find("Unlit/Texture");if(!shader)throw new Exception("Directory panel shader missing");mat.shader=shader;mat.mainTexture=texture;
   sign.transform.localScale=Vector3.one*2;
   foreach(var r in sign.GetComponentsInChildren<Renderer>()){var slots=r.sharedMaterials;for(int i=0;i<slots.Length;i++)slots[i]=mat;r.sharedMaterials=slots;}
   EditorUtility.SetDirty(mat);
  }
  public static void Run(){
   const string scene="Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity";
   EditorSceneManager.OpenScene(scene);Apply();AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
   Directory.CreateDirectory("ReviewEvidence");
   var cam=GameObject.Find("PlayerCamera").GetComponent<Camera>();cam.transform.position=new Vector3(-7.4f,1.55f,4.6f);cam.transform.LookAt(GameObject.Find("R07_World/Sign").transform.position);
   var rt=new RenderTexture(1024,1024,24);var previous=RenderTexture.active;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
   var image=new Texture2D(1024,1024,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1024,1024),0,0);image.Apply();File.WriteAllBytes("ReviewEvidence/directory-sign-editor.png",image.EncodeToPNG());
   cam.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
   Debug.Log("DIRECTORY_SIGN_APPLIED: actual Photoshop PNG on existing Max sign; editor render, not manual Play screenshot");
  }
 }
}
