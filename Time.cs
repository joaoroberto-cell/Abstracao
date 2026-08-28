namespace Abstracao
{
    internal class Time
    {
        public string NomeTime;
        public List<Jogador> JogadoresTime = [];

        public void AdicionarJogador(Jogador jogador)
        {
            JogadoresTime.Add(jogador);
        }

        public void ListarJogadores()
        {
            Console.WriteLine("Escalação do time: " + NomeTime);
            foreach (Jogador item in JogadoresTime)
            {
                Console.WriteLine($"Nome: {item.NomeJogador}");
                Console.WriteLine($"Numero: {item.NumeroCamisa}");
                Console.WriteLine($"Posição: {item.PosicaoJogador}");
                Console.WriteLine("--------------------------------");

            }
        }
    }
}
