public class Program
{
    public static void Main(string[] args)
    {
        // instancia objeto da classe ContaCorrente
        ContaCorrente conta1 = new ContaCorrente();
        conta1.agencia = 12;
        conta1.titular = "Wilson";
        conta1.saldo = 200;
        conta1.conta = "123-x";

        Console.WriteLine("Seu saldo é: R$ " + conta1.saldo);
        Console.WriteLine("Digite o valor de saque: ");
        double valor = double.Parse(Console.ReadLine());

        if (conta1.Saque(valor))
        {
            Console.WriteLine("Saque efetuado com sucesso!");
            Console.WriteLine("Seu saldo atualizado é: R$ " + conta1.saldo);
        }
        else
        {
            Console.WriteLine("Erro ao efetuar o saque!");
            Console.WriteLine("Seu saldo atual é: R$ " + conta1.saldo);
        }
        Cliente cliente1 = new Cliente();
        cliente1.Nome = "Juliana";//Executa set
        console.WriteLine(cliente1.nome);//Executa get
        cliente1.setCpf("0909090");
        
    }
}