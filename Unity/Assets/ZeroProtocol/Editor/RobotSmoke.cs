using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
    public static class RobotSmoke {
        public static void Run(){RobotSetup.Build();new GameObject("RobotSmokeProbe").AddComponent<RobotSmokeProbe>();EditorApplication.isPlaying=true;}
    }
}
