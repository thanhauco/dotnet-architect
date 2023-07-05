using Nexus.EventBus.Abstractions;
using Nexus.EventBus.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace Nexus.EventBus.RabbitMQ;

public class EventBusRabbitMQ : IEventBus, IDisposable
{
    private readonly string _brokerName = "nexus_event_bus";
    private readonly IConnection _persistentConnection;
    private readonly ILogger<EventBusRabbitMQ> _logger;
    private readonly IServiceProvider _serviceProvider;
    private IModel _consumerChannel;
    private string _queueName;

    public EventBusRabbitMQ(IConnection persistentConnection, ILogger<EventBusRabbitMQ> logger, IServiceProvider serviceProvider, string queueName = null)
    {
        _persistentConnection = persistentConnection ?? throw new ArgumentNullException(nameof(persistentConnection));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceProvider = serviceProvider;
        _queueName = queueName;
        _consumerChannel = CreateConsumerChannel();
    }

    public void Publish(IntegrationEvent @event)
    {
        if (!_persistentConnection.IsOpen)
        {
            // _persistentConnection.TryConnect();
        }

        using (var channel = _persistentConnection.CreateModel())
        {
            var eventName = @event.GetType().Name;

            channel.ExchangeDeclare(exchange: _brokerName, type: "direct");

            var message = JsonSerializer.Serialize(@event);
            var body = Encoding.UTF8.GetBytes(message);

            var properties = channel.CreateBasicProperties();
            properties.DeliveryMode = 2; // persistent

            channel.BasicPublish(exchange: _brokerName,
                                 routingKey: eventName,
                                 basicProperties: properties,
                                 body: body);
        }
    }

    public void Subscribe<T, TH>()
        where T : IntegrationEvent
        where TH : IIntegrationEventHandler<T>
    {
        var eventName = typeof(T).Name;
        DoInternalSubscription(eventName);
        // Add subscription logic
    }

    public void Unsubscribe<T, TH>()
        where T : IntegrationEvent
        where TH : IIntegrationEventHandler<T>
    {
        var eventName = typeof(T).Name;
        // Remove subscription logic
    }

    private void DoInternalSubscription(string eventName)
    {
        var containsKey = false; // Check if subscription exists

        if (!containsKey)
        {
            if (!_persistentConnection.IsOpen)
            {
                // _persistentConnection.TryConnect();
            }

            using (var channel = _persistentConnection.CreateModel())
            {
                channel.QueueBind(queue: _queueName,
                                  exchange: _brokerName,
                                  routingKey: eventName);
            }
        }
    }

    private IModel CreateConsumerChannel()
    {
        if (!_persistentConnection.IsOpen)
        {
            // _persistentConnection.TryConnect();
        }

        var channel = _persistentConnection.CreateModel();

        channel.ExchangeDeclare(exchange: _brokerName,
                                type: "direct");

        channel.QueueDeclare(queue: _queueName,
                             durable: true,
                             exclusive: false,
                             autoDelete: false,
                             arguments: null);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += async (model, ea) =>
        {
            var eventName = ea.RoutingKey;
            var message = Encoding.UTF8.GetString(ea.Body.ToArray());

            await ProcessEvent(eventName, message);

            channel.BasicAck(ea.DeliveryTag, multiple: false);
        };

        channel.BasicConsume(queue: _queueName,
                             autoAck: false,
                             consumer: consumer);

        return channel;
    }

    private async Task ProcessEvent(string eventName, string message)
    {
        // Process event logic using reflection and service provider
    }

    public void Dispose()
    {
        if (_consumerChannel != null)
        {
            _consumerChannel.Dispose();
        }
    }
}
