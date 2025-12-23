using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QueueManangementSystem.Constants;
using QueueManangementSystem.Data;

public class AppointmentConsumerService : BackgroundService
{
    private readonly IServiceProvider _services;
    private IConnection _connection;
    private IModel _channel;

    public AppointmentConsumerService(IServiceProvider services)
    {
        _services = services;

        var factory = new ConnectionFactory { HostName = "localhost" };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        RabbitMqQueueInitializer.DeclareAll(_channel);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += async (sender, args) =>
        {
            var body = args.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            int appointmentId = int.Parse(message);

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            try
            {
                var appointment = await db.Appointments.FindAsync(appointmentId);

                if (appointment == null)
                {
                    // Send to DLQ
                    _channel.BasicPublish("", "appointments.dlq", null, body);
                    _channel.BasicAck(args.DeliveryTag, false);
                    return;
                }

                // Example: mark as 'Processing'
                appointment.Status = AppointmentStatus.Approved;
                
                await db.SaveChangesAsync();

                _channel.BasicAck(args.DeliveryTag, false);
            }
            catch
            {
                // Retry automatically handled by x-dead-letter-routing-key
                _channel.BasicNack(args.DeliveryTag, false, false);
            }
        };

        _channel.BasicConsume("appointments.queue", false, consumer);

        return Task.CompletedTask;
    }
}
