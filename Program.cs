namespace POO_Estudo;
using POO_Estudo.Models;

class Program
{
    static void Main(string[] args)
    {
        Pessoa p1 = new Pessoa("José", 38);

        p1.Apresentar();

        ContaCorrente contaCorrente = new ContaCorrente(123, 45.09M);
        contaCorrente.Depositar(340M);
        contaCorrente.ConsultarSaldo();
    }
}
