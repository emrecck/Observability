using System.Text.Json.Serialization;

namespace Observability.Shared.DTOs
{
    public class ResponseDto<T>
    {
        public T? Data { get; set; }

        [JsonIgnore]
        public int StatusCode { get; set; }

        public List<string>? Errors { get; set; }

        public static ResponseDto<T> Success(T data)
        {
            return new ResponseDto<T> { StatusCode = 200, Data = data };
        }

        public static ResponseDto<T> Success()
        {
            return new ResponseDto<T> { StatusCode = 200 };
        }

        public static ResponseDto<T> Fail(string errors)
        {
            return new ResponseDto<T> { StatusCode = 500, Errors = [errors] };
        }

        public static ResponseDto<T> Fail(List<string> errors)
        {
            return new ResponseDto<T> { StatusCode = 500, Errors = errors };
        }

        public static ResponseDto<T> Fail(int statusCode, List<string> errors)
        {
            return new ResponseDto<T> { StatusCode = statusCode, Errors = errors };
        }

        public static ResponseDto<T> Fail(int statusCode, string error)
        {
            return new ResponseDto<T> { StatusCode = statusCode, Errors = new List<string> { error } };
        }
    }
}
