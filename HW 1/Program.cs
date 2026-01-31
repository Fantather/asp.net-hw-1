using HW_1;
using HW_1.GreetingHandler;
using HW_1.InvitationHandler;
using HW_1.RequestHandler;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


// Task 1
// Передавал заголовки через Postman
//app.MapGet("/guess", GuessHandler.GetGuess);
//app.MapFallback(GuessHandler.FallbackHandler);


// Task 2
//app.MapFallback(RequestHandler.HandleRequest);


// Task 3
//app.UseStaticFiles();

//app.MapGet("/", async (context) =>
//{
//    context.Response.ContentType = "text/html; charset=utf-8";
//    await context.Response.SendFileAsync("wwwroot/index.html");
//});

//app.MapPost("/", InvitationHandler.HandleInvitation);


// Task 4
app.MapGet("/", async (HttpContext context) =>
{
    context.Response.ContentType = "text/html; charset=utf8";
    await context.Response.WriteAsync("""Отправьте JSON {"name":"neo"} на /api/greeting через Postman""");
});
app.MapPost("/api/greeting", GreetingHandler.HandleGreeting);


app.Run();
