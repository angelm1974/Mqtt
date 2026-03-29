using RabbitMQ.Client;
using System.Text;


internal class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("====== RabbitMQ Producer ======");

        var factory = new ConnectionFactory() 
        { HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        //Tworzymy połączenie i kanał
        using (var connection = factory.CreateConnectionAsync())
        using (var channel = connection.Result.CreateChannelAsync())

        {
             await channel.Result.QueueDeclareAsync(queue: "hello",
                                     durable: false,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

            Console.WriteLine("Podaj wiadomość do wysłania:");   
            string ?message = Console.ReadLine();

            if (!string.IsNullOrEmpty(message))
            {
                var body = Encoding.UTF8.GetBytes(message);

                
                await channel.Result.BasicPublishAsync(exchange: "",
                                         routingKey: "hello",
                                         mandatory: false,
                                         body: body);
                Console.WriteLine($"Wysłano wiadomość: {message}");
            }
            else
            {
                Console.WriteLine("Nie można wysłać pustej wiadomości.");
            }
        }
}
}