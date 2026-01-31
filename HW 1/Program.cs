using HW_1;
using HW_1.InvitationHandler;
using HW_1.RequestHandler;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


// Task 1
//app.MapGet("/guess", GuessHandler.GetGuess);
//app.MapFallback(GuessHandler.FallbackHandler);

// Task 2
//app.MapFallback(RequestHandler.HandleRequest);

// Task 3
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/", InvitationHandler.HandleInvitation);

app.Run();


app.Run();
