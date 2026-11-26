using SQLite;
using Biblioteca.Models;

namespace Biblioteca.Data;

// DAO genérico: o mesmo código serve para Autor, Livro e Emprestimo.
// Ex.: new Dao<Autor>().Listar()
public class Dao<T> where T : IEntidade, new()
{
    readonly SQLiteConnection _db = Banco.Conexao;

    // READ
    public List<T> Listar() => _db.Table<T>().ToList();

    // CREATE (Id 0 = registro novo) ou UPDATE (Id já existe)
    public void Salvar(T objeto)
    {
        if (objeto.Id == 0) _db.Insert(objeto);
        else _db.Update(objeto);
    }

    // DELETE
    public void Excluir(T objeto) => _db.Delete(objeto);
}