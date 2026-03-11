using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBSManagement.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        // Add parameterless constructor
        public ApiResponse() { }

        // Keep existing constructor
        public ApiResponse(bool success, string message, T data = default)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static ApiResponse<T> SuccessResult(T data, string message = "Success")
        {
            return new ApiResponse<T>(true, message, data);
        }

        public static ApiResponse<T> ErrorResult(string message, List<string> errors = null)
        {
            return new ApiResponse<T>(false, message)
            {
                Errors = errors ?? new List<string>()
            };
        }
    }

    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        // Add parameterless constructor
        public ApiResponse() { }

        // Keep existing constructor
        public ApiResponse(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public static ApiResponse SuccessResult(string message = "Success")
        {
            return new ApiResponse(true, message);
        }

        public static ApiResponse ErrorResult(string message, List<string> errors = null)
        {
            return new ApiResponse(false, message)
            {
                Errors = errors ?? new List<string>()
            };
        }
    }
}
