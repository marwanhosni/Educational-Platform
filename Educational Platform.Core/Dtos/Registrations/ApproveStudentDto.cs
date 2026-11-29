using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Dtos.Registrations;
public class ApproveStudentDto
{
    [Required(ErrorMessage = "يجب اختيار مجموعة لتسكين الطالب بها")]
    public int GroupId { get; set; }
}