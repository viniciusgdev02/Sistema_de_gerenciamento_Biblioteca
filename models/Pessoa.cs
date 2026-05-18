namespace SistemaGerenciamento.Models;


/// Classe base abstrata que representa uma Pessoa no sistema.
/// Aplica encapsulamento com propriedades privadas e valida os dados no set.

public abstract class Pessoa
{
    private string _nome;
    private string _cpf;
    private string _email;

    protected Pessoa(string nome, string cpf, string email)
    {
        _nome  = nome;
        _cpf   = cpf;
        _email = email;
    }

    public int Id { get; set; }

    public string Nome
    {
        get => _nome;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nome não pode ser vazio.");
            _nome = value;
        }
    }

    public string Cpf
    {
        get => _cpf;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("CPF não pode ser vazio.");
            _cpf = value;
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("E-mail não pode ser vazio.");
            _email = value;
        }
    }


    /// Método polimórfico: cada subclasse exibe suas informações de forma distinta.
  
    public abstract string ExibirInformacoes();

    public override string ToString() => ExibirInformacoes();
}
