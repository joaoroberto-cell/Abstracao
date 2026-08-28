namespace Abstracao
{
    internal class Aluno
    {
        public string nomeAluno;
        public string matriculaAluno;
        public double nota1;
        public double nota2;

        public double calcularMedia()
        {
            double media = (nota1 + nota2) / 2;
            return media;
        }
    }
}
