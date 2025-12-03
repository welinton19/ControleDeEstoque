namespace ControleDeEstoque.Models;

public class ControleEstoque
{


    private Produtos _produto;

    public ControleEstoque(Produtos produto)
    {
        _produto = produto;
    }

    public ControleEstoque()
    {
        _produto = new Produtos("", 0, "", "", 0);
    }

    public void AdicionarEstoque(int quantidade)
    {
        _produto.QuantidadeEstoque += quantidade;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Estoque atualizado! Novo total: {_produto.QuantidadeEstoque}");
        Console.ResetColor();
    }

    public void RemoverEstoque(int quantidade)
    {
        if (_produto.QuantidadeEstoque == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Produto sem estoque!");
            Console.ResetColor();
            return;
        }

        if (quantidade > _produto.QuantidadeEstoque)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Quantidade informada maior que o estoque disponível!");
            Console.ResetColor();
            return;
        }

        _produto.QuantidadeEstoque -= quantidade;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Estoque removido! Total atual: {_produto.QuantidadeEstoque}");
        Console.ResetColor();
    }

    public void MostrarStatusEstoque()
    {
        if (_produto.QuantidadeEstoque == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Estoque zerado!");
        }
        else if (_produto.QuantidadeEstoque < 5)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Estoque baixo!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Estoque suficiente.");
        }

        Console.ResetColor();
    }




}
