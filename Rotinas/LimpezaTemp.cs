using System;

namespace Atividade_Avaliativa___C____OOP.Rotinas
{
    public class LimpezaTemp : RotinaBase
    {
        private Random random;

        public LimpezaTemp() : base("Limpeza de Temporários")
        {
            random = new Random();
        }

        public override void Executar()
        {
            ExecutarComCronometro(() =>
            {
                int arquivosRemovidos = random.Next(10, 101);

                Console.WriteLine("Limpando arquivos temporários...");
                Console.WriteLine($"{arquivosRemovidos} arquivos temporários removidos.");

                AdicionarLog($"{arquivosRemovidos} arquivos temporários removidos.");
            });
        }

        public override string ObterDescricao()
        {
            return "Remove arquivos temporários do sistema de forma simulada.";
        }
    }
}