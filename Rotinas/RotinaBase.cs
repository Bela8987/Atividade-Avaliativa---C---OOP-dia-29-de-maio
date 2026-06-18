using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Atividade_Avaliativa___C____OOP.Interfaces;

namespace Atividade_Avaliativa___C____OOP.Rotinas
{
        public abstract class RotinaBase : IRotina
        {
            public string Nome { get; protected set; }
            public DateTime DataCriacao { get; private set; }

            private List<string> logs;
            private int quantidadeExecucoes;
            private double usoMemoria;

            protected RotinaBase(string nome)
            {
                Nome = nome;
                DataCriacao = DateTime.Now;
                logs = new List<string>();
                quantidadeExecucoes = 0;
                usoMemoria = 0;
            }

            public abstract void Executar();

            public abstract string ObterDescricao();

            public virtual void ExibirCabecalho()
            {
                Console.WriteLine("===================================");
                Console.WriteLine($"ROTINA: {Nome}");
                Console.WriteLine($"Criada em: {DataCriacao}");
                Console.WriteLine("===================================");
            }

            protected void ExecutarComCronometro(Action acao)
            {
                try
                {
                    ExibirCabecalho();

                    Stopwatch cronometro = new Stopwatch();
                    cronometro.Start();

                    acao();

                    cronometro.Stop();

                    quantidadeExecucoes++;
                    usoMemoria = GC.GetTotalMemory(false) / 1024.0 / 1024.0;

                    AdicionarLog($"Executada em {DateTime.Now} | Tempo: {cronometro.ElapsedMilliseconds} ms | Memória: {usoMemoria:F2} MB");
                }
                catch (Exception erro)
                {
                    AdicionarLog($"Erro em {DateTime.Now}: {erro.Message}");
                    Console.WriteLine($"Erro ao executar rotina: {erro.Message}");
                }
            }

            protected void AdicionarLog(string mensagem)
            {
                string log = $"[{Nome}] {mensagem}";
                logs.Add(log);
                SalvarLogEmTxt(log);
            }

            private void SalvarLogEmTxt(string log)
            {
                File.AppendAllText("logs.txt", log + Environment.NewLine);
            }

            public void MostrarLogs()
            {
                Console.WriteLine($"\nLogs da rotina: {Nome}");

                if (logs.Count == 0)
                {
                    Console.WriteLine("Nenhum log registrado.");
                    return;
                }

                foreach (string log in logs)
                {
                    Console.WriteLine(log);
                }

                Console.WriteLine($"Quantidade de execuções: {quantidadeExecucoes}");
                Console.WriteLine($"Último uso de memória registrado: {usoMemoria:F2} MB");
            }

            public int ObterQuantidadeExecucoes()
            {
                return quantidadeExecucoes;
            }

            public double ObterUsoMemoria()
            {
                return usoMemoria;
            }
        }
    }