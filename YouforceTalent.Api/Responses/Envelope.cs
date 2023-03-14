using System.Text.Json.Serialization;

namespace YouforceTalent.API.Responses
{
    public class Envelope<T>
    {
        public T Date { get; set; }
        public List<string> Error { get; set; }
        [JsonIgnore]
        public int StatusCode { get; set; }

        public static Envelope<T> Success(int statusCode, T data)
        {
            return new Envelope<T>
            {
                StatusCode = statusCode,
                Date = data
            };
        }

        public static Envelope<T> Success(int statusCode)
        {
            return new Envelope<T>
            {
                StatusCode = statusCode
            };
        }

        public static Envelope<T> Fail(int statusCode, List<string> errors)
        {
            return new Envelope<T>
            {
                StatusCode = statusCode,
                Error = errors
            };
        }

        public static Envelope<T> Fail(int statusCode, string error)
        {
            return new Envelope<T>
            {
                StatusCode = statusCode,
                Error = new List<string>
                {
                    error
                }
            };
        }
    }
}
}
