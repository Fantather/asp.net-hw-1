namespace HW_1
{
    public class GuessHandler
    {
        static async public Task GetGuess(HttpContext context)
        {
            string? guessParam = context.Request.Query["guess"];
            string? secretKey = context.Request.Headers["X-Secret-Key"];
            context.Response.ContentType = "text/html; charset=utf-8";

            if (secretKey != "letmein")
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Не хватает прав доступа");
                return;
            }

            if (!int.TryParse(guessParam, out int userNumber) || userNumber != 7)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Число не угадано");
                return;
            }

            await context.Response.WriteAsync("Вы угадали число !!!");
        }

        static async public Task FallbackHandler(HttpContext context)
        {
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.StatusCode = 404;
            await context.Response.WriteAsync("Этой страницы не существует, перейдите в /guess");
        }
    }
}
