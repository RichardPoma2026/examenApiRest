using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Application.Interfaces
{
    public interface IRabbitMqPublisher
    {
        Task PublishExportMessageAsync(Guid exportacionId);
    }
}
