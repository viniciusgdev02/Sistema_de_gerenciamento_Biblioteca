using MySql.Data.MySqlClient;
using SistemaGerenciamento.Config;
using SistemaGerenciamento.Models;

namespace SistemaGerenciamento.Repositories;


/// Repositório responsável por todas as operações de banco de dados
/// relacionadas à entidade Funcionario.

public class FuncionarioRepository : IRepository<Funcionario>
{
    public void Inserir(Funcionario funcionario)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = @"
            INSERT INTO funcionarios (nome, cpf, email, cargo, salario)
            VALUES (@nome, @cpf, @email, @cargo, @salario)";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@nome",    funcionario.Nome);
        cmd.Parameters.AddWithValue("@cpf",     funcionario.Cpf);
        cmd.Parameters.AddWithValue("@email",   funcionario.Email);
        cmd.Parameters.AddWithValue("@cargo",   funcionario.Cargo);
        cmd.Parameters.AddWithValue("@salario", funcionario.Salario);

        cmd.ExecuteNonQuery();
        funcionario.Id = (int)cmd.LastInsertedId;
    }

    public Funcionario? BuscarPorId(int id)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "SELECT * FROM funcionarios WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearFuncionario(reader) : null;
    }

    public List<Funcionario> BuscarTodos()
    {
        var lista = new List<Funcionario>();

        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "SELECT * FROM funcionarios ORDER BY nome";

        using var cmd    = new MySqlCommand(query, conexao);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
            lista.Add(MapearFuncionario(reader));

        return lista;
    }

    public void Atualizar(Funcionario funcionario)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = @"
            UPDATE funcionarios
            SET nome    = @nome,
                cpf     = @cpf,
                email   = @email,
                cargo   = @cargo,
                salario = @salario
            WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@nome",    funcionario.Nome);
        cmd.Parameters.AddWithValue("@cpf",     funcionario.Cpf);
        cmd.Parameters.AddWithValue("@email",   funcionario.Email);
        cmd.Parameters.AddWithValue("@cargo",   funcionario.Cargo);
        cmd.Parameters.AddWithValue("@salario", funcionario.Salario);
        cmd.Parameters.AddWithValue("@id",      funcionario.Id);

        cmd.ExecuteNonQuery();
    }

    public void Deletar(int id)
    {
        using var conexao = DatabaseConfig.ObterConexao();
        conexao.Open();

        const string query = "DELETE FROM funcionarios WHERE id = @id";

        using var cmd = new MySqlCommand(query, conexao);
        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();
    }

    // ── Métodos privados de mapeamento 

    private static Funcionario MapearFuncionario(MySqlDataReader reader)
    {
        var func = new Funcionario(
            reader.GetString("nome"),
            reader.GetString("cpf"),
            reader.GetString("email"),
            reader.GetString("cargo"),
            reader.GetDecimal("salario")
        );
        func.Id = reader.GetInt32("id");
        return func;
    }
}
