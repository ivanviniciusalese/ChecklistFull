using ChecklistFull.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servir o build do React em produção
builder.Services.AddSpaStaticFiles(cfg => cfg.RootPath = "ClientApp/dist");

var app = builder.Build();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// ===== API =====
app.MapGet("/api/items", async (AppDbContext db, CancellationToken ct) =>
    await db.Items
        .OrderBy(i => i.Status)
        .ThenByDescending(i => i.CreatedAtUtc)
        .ToListAsync(ct));

app.MapPost("/api/items", async (AppDbContext db, CreateItem req, CancellationToken ct) =>
{
    var title = (req.Title ?? "").Trim();
    if (title.Length < 2) return Results.BadRequest("Title must have at least 2 characters.");
    if (title.Length > 140) return Results.BadRequest("Title max length is 140.");

    var item = new ChecklistItem { Title = title };
    db.Items.Add(item);
    await db.SaveChangesAsync(ct);
    return Results.Created($"/api/items/{item.Id}", item);
});

app.MapPatch("/api/items/{id:guid}/status", async (AppDbContext db, Guid id, UpdateStatus req, CancellationToken ct) =>
{
    var item = await db.Items.FirstOrDefaultAsync(x => x.Id == id, ct);
    if (item is null) return Results.NotFound();

    if (!Enum.TryParse<ChecklistStatus>(req.Status, true, out var status))
        return Results.BadRequest("Invalid status. Use Pending or Done.");

    item.Status = status;
    item.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);
    return Results.NoContent();
});

app.MapDelete("/api/items/{id:guid}", async (AppDbContext db, Guid id, CancellationToken ct) =>
{
    var item = await db.Items.FirstOrDefaultAsync(x => x.Id == id, ct);
    if (item is null) return Results.NotFound();

    db.Items.Remove(item);
    await db.SaveChangesAsync(ct);
    return Results.NoContent();
});

// ===== FRONTEND (produção) =====
if (!app.Environment.IsDevelopment())
{
    app.UseSpaStaticFiles();
}

app.UseDefaultFiles();
app.UseStaticFiles();

// SPA fallback (não atrapalha /api/*)
app.MapFallbackToFile("index.html");

app.Run();

record CreateItem(string Title);
record UpdateStatus(string Status);