using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Threading;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Starting RabbitMQ Consumer...");

        var factory = new ConnectionFactory() 
        { HostName = "localhost",
         UserName = "guest",
         Password = "guest" 
         };

        using (var connection = factory.CreateConnectionAsync())
        using (var channel = connection.Result.CreateChannelAsync())
        {
            channel.Result.QueueDeclareAsync(queue: "hello",
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel.Result);
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine("Received message: {0}", message);
                await Task.Yield(); // Simulate async work
            };

            channel.Result.BasicConsumeAsync(queue: "hello",
                                 autoAck: false,
                                 consumer: consumer);

            Console.WriteLine("Press [enter] to exit.");
            Console.ReadLine();
        }
    }
}