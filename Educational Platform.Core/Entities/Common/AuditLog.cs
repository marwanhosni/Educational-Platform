using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Entities;
public class AuditLog : BaseEntity
{
    public string? UserId { get; set; }      
    public string? UserName { get; set; }      
    public string Action { get; set; } = string.Empty;       // نوع العملية (e.g., ApproveStudent, ChangeGroup)
    public string EntityName { get; set; } = string.Empty;   // اسم الجدول/الكيان المتأثر (e.g., StudentProfile)
    public string? EntityId { get; set; }     // معرّف السجل المتأثر
    public string? Details { get; set; }      
    public string? IpAddress { get; set; }   
}