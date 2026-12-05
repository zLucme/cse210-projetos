using System;
using System.Collections.Generic;
using System.IO;

namespace ProgramaMetasEternas
{
    public class GerenciadorDeMetas
    {
        private List<Meta> _metas;
        private int _pontos;

        public GerenciadorDeMetas()
        {
            _metas = new List<Meta>();
            _pontos = 0;
        }

        public void Iniciar()
        {
            string escolha = "";
            while (escolha != "6")
            {
                ExibirInfoJogador();

                Console.WriteLine("\nOpções do Menu:");
                Console.WriteLine("  1. Criar Nova Meta");
                Console.WriteLine("  2. Listar Metas");
                Console.WriteLine("  3. Salvar Metas");
                Console.WriteLine("  4. Carregar Metas");
                Console.WriteLine("  5. Registrar Evento");
                Console.WriteLine("  6. Sair");
                Console.Write("Selecione uma opção do menu: ");
                escolha = Console.ReadLine();

                switch (escolha)
                {
                    case "1":
                        CriarMeta();
                        break;
                    case "2":
                        ListarDetalhesDasMetas();
                        break;
                    case "3":
                        SalvarMetas();
                        break;
                    case "4":
                        CarregarMetas();
                        break;
                    case "5":
                        RegistrarEvento();
                        break;
                    case "6":
                        Console.WriteLine("Até logo! Continue firme em suas metas eternas!");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }

        public void ExibirInfoJogador()
        {
            int nivel = (_pontos / 1000) + 1;
            if (nivel < 1) nivel = 1;

            string patente = nivel switch
            {
                1 => "Aprendiz da Jornada",
                2 => "Explorador Dedicado",
                3 => "Guardião dos Hábitos",
                4 => "Cavaleiro da Disciplina",
                5 => "Mestre das Escrituras",
                _ => "Lenda Eterna (Nível Máximo)"
            };

            Console.WriteLine("\n==================================================");
            Console.WriteLine($"🌟 PONTUAÇÃO ATUAL: {_pontos} pontos");
            Console.WriteLine($"🛡️  NÍVEL {nivel} - Patente: {patente}");
            Console.WriteLine("==================================================");
        }

        public void ListarNomesDasMetas()
        {
            Console.WriteLine("\nAs metas são:");
            for (int i = 0; i < _metas.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {_metas[i].GetNome()}");
            }
        }

        public void ListarDetalhesDasMetas()
        {
            Console.WriteLine("\n--- SUAS METAS ---");
            if (_metas.Count == 0)
            {
                Console.WriteLine("Nenhuma meta cadastrada ainda.");
                return;
            }

            for (int i = 0; i < _metas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
            }
        }

        public void CriarMeta()
        {
            Console.WriteLine("\nOs tipos de metas são:");
            Console.WriteLine("  1. Meta Simples (Concluída uma única vez)");
            Console.WriteLine("  2. Meta Eterna (Nunca termina, ganha pontos sempre)");
            Console.WriteLine("  3. Meta de Lista de Tarefas (Concluída após X vezes + Bônus)");
            Console.WriteLine("  4. Meta Negativa (Perde pontos se praticar um mau hábito)");
            Console.Write("Qual tipo de meta você gostaria de criar? ");
            string tipo = Console.ReadLine();

            Console.Write("Qual é o nome da sua meta? ");
            string nome = Console.ReadLine();

            Console.Write("Qual é uma breve descrição dela? ");
            string descricao = Console.ReadLine();

            Console.Write("Qual é a quantidade de pontos associada a esta meta? ");
            string pontos = Console.ReadLine();
            if (!int.TryParse(pontos, out _))
            {
                Console.WriteLine("Valor inválido. Usando 50 pontos como padrão.");
                pontos = "50";
            }

            switch (tipo)
            {
                case "1":
                    _metas.Add(new MetaSimples(nome, descricao, pontos));
                    break;
                case "2":
                    _metas.Add(new MetaEterna(nome, descricao, pontos));
                    break;
                case "3":
                    Console.Write("Quantas vezes esta meta precisa ser cumprida para um bônus? ");
                    int total = int.Parse(Console.ReadLine());
                    Console.Write("Qual é o bônus por cumpri-la tantas vezes? ");
                    int bonus = int.Parse(Console.ReadLine());
                    _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, total, bonus));
                    break;
                case "4":
                    _metas.Add(new MetaNegativa(nome, descricao, pontos));
                    break;
                default:
                    Console.WriteLine("Tipo de meta inválido. Meta não criada.");
                    break;
            }
        }

