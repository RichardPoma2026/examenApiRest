using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Interfaces
{
    public interface IRabbitMqConsumer
    {
        IAsyncEnumerable<T> ConsumeAsync<T>(string queueName, CancellationToken token);
    }
}
