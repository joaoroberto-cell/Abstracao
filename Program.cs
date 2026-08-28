namespace Abstracao
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //EXERCICIO 3
            ContaBancaria contaNova = new ContaBancaria("Carlos", 20, 1000);

            Console.WriteLine($"Saldo inicial do {contaNova.titular}: {contaNova.saldo}");

            Console.WriteLine("Insira o valor à ser depositado: ");
            double valorDepositado = double.Parse(Console.ReadLine());
            contaNova.depositar(valorDepositado);


            Console.WriteLine("Insira o valor à ser sacado: ");
            double valorSacado = double.Parse(Console.ReadLine());
            contaNova.sacar(valorSacado);
            Console.WriteLine($"Saldo final do {contaNova.titular}: {contaNova.saldo}");

            Console.ReadKey();
        }
    }
}
