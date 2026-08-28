using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Abstracao
{
    internal class ContaBancaria
    {
        public string titular;
        public int numeroConta;
        public double saldo;

        public ContaBancaria(string nomePessoa, int conta, double saldoPessoa)
        {
            titular = nomePessoa;
            numeroConta = conta;
            saldo = saldoPessoa;
        }

        public double depositar(double valor)
        {

            saldo += valor;
            return saldo;
        }

        public double sacar(double valor)
        {
            if (saldo < valor)
            {
                Console.WriteLine("Saldo Insuficiente");
            }
            saldo -= valor;
            return saldo;
        }
    }
}