        public void RegistrarEvento()
        {
            if (_metas.Count == 0)
            {
                Console.WriteLine("\nNão há metas para registrar. Crie uma meta primeiro!");
                return;
            }

            ListarNomesDasMetas();
            Console.Write("Qual meta você realizou (ou deslize cometeu)? ");
            if (int.TryParse(Console.ReadLine(), out int indice) && indice >= 1 && indice <= _metas.Count)
            {
                int nivelAnterior = (_pontos / 1000) + 1;
                int pontosGanhos = _metas[indice - 1].RegistrarEvento();
                _pontos += pontosGanhos;

                if (pontosGanhos > 0)
                {
                    Console.WriteLine($"Parabéns! Você ganhou {pontosGanhos} pontos!");
                }

                int novoNivel = (_pontos / 1000) + 1;
                if (novoNivel > nivelAnterior)
                {
                    Console.WriteLine($"\n🎊 SUBIU DE NÍVEL! Você alcançou o Nível {novoNivel}! 🎊");
                }
            }
            else
            {
                Console.WriteLine("Seleção inválida.");
            }
        }

        public void SalvarMetas()
        {
            Console.Write("Qual é o nome do arquivo para salvar as metas (ex: metas.txt)? ");
            string nomeArquivo = Console.ReadLine();

            try
            {
                using (StreamWriter arquivoSaida = new StreamWriter(nomeArquivo))
                {
                    arquivoSaida.WriteLine(_pontos);
                    foreach (Meta meta in _metas)
                    {
                        arquivoSaida.WriteLine(meta.ObterRepresentacaoEmTexto());
                    }
                }
                Console.WriteLine("Metas salvas com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar o arquivo: {ex.Message}");
            }
        }

        public void CarregarMetas()
        {
            Console.Write("Qual é o nome do arquivo para carregar as metas (ex: metas.txt)? ");
            string nomeArquivo = Console.ReadLine();

            if (!File.Exists(nomeArquivo))
            {
                Console.WriteLine("Arquivo não encontrado.");
                return;
            }

            try
            {
                string[] linhas = File.ReadAllLines(nomeArquivo);
                _metas.Clear();
                _pontos = int.Parse(linhas[0]);

                for (int i = 1; i < linhas.Length; i++)
                {
                    string[] partes = linhas[i].Split(':');
                    string tipoMeta = partes[0];
                    string[] detalhes = partes[1].Split('|');

                    string nome = detalhes[0];
                    string descricao = detalhes[1];
                    string pontos = detalhes[2];

                    if (tipoMeta == "MetaSimples")
                    {
                        bool estaConcluida = bool.Parse(detalhes[3]);
                        _metas.Add(new MetaSimples(nome, descricao, pontos, estaConcluida));
                    }
                    else if (tipoMeta == "MetaEterna")
                    {
                        _metas.Add(new MetaEterna(nome, descricao, pontos));
                    }
                    else if (tipoMeta == "MetaDeListaDeTarefas")
                    {
                        int bonus = int.Parse(detalhes[3]);
                        int total = int.Parse(detalhes[4]);
                        int concluidas = int.Parse(detalhes[5]);
                        _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, total, bonus, concluidas));
                    }
                    else if (tipoMeta == "MetaNegativa")
                    {
                        int deslizes = int.Parse(detalhes[3]);
                        _metas.Add(new MetaNegativa(nome, descricao, pontos, deslizes));
                    }
                }
                Console.WriteLine("Metas carregadas com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar o arquivo: {ex.Message}");
            }
        }
    }
}