namespace SistemaGerenciamento.Models;


/// Subclasse de Pessoa que representa um Funcionário da biblioteca.
/// Demonstra herança e polimorfismo ao sobrescrever ExibirInformacoes().

public class Funcionario : Pessoa
{
    private string  _cargo;
    private decimal _salario;

    public Funcionario(string nome, string cpf, string email, string cargo, decimal salario)
        : base(nome, cpf, email)
    {
        _cargo   = cargo;
        Salario  = salario; // usa o setter para validar
    }

    public string Cargo
    {
        get => _cargo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Cargo não pode ser vazio.");
            _cargo = value;
        }
    }

    public decimal Salario
    {
        get => _salario;
        set
        {
            if (value < 0)
                throw new ArgumentException("Salário não pode ser negativo.");
            _salario = value;
        }
    }


    /// Polimorfismo: exibe dados específicos de Funcionario, incluindo salário formatado.
    
    public override string ExibirInformacoes() =>
        $"[FUNCIONÁRIO] ID: {Id} | Nome: {Nome} | CPF: {Cpf} | " +
        $"E-mail: {Email} | Cargo: {Cargo} | Salário: R$ {Salario:F2}";
}
