using System;
using System.Collections.Generic;

namespace SistemaEnvioMensagens
{
    // Classe base pra todas as mensagens
    public abstract class Mensagem
    {
        public string Conteudo { get; set; }
        public DateTime DataEnvio { get; set; }

        protected Mensagem(string conteudo)
        {
            Conteudo = conteudo;
            DataEnvio = DateTime.Now;
        }

        public abstract string ObterDetalhes();
    }

    public class MensagemTexto : Mensagem
    {
        public MensagemTexto(string conteudo) : base(conteudo) { }

        public override string ObterDetalhes()
        {
            return $"Mensagem de texto: {Conteudo} (enviada em {DataEnvio:dd/MM/yyyy HH:mm})";
        }
    }

    public class MensagemVideo : Mensagem
    {
        public string Arquivo { get; set; }
        public string Formato { get; set; }
        public int Duracao { get; set; }

        public MensagemVideo(string conteudo, string arquivo, string formato, int duracao)
            : base(conteudo)
        {
            Arquivo = arquivo;
            Formato = formato;
            Duracao = duracao;
        }

        public override string ObterDetalhes()
        {
            return $"Video: {Conteudo} - Arquivo: {Arquivo} ({Formato}, {Duracao}seg) - {DataEnvio:dd/MM/yyyy HH:mm}";
        }
    }

    public class MensagemFoto : Mensagem
    {
        public string Arquivo { get; set; }
        public string Formato { get; set; }

        public MensagemFoto(string conteudo, string arquivo, string formato)
            : base(conteudo)
        {
            Arquivo = arquivo;
            Formato = formato;
        }

        public override string ObterDetalhes()
        {
            return $"Foto: {Conteudo} - Arquivo: {Arquivo} ({Formato}) - {DataEnvio:dd/MM/yyyy HH:mm}";
        }
    }

    public class MensagemArquivo : Mensagem
    {
        public string Arquivo { get; set; }
        public string Formato { get; set; }

        public MensagemArquivo(string conteudo, string arquivo, string formato)
            : base(conteudo)
        {
            Arquivo = arquivo;
            Formato = formato;
        }

        public override string ObterDetalhes()
        {
            return $"Arquivo: {Conteudo} - {Arquivo} ({Formato}) - {DataEnvio:dd/MM/yyyy HH:mm}";
        }
    }

    // Interface dos canais
    public interface ICanalComunicacao
    {
        bool Enviar(Mensagem msg, string destinatario);
        string Nome();
    }

    // Classe base dos canais
    public abstract class Canal : ICanalComunicacao
    {
        protected string nome;

        protected Canal(string nome)
        {
            this.nome = nome;
        }

        public abstract bool Enviar(Mensagem msg, string destinatario);

        public string Nome()
        {
            return nome;
        }

        protected void Log(string destinatario, Mensagem msg)
        {
            Console.WriteLine($"\n--- {nome} ---");
            Console.WriteLine($"Para: {destinatario}");
            Console.WriteLine(msg.ObterDetalhes());
            Console.WriteLine("Status: Enviado");
        }
    }

    public class WhatsApp : Canal
    {
        public WhatsApp() : base("WhatsApp") { }

        public override bool Enviar(Mensagem msg, string telefone)
        {
            if (string.IsNullOrEmpty(telefone))
                return false;

            Log($"Tel: {telefone}", msg);
            return true;
        }
    }

    public class Telegram : Canal
    {
        public Telegram() : base("Telegram") { }

        public override bool Enviar(Mensagem msg, string identificador)
        {
            if (string.IsNullOrEmpty(identificador))
                return false;

            Log(identificador, msg);
            return true;
        }
    }

    public class Facebook : Canal
    {
        public Facebook() : base("Facebook") { }

        public override bool Enviar(Mensagem msg, string usuario)
        {
            if (string.IsNullOrEmpty(usuario))
                return false;

            Log($"@{usuario}", msg);
            return true;
        }
    }

    public class Instagram : Canal
    {
        public Instagram() : base("Instagram") { }

        public override bool Enviar(Mensagem msg, string usuario)
        {
            if (string.IsNullOrEmpty(usuario))
                return false;

            Log($"@{usuario}", msg);
            return true;
        }
    }

    // Gerenciador simples
    public class Gerenciador
    {
        private List<ICanalComunicacao> canais;

        public Gerenciador()
        {
            canais = new List<ICanalComunicacao>();
            canais.Add(new WhatsApp());
            canais.Add(new Telegram());
            canais.Add(new Facebook());
            canais.Add(new Instagram());
        }

        public bool EnviarPor(string nomeCanal, Mensagem msg, string dest)
        {
            foreach (var canal in canais)
            {
                if (canal.Nome().ToLower() == nomeCanal.ToLower())
                {
                    return canal.Enviar(msg, dest);
                }
            }

            Console.WriteLine($"Canal {nomeCanal} nao encontrado");
            return false;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sistema de Envio de Mensagens\n");

            Gerenciador gerenciador = new Gerenciador();

            // Testando alguns envios
            MensagemTexto texto1 = new MensagemTexto("Oi, tudo bem?");
            gerenciador.EnviarPor("whatsapp", texto1, "+5511999887766");

            MensagemFoto foto = new MensagemFoto("Olha essa foto", "praia.jpg", "JPG");
            gerenciador.EnviarPor("instagram", foto, "joaosilva");

            MensagemVideo video = new MensagemVideo("Video tutorial", "aula.mp4", "MP4", 180);
            gerenciador.EnviarPor("telegram", video, "@maria");

            MensagemArquivo arq = new MensagemArquivo("Segue o PDF", "doc.pdf", "PDF");
            gerenciador.EnviarPor("facebook", arq, "pedro");

            Console.WriteLine("\nPressione qualquer tecla...");
            Console.ReadKey();
        }
    }
}