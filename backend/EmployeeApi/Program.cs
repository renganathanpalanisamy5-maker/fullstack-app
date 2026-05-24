using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(
        "server=mysql;port=3306;database=employee_db;user=root;password=root123"
    ));

var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

app.MapGet("/employees", async (AppDbContext db) =>
{
    return await db.Employees.ToListAsync();
});

app.MapPost("/employees", async (Employee emp, AppDbContext db) =>
{
    db.Employees.Add(emp);

    await db.SaveChangesAsync();

    return Results.Ok(await db.Employees.ToListAsync());
});

app.MapDelete("/employees/{id}", async (int id, AppDbContext db) =>
{
    var employee = await db.Employees.FindAsync(id);

    if (employee != null)
    {
        db.Employees.Remove(employee);

        await db.SaveChangesAsync();
    }

    return await db.Employees.ToListAsync();
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();
}

app.Run();
