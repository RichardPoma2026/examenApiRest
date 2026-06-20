using Examen.Application.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace Examen.Infrastructure.Messaging
{
    public class RabbitMqConsumer : IRabbitMqConsumer
    {
        private readonly ConnectionFactory _factory;

        public RabbitMqConsumer()
        {
            _factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };
        }

        public async IAsyncEnumerable<T> ConsumeAsync<T>(string queueName, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            using var connection = await _factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);
            var tcs = new TaskCompletionSource<T>();

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = JsonSerializer.Deserialize<T>(Encoding.UTF8.GetString(body));
                tcs.SetResult(message!);
                await Task.Yield();
            };

            await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);

            while (!cancellationToken.IsCancellationRequested)
            {
                yield return await tcs.Task;
                tcs = new TaskCompletionSource<T>();
            }
        }
    }
}
