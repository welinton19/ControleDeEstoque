
using ControleDeEstoque.Models;



internal class Program
{
    private static List<Produtos> produtos = new();
    private static void Main(string[] args)
    {
        int op;

        do
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nSistema de Controle de Estoque");
            Console.WriteLine("-----------------------------------------------");
            Console.ResetColor();

            Console.WriteLine("1 - Cadastrar Produto");
            Console.WriteLine("2 - Listar Produtos");
            Console.WriteLine("3 - Adicionar ao Estoque");
            Console.WriteLine("4 - Atualizar (Remover do) Estoque");
            Console.WriteLine("5 - Sair\n");

            Console.Write("Escolha uma opção: ");
            int.TryParse(Console.ReadLine(), out op);

            switch (op)
            {
                case 1:
                    CadastrarProduto();
                    break;

                case 2:
                    ListarProdutos();
                    break;

                case 3:
                    AdicionarAoEstoque();
                    break;

                case 4:
                    AtualizarEstoque();
                    break;

                case 5:
                    Console.WriteLine("Saindo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }


        } while (op != 5);


        static void CadastrarProduto()
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine()!;

            Console.Write("Preço: ");
            decimal preco = decimal.Parse(Console.ReadLine()!);

            Console.Write("Descrição: ");
            string descricao = Console.ReadLine()!;

            Console.Write("Categoria: ");
            string categoria = Console.ReadLine()!;

            Console.Write("Quantidade inicial de estoque: ");
            int quantidade = int.Parse(Console.ReadLine()!);

            var produto = new Produtos(nome, preco, descricao, categoria, quantidade);
            produtos.Add(produto);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Produto cadastrado com sucesso!");
            Console.ResetColor();
        }

        static void ListarProdutos()
        {
            if (produtos.Count == 0)
            {
                Console.WriteLine("Nenhum produto cadastrado!");
                return;
            }

            Console.WriteLine("\n--- LISTA DE PRODUTOS ---");

            foreach (var p in produtos)
            {
                Console.WriteLine($"Nome: {p.Nome} | Preço: {p.Preco:C} | Categoria: {p.Categoria} | Estoque: {p.QuantidadeEstoque}");
            }
        }

        static void AdicionarAoEstoque()
        {
            if (produtos.Count == 0)
            {
                Console.WriteLine("Nenhum produto cadastrado!");
                return;
            }

            Console.Write("Digite o nome do produto: ");
            string nome = Console.ReadLine()!;

            var produto = produtos.Find(p => p.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));

            if (produto == null)
            {
                Console.WriteLine("Produto não encontrado!");
                return;
            }

            var controle = new ControleEstoque(produto);

            Console.Write("Quantidade a adicionar: ");
            int quantidade = int.Parse(Console.ReadLine()!);

            controle.AdicionarEstoque(quantidade);
        }

        static void AtualizarEstoque() 
        {
            if (produtos.Count == 0)
            {
                Console.WriteLine("Nenhum produto cadastrado!");
                return;
            }

            Console.Write("Digite o nome do produto: ");
            string nome = Console.ReadLine()!;

            var produto = produtos.Find(p => p.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));

            if (produto == null)
            {
                Console.WriteLine("Produto não encontrado!");
                return;
            }

            var controle = new ControleEstoque(produto);

            Console.Write("Quantidade a remover: ");
            int quantidade = int.Parse(Console.ReadLine()!);

            controle.RemoverEstoque(quantidade);
            controle.MostrarStatusEstoque();
        }
    }
    
}