using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Entities;
public static class Roles
{
    public const string Admin = "Admin";
    public const string Secretary = "Secretary";
    public const string Student = "Student";

    public static readonly string[] All = { Admin, Secretary, Student };
}