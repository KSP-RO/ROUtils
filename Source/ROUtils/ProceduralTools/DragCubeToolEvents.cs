using UnityEngine.SceneManagement;

namespace ROUtils
{
    internal class DragCubeToolEvents : HostedSingleton
    {
        public static new DragCubeToolEvents Instance { get; private set; }

        public DragCubeToolEvents(SingletonHost host) : base(host)
        {
            Instance = this;
        }

        public override void Awake()
        {
            SceneManager.sceneLoaded += SceneLoaded;
        }

        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            DragCubeTool.ClearStaticState();
        }
    }
}
