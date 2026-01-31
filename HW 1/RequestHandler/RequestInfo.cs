namespace HW_1.RequestHandler
{
    public class RequestInfo
    {
        public string RequestPath { get; set; } = "";
        public string[] Parameters { get; set; } = [];
        public string[] Headers { get; set; } = [];

        public RequestInfo(string requestPath, string[] parameters, string[] headers)
        {
            RequestPath = requestPath;
            Parameters = parameters;
            Headers = headers;
        }
    }
}
