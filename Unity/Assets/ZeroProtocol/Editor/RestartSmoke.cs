using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
 public static class RestartSmoke {
  public static void Run(){
   const string scene="Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity";
   EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene,true)};
   EditorSceneManager.OpenScene(scene);new GameObject("RestartSmokeProbe").AddComponent<RestartSmokeProbe>();EditorApplication.isPlaying=true;
  }
 }
}
