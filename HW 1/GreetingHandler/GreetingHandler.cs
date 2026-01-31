namespace HW_1.GreetingHandler
{
    public class GreetingHandler
    {
        async public static Task HandleGreeting(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            var data = await context.Request.ReadFromJsonAsync<GreetingData>();

            string name = data.Name;
            await context.Response.WriteAsync($"Hello, {name}!");
        }
    }
}
