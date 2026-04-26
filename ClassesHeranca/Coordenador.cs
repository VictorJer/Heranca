public class Coordenador : Funcionario
{
    public string SenhaAlarme { get; set; }

    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string, string)>
        {
            ("Nome", Nome),
            ("Matrícula", Matricula)
        };
    }

    public override string ToString()
    {
        return $"{Nome} - {Matricula}";
    }
}