namespace aplicaçãoHeranca
{
    internal class Program
    {
        static void Main()
        {
            List<Pessoa> lista = new List<Pessoa>();

            // Curso
            Curso si = new Curso
            {
                Nome = "Sistemas de Informação",
                Codigo = "SI",
                CargaHoraria = 3000
            };

            // Endereço
            Logradouro end = new Logradouro
            {
                Tipo = "Rua",
                Nome = "Rua A",
                Cidade = "Curitiba",
                Estado = "PR"
            };

            // ========================
            // ALUNOS (3)
            // ========================
            lista.Add(new Aluno("João da Silva", "", "", 20, end, "1", "", "A1", si));
            lista.Add(new Aluno("Aluno 2", "", "", 21, end, "2", "", "A2", si));
            lista.Add(new Aluno("Aluno 3", "", "", 22, end, "3", "", "A3", si));

            // ========================
            // PROFESSORES (2)
            // ========================
            lista.Add(new Professor
            {
                Nome = "Carlos Souza",
                Matricula = "P1",
                AreaAtuacao = "Tecnologia",
                Titulacao = "Mestre"
            });

            lista.Add(new Professor
            {
                Nome = "Ana Lima",
                Matricula = "P2",
                AreaAtuacao = "Tecnologia",
                Titulacao = "Mestre"
            });

            // ========================
            // COORDENADOR (1)
            // ========================
            lista.Add(new Coordenador
            {
                Nome = "Roberto Alves",
                Matricula = "C1",
                SenhaAlarme = "AbcBolinhas"
            });

            // ========================
            // TÉCNICOS (2)
            // ========================
            lista.Add(new TecnicoAdministrativo
            {
                Nome = "Lucas Silva",
                Matricula = "T1",
                Funcao = "Desenvolvedor"
            });

            lista.Add(new TecnicoAdministrativo
            {
                Nome = "Marcos Pereira",
                Matricula = "T2",
                Funcao = "Desenvolvedor"
            });

            // ========================
            // LISTAGEM
            // ========================
            foreach (var p in lista)
            {
                Console.WriteLine("Tipo: " + p.GetType().Name);
                Console.WriteLine("Objeto: " + p.ToString());

                Console.WriteLine("Dados:");
                foreach (var d in p.RetornarDados())
                {
                    Console.WriteLine($"{d.campo}: {d.valor}");
                }

                Console.WriteLine("---------------------------");
            }
        }
    }
}