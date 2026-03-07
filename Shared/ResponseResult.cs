using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ResponseResult<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public List<string> Errors { get; set; } = new();
        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public static ResponseResult<T> Response(bool success)
        {
            return new ResponseResult<T> { Success = success };
        }
        public static ResponseResult<T> SuccessResponse(T data, string? message = null, int statusCode = 200)
        {
            return new ResponseResult<T>
            {
                Success = true,
                Data = data,
                Message = message,
                StatusCode = statusCode
            };
        }
        public static ResponseResult<T> FailResponse(string message, List<string>? errors = null, int statusCode = 400)
        {
            return new ResponseResult<T>
            {
                Success = false,
                Message = message,
                Errors = errors ?? new List<string>(),
                StatusCode = statusCode
            };
        }
    }
}
