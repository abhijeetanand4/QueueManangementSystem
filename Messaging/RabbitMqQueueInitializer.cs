using RabbitMQ.Client;

public static class RabbitMqQueueInitializer
{
    public static void DeclareAll(IModel channel)
    {
        // 1. Dead Letter Exchange
        channel.ExchangeDeclare(
            exchange: "appointments.dlx",
            type: ExchangeType.Direct,
            durable: true
        );

        // 2. Main queue
        channel.QueueDeclare(
            queue: "appointments.queue",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object>
            {
                { "x-dead-letter-exchange", "appointments.dlx" },
                { "x-dead-letter-routing-key", "appointments.retry" }
            }
        );

        // 3. Retry queue (10s delay)
        channel.QueueDeclare(
            queue: "appointments.retry",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object>
            {
                { "x-message-ttl", 10000 },
                { "x-dead-letter-exchange", "" }, // default exchange
                { "x-dead-letter-routing-key", "appointments.queue" }
            }
        );

        // 4. Dead Letter Queue
        channel.QueueDeclare(
            queue: "appointments.dlq",
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        // 5. Bind retry & DLQ to DLX
        channel.QueueBind(
            queue: "appointments.retry",
            exchange: "appointments.dlx",
            routingKey: "appointments.retry"
        );

        channel.QueueBind(
            queue: "appointments.dlq",
            exchange: "appointments.dlx",
            routingKey: "appointments.dlq"
        );
    }
}
