using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.EnumGrade;

public enum Grade
{
    Prep1 = 1,       // الأول الإعدادي
    Prep2 = 2,       // الثاني الإعدادي
    Prep3 = 3,       // الثالث الإعدادي
    Secondary1 = 4,  // الأول الثانوي
    Secondary2 = 5,  // الثاني الثانوي
    Secondary3 = 6   // الثالث الثانوي
}

public enum StudentStatus
{
    Pending = 0,   
    Approved = 1,
    Rejected = 2,
    Suspended = 3
}

public enum StudentType
{
    Center = 1,
    Online = 2,
    Hybrid = 3 
}

public enum PaymentItemType
{
    Course = 1,        
    Lesson = 2,        
    CenterMonthly = 3  
}

public enum GroupType
{
    Center = 1,
    Online = 2
}
public enum PaymentMethod
{
    Cash = 1,             
    VodafoneCash = 2,     
    InstaPay = 3,         
    ElectronicGateway = 4 
}
public enum PaymentStatus
{
    Pending = 1,   
    Approved = 2, 
    Rejected = 3,
}
public enum VideoProvider
{
    YouTubeUnlisted = 1, 
    BunnyStream = 2,     
    CustomEmbed = 3     
}
public enum QuestionOption
{
    A = 1,
    B = 2,
    C = 3,
    D = 4
}
public enum AttendanceStatus
{
    Present = 1,   
    Absent = 2,    
    Late = 3,      
    Excused = 4    
}