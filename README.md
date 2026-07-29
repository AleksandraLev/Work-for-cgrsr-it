Тестовое задание: сервис отправки сетевых сообщений (NetworkMessages) между сервером и клиентом с использованием плагина Mirror, но не меняя его.

Версиии:
- Unity `2022.3.62f3`;
- Mirror `96.10.0` (исходники плагина находятся в `Assets/Mirror`);
- VContainer `1.19.0`.


## Запуск демонстрации

1. Открыть папку `Test` в Unity Hub.
2. Открыть `Assets/Scenes/SampleScene`.
3. Запустить Play Mode.
4. Нажать Start Host.
5. В Console появятся сообщения о подписке и: `HelloMessage received: Hello Client!`.


## Как работает сервис

INetworkMessageService.Subscribe<T> выполняет операции в безопасном порядке:

1. Регистрирует клиентский обработчик T в Mirror;
2. Отправляет серверу служебный SubscriptionChangeMessage;
3. Сервер сохраняет подписку для конкретного connectionId;
4. Send<T> проверяет подписку и только затем вызывает NetworkConnection.Send.

Таким образом, сообщение пользовательского типа никогда не отправляется клиенту без обработчика. Отписки и отключения очищают состояние. Служебный тип регистрируется сервисом на сервере до приёма запросов.

Основные файлы:
- `MirrorNetworkMessageService.cs` — реализация подписок и отправки, проверка подписок.
- `INetworkMessageService.cs` — публичный контракт сетевого сервиса. Интерфейс реализует `MirrorNetworkMessageService.cs`.
- `NetworkMessagesLifetimeScope.cs` — регистрация сервиса в VContainer.
- `DemoScenario.cs` — сценарий HelloMessage (Отправляет "Hello Client!").
- `NetworkMessagesBootstrap.cs` — Компоненты создаются программно перед загрузкой сцены.
