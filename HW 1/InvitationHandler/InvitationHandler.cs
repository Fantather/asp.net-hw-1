namespace HW_1.InvitationHandler
{
    public class InvitationHandler
    {
        static List<Guest> guests = new List<Guest>();
        static async public Task HandleInvitation(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            IFormCollection form = await context.Request.ReadFormAsync();
            Guest guest = new Guest(form["name"], form["email"], form["phoneNumber"]);
            guests.Add(guest);
            Console.WriteLine($"New guest added: {guest.Name}, {guest.Email}, {guest.PhoneNumber}");

            context.Response.Redirect("/congratulations.html");
        }
    }
}
