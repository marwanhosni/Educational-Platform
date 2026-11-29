using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Interface;
public interface IAuditService
{
    Task LogAsync(string action, string entityName, string? entityId = null, string? details = null);
}
