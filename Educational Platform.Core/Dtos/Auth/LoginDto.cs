using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Dtos.Auth;
public class LoginDto
{
    [Required(ErrorMessage = "البريد الإلكتروني أو رقم الهاتف مطلوب")]
    public string EmailOrPhone { get; set; } = string.Empty;
    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    public string Password { get; set; } = string.Empty;
}