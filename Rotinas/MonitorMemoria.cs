using System;

namespace Atividade_Avaliativa___C____OOP.Rotinas
{
    public class MonitorMemoria : RotinaBase
    {
        private double limiteAlerta;
        private Random random;

        public MonitorMemoria(double limiteAlerta) : base("Monitor de Memória")
        {
            this.limiteAlerta = limiteAlerta;
            random = new Random();
        }

        public override void Executar()
        {
            ExecutarComCronometro(() =>
            {
                double usoMemoria = random.Next(30, 96);

                Console.WriteLine($"Uso atual de memória: {usoMemoria}%");

                if (usoMemoria > limiteAlerta)
                {
                    Console.WriteLine("ALERTA: uso de memória acima do limite!");
                    AdicionarLog($"Alerta: memória em {usoMemoria}%.");
                }
                else
                {
                    Console.WriteLine("Uso de memória dentro do normal.");
                    AdicionarLog($"Memória em nível normal: {usoMemoria}%.");
                }
            });
        }

        public override string ObterDescricao()
        {
            return "Monitora o uso de memória e alerta caso ultrapasse o limite.";
        }
    }
}