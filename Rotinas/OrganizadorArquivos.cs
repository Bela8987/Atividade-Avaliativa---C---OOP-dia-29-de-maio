using System;

namespace Atividade_Avaliativa___C____OOP.Rotinas
{
    public class OrganizadorArquivos : RotinaBase
    {
        private Random random;

        public OrganizadorArquivos() : base("Organizador de Arquivos")
        {
            random = new Random();
        }

        public override void Executar()
        {
            ExecutarComCronometro(() =>
            {
                int imagens = random.Next(5, 31);
                int videos = random.Next(2, 16);
                int documentos = random.Next(10, 41);

                Console.WriteLine("Organizando arquivos...");
                Console.WriteLine($"Imagens organizadas: {imagens}");
                Console.WriteLine($"Vídeos organizados: {videos}");
                Console.WriteLine($"Documentos organizados: {documentos}");

                AdicionarLog($"Organizados: {imagens} imagens, {videos} vídeos e {documentos} documentos.");
            });
        }

        public override string ObterDescricao()
        {
            return "Organiza arquivos simulando separação por imagens, vídeos e documentos.";
        }
    }
}