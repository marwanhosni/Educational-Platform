using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Common;
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public static ApiResponse<T> SuccessResult(T data, string message = "تمت العملية بنجاح")
        => new() { Success = true, Data = data, Message = message };
    public static ApiResponse<T> Failure(string code, string message)
        => new() { Success = false, Code = code, Message = message };
}