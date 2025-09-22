namespace Lista_Validação_de_dados_2.Persistence
{
    using System.Collections.Generic;
    using LojaApi.Models;
    public interface IProdutoRepository
    {
        IEnumerable<Produto> GetAll();
        Produto GetByCodigo(string codigo);
        void Add(Produto produto);
        bool Update(string codigo, Produto produto);
        bool Remove(string codigo);
    }
}
