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

app.MapGet("/tasks", async (AppDb db) => await db.Tasks.ToListAsync())
    .RequireAuthorization();

app.MapGet("/tasks/done", async (AppDb db) =>
{
    return await db.Tasks.Where(t => t.IsDone).ToListAsync();
});
app.MapGet("/tasks/active", async (AppDb db) =>
{
    return await db.Tasks.Where(t => !t.IsDone).ToListAsync();
});
app.MapGet("/tasks/{id}", async (int id, AppDb db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(task);
});

app.MapPost("/tasks", async (TaskItem newTask, AppDb db) =>
{
    db.Tasks.Add(newTask);
    await db.SaveChangesAsync();
    return Results.Created($"/tasks/{newTask.Id}", newTask);
});

app.MapPut("/tasks/{id}", async (int id, TaskItem updated, AppDb db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null) return Results.NotFound();

    task.Title = updated.Title;
    task.IsDone = updated.IsDone;
    await db.SaveChangesAsync();
    return Results.Ok(task);
});

app.MapDelete("/tasks/{id}", async (int id, AppDb db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null) return Results.NotFound();

    db.Tasks.Remove(task);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
    public string UserId { get; set; } = "";
}