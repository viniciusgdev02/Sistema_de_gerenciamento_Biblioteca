namespace SistemaGerenciamento.Models;


/// Subclasse de Pessoa que representa um Aluno da biblioteca.
/// Demonstra herança e polimorfismo ao sobrescrever ExibirInformacoes().

public class Aluno : Pessoa
{
    private string _matricula;
    private string _curso;

    public Aluno(string nome, string cpf, string email, string matricula, string curso)
        : base(nome, cpf, email)
    {
        _matricula = matricula;
        _curso     = curso;
    }

    public string Matricula
    {
        get => _matricula;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Matrícula não pode ser vazia.");
            _matricula = value;
        }
    }

    public string Curso
    {
        get => _curso;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Curso não pode ser vazio.");
            _curso = value;
        }
    }

    
    /// Polimorfismo: exibe dados específicos de Aluno.

    public override string ExibirInformacoes() =>
        $"[ALUNO] ID: {Id} | Nome: {Nome} | CPF: {Cpf} | " +
        $"E-mail: {Email} | Matrícula: {Matricula} | Curso: {Curso}";
}
