public class Logradouro
{
    public string Tipo { get; set; }
    public string Nome { get; set; }
    public string Cidade { get; set; }
    public string Estado { get; set; }

    public override string ToString()
    {
        return $"{Tipo} {Nome}, {Cidade}/{Estado}";
    }
}