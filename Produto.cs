namespace Abstracao
{
    public class Produto
    {
        public string nome;
        public double preco;
        public int qtdEmEstoque;

        public void exibirInfoProduto()
        {
            Console.WriteLine($"Produto: {nome}");
            Console.WriteLine($"Preço: {preco}");
            Console.WriteLine($"Quantidade em estoque: {qtdEmEstoque}");
            Console.WriteLine("------------------------");
        }
    }
}
