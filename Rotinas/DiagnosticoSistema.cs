using System;

namespace Atividade_Avaliativa___C____OOP.Rotinas
{
    public class DiagnosticoSistema : RotinaBase
    {
        public DiagnosticoSistema() : base("Diagnóstico do Sistema")
        {
        }

        public override void Executar()
        {
            ExecutarComCronometro(() =>
            {
                Console.WriteLine($"Nome da máquina: {Environment.MachineName}");
                Console.WriteLine($"Usuário: {Environment.UserName}");
                Console.WriteLine($"Sistema operacional: {Environment.OSVersion}");
                Console.WriteLine($"Data e hora: {DateTime.Now}");

                AdicionarLog("Diagnóstico do sistema realizado.");
            });
        }

        public override string ObterDescricao()
        {
            return "Mostra informações básicas do computador.";
        }
    }
}