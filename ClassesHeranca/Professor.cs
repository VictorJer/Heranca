public class Professor : Funcionario
{
    public string AreaAtuacao { get; set; }
    public string Titulacao { get; set; }

    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string, string)>
        {
            ("Nome", Nome),
            ("Matrícula", Matricula),
            ("Titulação", Titulacao),
            ("Área", AreaAtuacao)
        };
    }

    public override string ToString()
    {
        return $"{Nome} - {Matricula} - {Titulacao} - {AreaAtuacao}";
    }
}