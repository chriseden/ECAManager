using System.Text.Json.Serialization;

namespace ECAManager.Global
{
    public class Result<T>
    {
        public Result(string message)
        {
            IsValid = false;
            Value = default!;
            Message = message;
            Exception = null!;
        }
        public Result()
        {
            IsValid = false;
            Value = default!;
            Message = null;
            Exception = null!;
        }
        public Result(T? value)
        {
            IsValid = true;
            Value = value;
            Message = null;
            Exception = null!;
        }
        public Result(T? value, string message)
        {
            IsValid = true;
            Value = value;
            Message = message;
            Exception = null!;
        }
        public Result(T? value, string message, bool isValid)
        {
            IsValid = isValid;
            Value = value;
            Message = message;
            Exception = null!;
        }
        public Result(Exception exception)
        {
            IsValid = false;
            Value = default!;
            Message = null;
            Exception = exception;
        }
        [JsonPropertyName("isValid")]
        public bool IsValid { get; set; } = false;
        [JsonPropertyName("value")]
        public T? Value { get; set; }
        [JsonPropertyName("message")]
        public string? Message { get; set; }
        [JsonPropertyName("exception")]
        public Exception Exception { get; set; }
    }
}
