using Microsoft.EntityFrameworkCore.Metadata;
using RabbitMQ.Client;
using System.Text;

public interface IRabbitMqService
{
    void PublishAppointmentCreated(int appointmentId);
}

public class RabbitMqService : IRabbitMqService
{
    private readonly IConnection _connection;
    private readonly RabbitMQ.Client.IModel _channel;

    public RabbitMqService()
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        RabbitMqQueueInitializer.DeclareAll(_channel);

        // Declare main queue
        _channel.QueueDeclare(
            queue: "appointments.queue",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object>
            {
                { "x-dead-letter-exchange", "appointments.dlx" },
                { "x-dead-letter-routing-key", "appointments.retry" }
            });

        

    }

    public void PublishAppointmentCreated(int appointmentId)
    {
        var message = Encoding.UTF8.GetBytes(appointmentId.ToString());
        var props = _channel.CreateBasicProperties();
        props.Persistent = true;

        _channel.BasicPublish(
            exchange: "",
            routingKey: "appointments.queue",
            basicProperties: props,
            body: message);
    }
}
