namespace HW_1.RequestHandler
{
    public class RequestHandler
    {
        static async public Task HandleRequest(HttpContext context)
        {
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.StatusCode = 200;

            PathString requestPath = context.Request.Path.Value;
            string[] parameters = context.Request.Query
                .Select(q => $"{q.Key}={q.Value}")
                .ToArray();
            string[] headers = context.Request.Headers
                .Select(h => $"{h.Key}: {h.Value}")
                .ToArray();

            RequestInfo requestInfo = new RequestInfo(requestPath, parameters, headers);

            if (Convert.ToString(context.Request.Path).Contains("/error"))
            {
                context.Response.StatusCode = 500;
            }
            
            await context.Response.WriteAsJsonAsync(requestInfo);
        }
    }
}
