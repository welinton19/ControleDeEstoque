namespace ControleDeEstoque.Models;

public class Produtos
{


    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int QuantidadeEstoque { get; set; }

    public Produtos(string nome, decimal preco, string descricao, string categoria, int quantidadeEstoque)
    {
        Nome = nome;
        Preco = preco;
        Descricao = descricao;
        Categoria = categoria;
        QuantidadeEstoque = quantidadeEstoque;
    }




}
