using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
    public static class RobotPatrolSmoke {
        public static void Run(){EditorSceneManager.OpenScene("Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity");new GameObject("RobotPatrolProbe").AddComponent<RobotPatrolProbe>();EditorApplication.isPlaying=true;}
    }
}
