using Microsoft.EntityFrameworkCore;
using Rafael.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Igor_Rafael>(options =>
    options.UseSqlite("Data Source=igor_rafael.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Igor_Rafael>();
    db.Database.EnsureCreated();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Igor_Rafael>();
    db.Database.EnsureCreated();
}

app.MapPost("/api/livro/cadastrar", async (Livro livro, Igor_Rafael db) =>
{
    var existe = await db.Livros
        .AnyAsync(l => l.Nome.ToLower() == livro.Nome.ToLower());

    if (existe)
        return Results.BadRequest(new { mensagem = "Já existe um livro cadastrado com esse nome." });

    livro.Disponivel = true;
    db.Livros.Add(livro);
    await db.SaveChangesAsync();

    return Results.Created($"/api/livro/buscar/{livro.Nome}", livro);
});

app.MapGet("/api/livro/listar", async (Igor_Rafael db) =>
{
    var livros = await db.Livros.ToListAsync();

    if (!livros.Any())
        return Results.NotFound(new { mensagem = "Nenhum livro cadastrado." });

    return Results.Ok(livros);
});

app.MapGet("/api/livro/buscar/{nome}", async (string nome, Igor_Rafael db) =>
{
    var livro = await db.Livros
        .FirstOrDefaultAsync(l => l.Nome.ToLower() == nome.ToLower());

    if (livro is null)
        return Results.NotFound(new { mensagem = "Livro não encontrado." });

    return Results.Ok(livro);
});

app.MapPut("/api/livro/emprestar", async (EmprestimoDevolucaoRequest request, Igor_Rafael db) =>
{
    var livro = await db.Livros.FindAsync(request.LivroId);

    if (livro is null)
        return Results.NotFound(new { mensagem = "Livro não encontrado." });

    if (!livro.Disponivel)
        return Results.BadRequest(new { mensagem = "Livro indisponível para empréstimo." });

    livro.Disponivel = false;
    await db.SaveChangesAsync();

    return Results.Ok(new { mensagem = "Livro emprestado com sucesso." });
});

app.MapPut("/api/livro/devolver", async (EmprestimoDevolucaoRequest request, Igor_Rafael db) =>
{
    var livro = await db.Livros.FindAsync(request.LivroId);

    if (livro is null)
        return Results.NotFound(new { mensagem = "Livro não encontrado." });

    if (livro.Disponivel)
        return Results.BadRequest(new { mensagem = "Livro não está emprestado." });

    livro.Disponivel = true;
    await db.SaveChangesAsync();

    return Results.Ok(new { mensagem = "Livro devolvido com sucesso." });
});

app.MapGet("/api/livro/disponiveis", async (Igor_Rafael db) =>
{
    var livros = await db.Livros
        .Where(l => l.Disponivel)
        .ToListAsync();

    if (!livros.Any())
        return Results.NotFound(new { mensagem = "Nenhum livro disponível." });

    return Results.Ok(livros);
});

app.MapGet("/api/livro/emprestados", async (Igor_Rafael db) =>
{
    var livros = await db.Livros
        .Where(l => !l.Disponivel)
        .ToListAsync();

    if (!livros.Any())
        return Results.NotFound(new { mensagem = "Nenhum livro emprestado." });

    return Results.Ok(livros);
});

app.Run();

class Livro
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }
    public bool Disponivel { get; set; } = true;
}

record EmprestimoDevolucaoRequest(int LivroId);

class Igor_Rafael : DbContext
{
    public Igor_Rafael(DbContextOptions<Igor_Rafael> options) : base(options) { }
    public DbSet<Livro> Livros { get; set; }
}