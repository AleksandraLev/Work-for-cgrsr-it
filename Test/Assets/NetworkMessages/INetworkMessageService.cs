using System;
using Mirror;

namespace NetworkMessages
{
    public interface INetworkMessageService
    {
        event Action<NetworkConnectionToClient, string, bool> ServerSubscriptionChanged;

        void StartServer();
        void StopServer();
        void ClientConnected();
        void ClientDisconnected();
        void ServerDisconnected(NetworkConnectionToClient connection);

        void Subscribe<T>(Action<T> handler) where T : struct, NetworkMessage;
        void Unsubscribe<T>() where T : struct, NetworkMessage;
        bool IsSubscribed<T>(NetworkConnectionToClient connection) where T : struct, NetworkMessage;
        bool Send<T>(NetworkConnectionToClient connection, T message, int channelId = Channels.Reliable)
            where T : struct, NetworkMessage;
        int SendToSubscribers<T>(T message, int channelId = Channels.Reliable)
            where T : struct, NetworkMessage;
    }
}
