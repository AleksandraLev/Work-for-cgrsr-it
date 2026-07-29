using System;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace NetworkMessages
{
    public sealed class MirrorNetworkMessageService : INetworkMessageService, IDisposable
    {
        private readonly Dictionary<int, HashSet<string>> _serverSubscriptions = new();
        private readonly HashSet<string> _clientSubscriptions = new();
        private bool _serverHandlerRegistered;

        public event Action<NetworkConnectionToClient, string, bool> ServerSubscriptionChanged;

        public void StartServer()
        {
            if (_serverHandlerRegistered)
                return;

            NetworkServer.RegisterHandler<SubscriptionChangeMessage>(OnSubscriptionChanged, false);
            _serverHandlerRegistered = true;
        }

        public void StopServer()
        {
            if (_serverHandlerRegistered)
            {
                NetworkServer.UnregisterHandler<SubscriptionChangeMessage>();
                _serverHandlerRegistered = false;
            }

            _serverSubscriptions.Clear();
        }

        public void ClientConnected()
        {
            // Subscriptions are connection-scoped. Callers subscribe after this callback.
            _clientSubscriptions.Clear();
        }

        public void ClientDisconnected()
        {
            _clientSubscriptions.Clear();
        }

        public void ServerDisconnected(NetworkConnectionToClient connection)
        {
            if (connection != null)
                _serverSubscriptions.Remove(connection.connectionId);
        }

        public void Subscribe<T>(Action<T> handler) where T : struct, NetworkMessage
        {
            if (handler == null)
                throw new ArgumentNullException(nameof(handler));
            if (!NetworkClient.isConnected)
                throw new InvalidOperationException("The client must be connected before subscribing.");

            var messageType = TypeKey<T>();
            NetworkClient.RegisterHandler<T>(handler, false);

            if (_clientSubscriptions.Add(messageType))
            {
                NetworkClient.Send(new SubscriptionChangeMessage
                {
                    MessageType = messageType,
                    Subscribe = true
                });
            }
        }

        public void Unsubscribe<T>() where T : struct, NetworkMessage
        {
            var messageType = TypeKey<T>();
            NetworkClient.UnregisterHandler<T>();

            if (_clientSubscriptions.Remove(messageType) && NetworkClient.isConnected)
            {
                NetworkClient.Send(new SubscriptionChangeMessage
                {
                    MessageType = messageType,
                    Subscribe = false
                });
            }
        }

        public bool IsSubscribed<T>(NetworkConnectionToClient connection) where T : struct, NetworkMessage
        {
            return connection != null
                   && _serverSubscriptions.TryGetValue(connection.connectionId, out var types)
                   && types.Contains(TypeKey<T>());
        }

        public bool Send<T>(NetworkConnectionToClient connection, T message, int channelId = Channels.Reliable)
            where T : struct, NetworkMessage
        {
            if (!NetworkServer.active)
                throw new InvalidOperationException("The server is not running.");
            if (!IsSubscribed<T>(connection))
                return false;

            connection.Send(message, channelId);
            return true;
        }

        public int SendToSubscribers<T>(T message, int channelId = Channels.Reliable)
            where T : struct, NetworkMessage
        {
            if (!NetworkServer.active)
                throw new InvalidOperationException("The server is not running.");

            var sent = 0;
            foreach (var connection in NetworkServer.connections.Values)
            {
                if (Send(connection, message, channelId))
                    sent++;
            }

            return sent;
        }

        public void Dispose()
        {
            StopServer();
            _clientSubscriptions.Clear();
            ServerSubscriptionChanged = null;
        }

        private void OnSubscriptionChanged(
            NetworkConnectionToClient connection,
            SubscriptionChangeMessage message)
        {
            if (string.IsNullOrWhiteSpace(message.MessageType))
                return;

            if (!_serverSubscriptions.TryGetValue(connection.connectionId, out var types))
            {
                types = new HashSet<string>();
                _serverSubscriptions.Add(connection.connectionId, types);
            }

            if (message.Subscribe)
                types.Add(message.MessageType);
            else
                types.Remove(message.MessageType);

            Debug.Log($"Client {connection.connectionId} " +
                      $"{(message.Subscribe ? "subscribed to" : "unsubscribed from")} {message.MessageType}");
            ServerSubscriptionChanged?.Invoke(connection, message.MessageType, message.Subscribe);
        }

        public static string TypeKey<T>() where T : struct, NetworkMessage
        {
            return typeof(T).AssemblyQualifiedName;
        }
    }
}
