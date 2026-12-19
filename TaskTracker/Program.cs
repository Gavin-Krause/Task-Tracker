using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDb>(options =>
    options.UseSqlite("Data Source=app.db"));
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<AppDb>();

var app = builder.Build();
app.MapIdentityApi<IdentityUser>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/tasks", async (AppDb db, ClaimsPrincipal user) =>
{
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    return await db.Tasks.Where(t => t.UserId == userId).ToListAsync();
}).RequireAuthorization();

app.MapGet("/tasks/done", async (AppDb db, ClaimsPrincipal user) =>
{
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    return await db.Tasks.Where(t => t.UserId == userId && t.IsDone).ToListAsync();
}).RequireAuthorization();

app.MapGet("/tasks/active", async (AppDb db, ClaimsPrincipal user) =>
{
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    return await db.Tasks.Where(t => t.UserId == userId && !t.IsDone).ToListAsync();
}).RequireAuthorization();

app.MapGet("/tasks/{id}", async (int id, AppDb db, ClaimsPrincipal user) =>
{
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    if (task is null) return Results.NotFound();
    return Results.Ok(task);
}).RequireAuthorization();

app.MapPost("/tasks", async (TaskItem newTask, AppDb db, ClaimsPrincipal user) =>
{
    newTask.UserId = user.FindFirstValue(ClaimTypes.NameIdentifier)!;
    db.Tasks.Add(newTask);
    await db.SaveChangesAsync();
    return Results.Created($"/tasks/{newTask.Id}", newTask);
}).RequireAuthorization();

app.MapPut("/tasks/{id}", async (int id, TaskItem updated, AppDb db, ClaimsPrincipal user) =>
{
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    if (task is null) return Results.NotFound();

    task.Title = updated.Title;
    task.IsDone = updated.IsDone;
    await db.SaveChangesAsync();
    return Results.Ok(task);
}).RequireAuthorization();

app.MapDelete("/tasks/{id}", async (int id, AppDb db, ClaimsPrincipal user) =>
{
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
    var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    if (task is null) return Results.NotFound();

    db.Tasks.Remove(task);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).RequireAuthorization();

app.Run();

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
    public string UserId { get; set; } = "";
}