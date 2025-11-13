namespace BlazorBaseApp.Services.Http
{
    public class HttpResponseWrapper<T>
    {
        public bool Error { get; set; }
        public T? Response { get; set; }
        public string? ErrorMessage { get; set; }

        public HttpResponseWrapper(T? response, bool error, string? errorMessage = null)
        {
            Response = response;
            Error = error;
            ErrorMessage = errorMessage;
        }
    }
}
