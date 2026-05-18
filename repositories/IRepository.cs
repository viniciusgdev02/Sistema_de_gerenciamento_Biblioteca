namespace SistemaGerenciamento.Repositories;


/// Interface genérica que define o contrato CRUD para todos os repositórios.
/// Garante separação de responsabilidades: a lógica de acesso ao banco
/// fica isolada das classes de domínio.

public interface IRepository<T>
{
    void    Inserir(T entidade);
    T?      BuscarPorId(int id);
    List<T> BuscarTodos();
    void    Atualizar(T entidade);
    void    Deletar(int id);
}
