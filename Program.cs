using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Use(async (context, next) =>
{
    try { await next.Invoke(); }
    catch (System.Exception)
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(new { error = "Internal server error." });
    }
});

app.Use(async (context, next) =>
{
    if (!context.Request.Headers.ContainsKey("Authorization"))
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsJsonAsync(new { error = "Unauthorized access. Token missing." });
        return;
    }
    await next.Invoke();
});

app.Use(async (context, next) =>
{
    System.Console.WriteLine($"[Request] {context.Request.Method} {context.Request.Path}");
    await next.Invoke();
    System.Console.WriteLine($"[Response] Status Code: {context.Response.StatusCode}");
});



List<User> users = new List<User>();

app.MapGet("/users", () => users);

app.MapPost("/users", (User user) =>
{
    if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
    {
        return Results.BadRequest(new { error = "Invalid data: Name and Email are required." });
    }

    user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
    users.Add(user);
    return Results.Created($"/users/{user.Id}", user);
});

// PUpdating an existing usere
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null) return Results.NotFound(new { error = "User not found." });

    if (string.IsNullOrWhiteSpace(updatedUser.Name) || string.IsNullOrWhiteSpace(updatedUser.Email))
    {
        return Results.BadRequest(new { error = "Invalid data: Name and Email are required." });
    }

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;
    return Results.Ok(user);
});

// Dekete: Remove a user
app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user == null) return Results.NotFound(new { error = "User not found." });

    users.Remove(user);
    return Results.Ok(new { message = "User deleted successfully." });
});

app.Run();

// User Model
class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}