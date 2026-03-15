using Integraciones.Domain.Entities;
using Integraciones.Infrastructure.Interfaces;
using Integraciones.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Infrastructure.Logging
{
    public class DatabaseLoggerService : ILoggerService
    {
        private readonly IntegracionesContext _context;

        public DatabaseLoggerService(IntegracionesContext context)
        {
            _context = context;
        }

        public void Log(string message)
        {
            var logEntry = new LogEntry { Message = message };
            _context.Logs.Add(logEntry);
            _context.SaveChanges();
        }
    }
}
