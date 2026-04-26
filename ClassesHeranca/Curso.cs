public class Curso
{
    public string Nome { get; set; }
    public string Codigo { get; set; }
    public int CargaHoraria { get; set; }

    public override string ToString()
    {
        return $"{Codigo} - {Nome}, {CargaHoraria}h";
    }
}