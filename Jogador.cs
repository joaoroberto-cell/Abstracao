namespace Abstracao
{
    internal class Jogador
    {
        public string NomeJogador;
        public string PosicaoJogador;
        public int NumeroCamisa;

        public Jogador(string nome, string posicao, int numero)
        {
            NomeJogador = nome;
            PosicaoJogador = posicao;
            NumeroCamisa = numero;
        }
    }
}
