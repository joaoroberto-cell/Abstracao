namespace Abstracao
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //CRIANDO O OBJETO (INSTANCIAÇÃO)
            Carro meuFusca = new Carro();

            meuFusca.Marca = "Volkswagen";
            meuFusca.Modelo = "Fusca";
            meuFusca.Ano = 1975;
            meuFusca.Cor = "Azul";

            Carro carroVizinho = new Carro();

            carroVizinho.Marca = "Fiat";
            carroVizinho.Modelo = "Uno";
            carroVizinho.Ano = 2010;
            carroVizinho.Cor = "Prata";

            Console.WriteLine("Informações do meu carro:");
            meuFusca.ExibirInformacoes();

            Console.WriteLine("Informações do carro do meu vizinho");
            carroVizinho.ExibirInformacoes();

            //EXERCICIO 1
            Produto caneta = new Produto();

            caneta.nome = "Caneta Bic";
            caneta.preco = 5.90;
            caneta.qtdEmEstoque = 50;

            Console.WriteLine("Informações do produto: ");
            caneta.exibirInfoProduto();

            Produto caderno = new Produto();

            caderno.nome = "Caderno Jandaia";
            caderno.preco = 17.59;
            caderno.qtdEmEstoque = 61;

            Console.WriteLine("Informações do produto: ");
            caderno.exibirInfoProduto();

            Console.ReadKey();
        }
    }
}
