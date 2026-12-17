using System.Net;

namespace DigitalWalletSystem.WebAPI.Responses.Api
{
    public class SuccessWithData<T> : IApiResponseWithData<T>
    {
        public bool Success { get; init; } = true;
        public int StatusCode { get; init; }
        public T Data { get; init; }

        public SuccessWithData(T? data, HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            Data = data;
            StatusCode = (int)statusCode;
        }
    }

}
