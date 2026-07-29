using Mirror;

namespace NetworkMessages
{
    internal struct SubscriptionChangeMessage : NetworkMessage
    {
        public string MessageType;
        public bool Subscribe;
    }
}
