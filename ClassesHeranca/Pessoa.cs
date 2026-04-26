public abstract class Pessoa
{
    public string Nome { get; set; }
    public string CPF { get; set; }
    public string RG { get; set; }
    public int Idade { get; set; }
    public Logradouro Endereco { get; set; }
    public string Numero { get; set; }
    public string Complemento { get; set; }

    public Pessoa(string nome = "", string cpf = "", string rg = "", int idade = 0,
                  Logradouro endereco = null, string numero = "", string complemento = "")
    {
        Nome = nome;
        CPF = cpf;
        RG = rg;
        Idade = idade;
        Endereco = endereco;
        Numero = numero;
        Complemento = complemento;
    }

    public abstract List<(string campo, string valor)> RetornarDados();
}