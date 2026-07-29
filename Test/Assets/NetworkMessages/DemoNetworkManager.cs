using System;
using Mirror;
using UnityEngine;
using VContainer;

namespace NetworkMessages
{
    public sealed class DemoNetworkManager : NetworkManager
    {
        private INetworkMessageService _messages;

        public event Action ClientConnectedEvent;

        [Inject]
        public void Construct(INetworkMessageService messages)
        {
            _messages = messages;
        }

        public override void OnStartServer()
        {
            _messages.StartServer();
        }

        public override void OnStopServer()
        {
            _messages.StopServer();
        }

        public override void OnClientConnect()
        {
            base.OnClientConnect();
            _messages.ClientConnected();
            ClientConnectedEvent?.Invoke();
        }

        public override void OnClientDisconnect()
        {
            _messages.ClientDisconnected();
            base.OnClientDisconnect();
        }

        public override void OnServerDisconnect(NetworkConnectionToClient connection)
        {
            _messages.ServerDisconnected(connection);
            base.OnServerDisconnect(connection);
        }

        private void OnGUI()
        {
            const int width = 180;
            const int height = 32;
            GUILayout.BeginArea(new Rect(16, 16, width, 180), GUI.skin.box);
            GUILayout.Label($"Network: {mode}");

            if (!NetworkClient.active && !NetworkServer.active)
            {
                if (GUILayout.Button("Start Host", GUILayout.Height(height)))
                    StartHost();
                if (GUILayout.Button("Start Server", GUILayout.Height(height)))
                    StartServer();
                if (GUILayout.Button("Start Client", GUILayout.Height(height)))
                    StartClient();
            }
            else
            {
                if (GUILayout.Button("Stop", GUILayout.Height(height)))
                {
                    if (mode == NetworkManagerMode.Host) StopHost();
                    else if (mode == NetworkManagerMode.ServerOnly) StopServer();
                    else StopClient();
                }
            }

            GUILayout.EndArea();
        }
    }
}
