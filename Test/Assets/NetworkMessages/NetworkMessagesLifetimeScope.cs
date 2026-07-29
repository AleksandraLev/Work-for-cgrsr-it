using VContainer;
using VContainer.Unity;

namespace NetworkMessages
{
    public sealed class NetworkMessagesLifetimeScope : LifetimeScope
    {
        private DemoNetworkManager _networkManager;

        public void Initialize(DemoNetworkManager networkManager)
        {
            _networkManager = networkManager;
        }

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<MirrorNetworkMessageService>(Lifetime.Singleton)
                .As<INetworkMessageService>()
                .AsSelf();
            builder.RegisterComponent(_networkManager);
            builder.RegisterEntryPoint<DemoScenario>();
        }
    }
}
