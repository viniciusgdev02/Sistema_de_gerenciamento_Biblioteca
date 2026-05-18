namespace SistemaGerenciamento.Models;


/// Representa um Livro no acervo da biblioteca.
/// Encapsula todos os atributos com propriedades validadas.

public class Livro
{
    private string _titulo;
    private string _autor;
    private string _isbn;

    public Livro(string titulo, string autor, string isbn, bool disponivel = true)
    {
        _titulo    = titulo;
        _autor     = autor;
        _isbn      = isbn;
        Disponivel = disponivel;
    }

    public int Id { get; set; }

    public string Titulo
    {
        get => _titulo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Título não pode ser vazio.");
            _titulo = value;
        }
    }

    public string Autor
    {
        get => _autor;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Autor não pode ser vazio.");
            _autor = value;
        }
    }

    public string Isbn
    {
        get => _isbn;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("ISBN não pode ser vazio.");
            _isbn = value;
        }
    }

    public bool Disponivel { get; set; }

    public override string ToString()
    {
        string status = Disponivel ? "✔ Disponível" : "✘ Emprestado";
        return $"[LIVRO] ID: {Id} | Título: {Titulo} | Autor: {Autor} | ISBN: {Isbn} | {status}";
    }
}
