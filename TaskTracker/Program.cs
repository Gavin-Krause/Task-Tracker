using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDb>(options =>
    options.UseSqlite("Data Source=app.db"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var tasks = new List<TaskItem>
{
    new TaskItem { Id = 1, Title = "Set up GitHub repo", IsDone = true },
    new TaskItem { Id = 2, Title = "Build the tasks API", IsDone = false }
};

app.MapGet("/tasks", async (AppDb db) => await db.Tasks.ToListAsync());

app.MapGet("/tasks/done", () =>
{
    return tasks.Where(t => t.IsDone);
});
app.MapGet("/tasks/active", () =>
{
    return tasks.Where(t => !t.IsDone);
});
app.MapGet("/tasks/{id}", (int id) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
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

app.MapPut("/tasks/{id}", (int id, TaskItem updated) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task is null) return Results.NotFound();

    task.Title = updated.Title;
    task.IsDone = updated.IsDone;
    return Results.Ok(task);
});

app.MapDelete("/tasks/{id}", (int id) =>
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task is null) return Results.NotFound();

    tasks.Remove(task);
    return Results.NoContent();
});

app.Run();

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}