using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;
namespace ZeroProtocol.Editor {
 public static class ArtReviewValidation {
  static UnityEditor.PackageManager.Requests.ListRequest request;
  public static void Run(){
   ObservationPolish.Build();
   Directory.CreateDirectory("ReviewEvidence");
   var cam=GameObject.Find("PlayerCamera").GetComponent<Camera>();
   Capture(cam,new Vector3(-5,1.62f,11.5f),new Vector3(0,180,0),"entrance");
   Capture(cam,new Vector3(-5,1.62f,9),new Vector3(5,-45,0),"seating");
   request=Client.List(true,true);EditorApplication.update+=Poll;
  }
  static void Poll(){if(!request.IsCompleted)return;EditorApplication.update-=Poll;var report=new StringBuilder();
   report.AppendLine("Status: "+request.Status);if(request.Error!=null)report.AppendLine(request.Error.message);
   if(request.Result!=null)foreach(var p in request.Result){report.AppendLine(p.name+" "+p.version);if(p.errors!=null)foreach(var e in p.errors)report.AppendLine("PACKAGE ERROR: "+e.message);}
   File.WriteAllText("ReviewEvidence/packages.txt",report.ToString());Debug.Log(report.ToString());EditorApplication.Exit(request.Error==null?0:2);
  }
  static void Capture(Camera cam,Vector3 pos,Vector3 angles,string name){
   cam.transform.position=pos;cam.transform.rotation=Quaternion.Euler(angles);
   var rt=new RenderTexture(1280,720,24);var prior=RenderTexture.active;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
   var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();File.WriteAllBytes("ReviewEvidence/"+name+"-editor-render.png",image.EncodeToPNG());
   cam.targetTexture=null;RenderTexture.active=prior;Object.DestroyImmediate(image);Object.DestroyImmediate(rt);
  }
 }
}
