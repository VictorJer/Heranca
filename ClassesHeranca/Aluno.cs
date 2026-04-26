public class Aluno : Pessoa
{
    public string Matricula { get; set; }
    public Curso Curso { get; set; }

    public Aluno(string nome = "", string cpf = "", string rg = "", int idade = 0,
                 Logradouro endereco = null, string numero = "", string complemento = "",
                 string matricula = "", Curso curso = null)
        : base(nome, cpf, rg, idade, endereco, numero, complemento)
    {
        Matricula = matricula;
        Curso = curso;
    }

    public override List<(string campo, string valor)> RetornarDados()
    {
        return new List<(string, string)>
        {
            ("Nome", Nome),
            ("Matrícula", Matricula),
            ("Curso", Curso?.Nome)
        };
    }

    public override string ToString()
    {
        return $"{Nome} - {Matricula} - {Curso?.Nome}";
    }
}