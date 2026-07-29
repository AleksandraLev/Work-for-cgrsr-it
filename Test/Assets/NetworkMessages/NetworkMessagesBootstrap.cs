using Mirror;
using kcp2k;
using UnityEngine;

namespace NetworkMessages
{
    public static class NetworkMessagesBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateCompositionRoot()
        {
            if (Object.FindObjectOfType<DemoNetworkManager>() != null)
                return;

            var root = new GameObject("[NetworkMessages]");
            root.SetActive(false);
            Object.DontDestroyOnLoad(root);

            var transport = root.AddComponent<KcpTransport>();
            var manager = root.AddComponent<DemoNetworkManager>();
            manager.transport = transport;
            manager.autoCreatePlayer = false;
            manager.networkAddress = "localhost";

            var scope = root.AddComponent<NetworkMessagesLifetimeScope>();
            scope.Initialize(manager);
            root.SetActive(true);
        }
    }
}
