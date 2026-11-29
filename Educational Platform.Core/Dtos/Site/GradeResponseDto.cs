using Educational_Platform.Core.EnumGrade;

namespace Educational_Platform.Core.Dtos.Site;

public class GradeResponseDto
{
    public int Value { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ArabicName { get; set; } = string.Empty;
}