using MySql.Data.MySqlClient;
using SistemaGerenciamento.Config;
using SistemaGerenciamento.Models;

namespace SistemaGerenciamento.Repositories;


/// Repositório responsável por todas as operações de banco de dados
/// relacionadas à entidade Aluno. Usa prepared statements em toda query
/// para prevenir SQL Injection.

public class AlunoRepository : IRepository<Aluno>
{
    public void Inserir(Aluno aluno)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = @"
            INSERT INTO alunos (nome, cpf, email, matricula, curso)
            VALUES (@nome, @cpf, @email, @matricula, @curso)";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@nome",       aluno.Nome);
        cmd.Parameters.AddWithValue("@cpf",        aluno.Cpf);
        cmd.Parameters.AddWithValue("@email",      aluno.Email);
        cmd.Parameters.AddWithValue("@matricula",  aluno.Matricula);
        cmd.Parameters.AddWithValue("@curso",      aluno.Curso);

        cmd.ExecuteNonQuery();
        aluno.Id = (int)cmd.LastInsertedId;
    }

    public Aluno? BuscarPorId(int id)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "SELECT * FROM alunos WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearAluno(reader) : null;
    }

    public List<Aluno> BuscarTodos()
    {
        var lista = new List<Aluno>();

        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "SELECT * FROM alunos ORDER BY nome";

        using var cmd    = new MySqlCommand(query, conexao);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
            lista.Add(MapearAluno(reader));

        return lista;
    }

    public void Atualizar(Aluno aluno)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = @"
            UPDATE alunos
            SET nome      = @nome,
                cpf       = @cpf,
                email     = @email,
                matricula = @matricula,
                curso     = @curso
            WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@nome",       aluno.Nome);
        cmd.Parameters.AddWithValue("@cpf",        aluno.Cpf);
        cmd.Parameters.AddWithValue("@email",      aluno.Email);
        cmd.Parameters.AddWithValue("@matricula",  aluno.Matricula);
        cmd.Parameters.AddWithValue("@curso",      aluno.Curso);
        cmd.Parameters.AddWithValue("@id",         aluno.Id);

        cmd.ExecuteNonQuery();
    }

    public void Deletar(int id)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "DELETE FROM alunos WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();
    }

    // ── Métodos privados de mapeamento

    private static Aluno MapearAluno(MySqlDataReader reader)
    {
        var aluno = new Aluno(
            reader.GetString("nome"),
            reader.GetString("cpf"),
            reader.GetString("email"),
            reader.GetString("matricula"),
            reader.GetString("curso")
        );
        aluno.Id = reader.GetInt32("id");
        return aluno;
    }
}
