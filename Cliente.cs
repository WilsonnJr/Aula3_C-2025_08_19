public class Cliente
{
    string nome;
    string cpf { get; set; }
    string email 
    string telefone;
    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }
    public string getCpf()
    {
        return cpf;
    }

    public string setCpf(string cpf)
    {
        this.cpf = cpf;
    }
   
}