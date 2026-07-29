using System;
using Mirror;
using UnityEngine;
using VContainer.Unity;

namespace NetworkMessages
{
    public sealed class DemoScenario : IStartable, IDisposable
    {
        private readonly INetworkMessageService _messages;
        private readonly DemoNetworkManager _networkManager;

        public DemoScenario(INetworkMessageService messages, DemoNetworkManager networkManager)
        {
            _messages = messages;
            _networkManager = networkManager;
        }

        public void Start()
        {
            _networkManager.ClientConnectedEvent += OnClientConnected;
            _messages.ServerSubscriptionChanged += OnServerSubscriptionChanged;
        }

        public void Dispose()
        {
            _networkManager.ClientConnectedEvent -= OnClientConnected;
            _messages.ServerSubscriptionChanged -= OnServerSubscriptionChanged;
        }

        private void OnClientConnected()
        {
            _messages.Subscribe<HelloMessage>(
                message => Debug.Log($"HelloMessage received: {message.Text}"));
        }

        private void OnServerSubscriptionChanged(
            NetworkConnectionToClient connection,
            string messageType,
            bool subscribed)
        {
            if (!subscribed || messageType != MirrorNetworkMessageService.TypeKey<HelloMessage>())
                return;

            _messages.Send(connection, new HelloMessage { Text = "Hello Client!" });
        }
    }
}
