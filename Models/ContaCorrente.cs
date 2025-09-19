using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO_Estudo.Models
{
    public class ContaCorrente
    {
        public ContaCorrente(int id, decimal saldo)
        {
            Id = id;
            Saldo = saldo;
        }
    
        public int Id { get; set; }
        private decimal Saldo;

        public void Depositar(decimal valor)
        {
            Saldo += valor;
        }
        public void Sacar(decimal valor)
        {
            Saldo -= valor;
        }
        public void ConsultarSaldo()
        {
            Console.WriteLine($"Seu saldo é: {Saldo}");
        }
    }
}