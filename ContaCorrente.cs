public class ContaCorrente
{
    public string titular;
    public int agencia;
    public string conta;
    public double saldo;

    // Método para saque
    public bool Saque(double valor)
    {
        if (valor <= saldo)
        {
            saldo -= valor;
            return true;
        }
        else
        {
            return false;
        }
    }
}