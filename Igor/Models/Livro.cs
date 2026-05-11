using System;

namespace Rafael.Models;

public class Livro
{
    public Livro()
    {
        CriadoEm = DateTime.Now;
    }

    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }

}
