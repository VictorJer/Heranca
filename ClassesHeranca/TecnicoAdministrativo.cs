public class TecnicoAdministrativo : Funcionario
{
    public string Funcao { get; set; }

    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string, string)>
        {
            ("Nome", Nome),
            ("Matrícula", Matricula),
            ("Função", Funcao)
        };
    }

    public override string ToString()
    {
        return $"{Nome} - {Matricula} - {Funcao}";
    }
}