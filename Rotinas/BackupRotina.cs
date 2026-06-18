using System;

namespace Atividade_Avaliativa___C____OOP.Rotinas
{
    public class BackupRotina : RotinaBase
    {
        public BackupRotina() : base("Backup Automático")
        {
        }

        public override void Executar()
        {
            ExecutarComCronometro(() =>
            {
                Console.Write("Informe a pasta de origem: ");
                string origem = Console.ReadLine() ?? "";

                Console.Write("Informe a pasta de destino: ");
                string destino = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(origem) || string.IsNullOrWhiteSpace(destino))
                {
                    throw new Exception("Origem e destino não podem estar vazios.");
                }

                Console.WriteLine("Iniciando backup...");
                Console.WriteLine($"Arquivos copiados de '{origem}' para '{destino}'.");
                Console.WriteLine("Backup concluído com sucesso.");

                AdicionarLog($"Backup simulado de '{origem}' para '{destino}'.");
            });
        }

        public override string ObterDescricao()
        {
            return "Simula um backup automático entre duas pastas.";
        }
    }
}