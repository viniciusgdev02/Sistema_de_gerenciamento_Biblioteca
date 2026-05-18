using MySql.Data.MySqlClient;

namespace SistemaGerenciamento.Config;


/// Centraliza a criação de conexões com o banco de dados MySQL.
/// Lê as credenciais de variáveis de ambiente (carregadas do arquivo .env),
/// nunca expondo dados sensíveis no código-fonte.

public static class DatabaseConfig
{
    private static readonly string ConnectionString;

    static DatabaseConfig()
    {
        // Carrega variáveis do arquivo .env (se existir)
        if (File.Exists(".env"))
            DotNetEnv.Env.Load();

        string host     = Environment.GetEnvironmentVariable("DB_HOST")     ?? "localhost";
        string port     = Environment.GetEnvironmentVariable("DB_PORT")     ?? "3306";
        string database = Environment.GetEnvironmentVariable("DB_NAME")     ?? "biblioteca";
        string user     = Environment.GetEnvironmentVariable("DB_USER")     ?? "root";
        string password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "";

        ConnectionString =
            $"Server={host};Port={port};Database={database};" +
            $"User Id={user};Password={password};CharSet=utf8mb4;";
    }

    
    /// Retorna uma nova conexão MySQL. O chamador é responsável por fechá-la
    /// (preferencialmente com using).
    
    public static MySqlConnection ObterConexao() => new(ConnectionString);
}
