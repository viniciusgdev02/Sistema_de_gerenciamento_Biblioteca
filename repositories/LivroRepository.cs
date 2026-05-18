using MySql.Data.MySqlClient;
using SistemaGerenciamento.Config;
using SistemaGerenciamento.Models;

namespace SistemaGerenciamento.Repositories;


/// Repositório responsável por todas as operações de banco de dados
/// relacionadas à entidade Livro.
public class LivroRepository : IRepository<Livro>
{
    public void Inserir(Livro livro)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = @"
            INSERT INTO livros (titulo, autor, isbn, disponivel)
            VALUES (@titulo, @autor, @isbn, @disponivel)";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@titulo",     livro.Titulo);
        cmd.Parameters.AddWithValue("@autor",      livro.Autor);
        cmd.Parameters.AddWithValue("@isbn",       livro.Isbn);
        cmd.Parameters.AddWithValue("@disponivel", livro.Disponivel);

        cmd.ExecuteNonQuery();
        livro.Id = (int)cmd.LastInsertedId;
    }

    public Livro? BuscarPorId(int id)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "SELECT * FROM livros WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearLivro(reader) : null;
    }

    public List<Livro> BuscarTodos()
    {
        var lista = new List<Livro>();

        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "SELECT * FROM livros ORDER BY titulo";

        using var cmd    = new MySqlCommand(query, conexao);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
            lista.Add(MapearLivro(reader));

        return lista;
    }

    public void Atualizar(Livro livro)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = @"
            UPDATE livros
            SET titulo     = @titulo,
                autor      = @autor,
                isbn       = @isbn,
                disponivel = @disponivel
            WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@titulo",     livro.Titulo);
        cmd.Parameters.AddWithValue("@autor",      livro.Autor);
        cmd.Parameters.AddWithValue("@isbn",       livro.Isbn);
        cmd.Parameters.AddWithValue("@disponivel", livro.Disponivel);
        cmd.Parameters.AddWithValue("@id",         livro.Id);

        cmd.ExecuteNonQuery();
    }

    public void Deletar(int id)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "DELETE FROM livros WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();
    }

   
    /// Altera o status de disponibilidade de um livro (emprestar/devolver).
    
    public void AlterarDisponibilidade(int id, bool disponivel)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "UPDATE livros SET disponivel = @disponivel WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@disponivel", disponivel);
        cmd.Parameters.AddWithValue("@id",         id);

        cmd.ExecuteNonQuery();
    }

    // ── Métodos privados de mapeamento 

    private static Livro MapearLivro(MySqlDataReader reader)
    {
        var livro = new Livro(
            reader.GetString("titulo"),
            reader.GetString("autor"),
            reader.GetString("isbn"),
            reader.GetBoolean("disponivel")
        );
        livro.Id = reader.GetInt32("id");
        return livro;
    }
}
