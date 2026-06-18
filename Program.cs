using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Atividade_Avaliativa___C____OOP.Interfaces;
using Atividade_Avaliativa___C____OOP.Models;
using Atividade_Avaliativa___C____OOP.Rotinas;

namespace SistemaRotinaInteligente
{
    public class Program
    {
        public static void Main(string[] args)
        {
            ConfiguracaoSistema configuracao = CarregarConfiguracao();

            List<IRotina> rotinas = new List<IRotina>
            {
                new LimpezaTemp(),
                new MonitorMemoria(configuracao.LimiteMemoriaAlerta),
                new BackupRotina(),
                new OrganizadorArquivos(),
                new DiagnosticoSistema()
            };

            int opcao;

            do
            {
                ExibirMenu();

                try
                {
                    Console.Write("Escolha uma opção: ");
                    opcao = int.Parse(Console.ReadLine() ?? "0");

                    switch (opcao)
                    {
                        case 1:
                            rotinas[0].Executar();
                            break;

                        case 2:
                            rotinas[1].Executar();
                            break;

                        case 3:
                            rotinas[2].Executar();
                            break;

                        case 4:
                            rotinas[3].Executar();
                            break;

                        case 5:
                            rotinas[4].Executar();
                            break;

                        case 6:
                            ExecutarTodas(rotinas);
                            break;

                        case 7:
                            MostrarTodosLogs(rotinas);
                            break;

                        case 0:
                            Console.WriteLine("Saindo do sistema...");
                            break;

                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    opcao = -1;
                    Console.WriteLine("Digite apenas números.");
                }
                catch (Exception erro)
                {
                    opcao = -1;
                    Console.WriteLine($"Erro inesperado: {erro.Message}");
                }

                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
                Console.Clear();

            } while (opcao != 0);
        }

        private static void ExibirMenu()
        {
            Console.WriteLine("=====================================");
            Console.WriteLine(" SISTEMA DE ROTINA INTELIGENTE");
            Console.WriteLine("=====================================");
            Console.WriteLine("1 - Executar Limpeza");
            Console.WriteLine("2 - Monitorar Memória");
            Console.WriteLine("3 - Fazer Backup");
            Console.WriteLine("4 - Organizar Arquivos");
            Console.WriteLine("5 - Diagnóstico");
            Console.WriteLine("6 - Executar Todas");
            Console.WriteLine("7 - Mostrar Logs");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("=====================================");
        }

        private static void ExecutarTodas(List<IRotina> rotinas)
        {
            foreach (IRotina rotina in rotinas)
            {
                rotina.Executar();
                Console.WriteLine();
            }
        }

        private static void MostrarTodosLogs(List<IRotina> rotinas)
        {
            foreach (IRotina rotina in rotinas)
            {
                if (rotina is RotinaBase rotinaBase)
                {
                    rotinaBase.MostrarLogs();
                    Console.WriteLine();
                }
            }

            Console.WriteLine("Os logs também foram salvos no arquivo logs.txt.");
        }

        private static ConfiguracaoSistema CarregarConfiguracao()
        {
            try
            {
                if (!File.Exists("appsettings.json"))
                {
                    return new ConfiguracaoSistema
                    {
                        LimiteMemoriaAlerta = 75
                    };
                }

                string json = File.ReadAllText("appsettings.json");

                ConfiguracaoSistema? configuracao =
                    JsonSerializer.Deserialize<ConfiguracaoSistema>(json);

                if (configuracao == null)
                {
                    return new ConfiguracaoSistema
                    {
                        LimiteMemoriaAlerta = 75
                    };
                }

                return configuracao;
            }
            catch
            {
                return new ConfiguracaoSistema
                {
                    LimiteMemoriaAlerta = 75
                };
            }
        }
    }
}