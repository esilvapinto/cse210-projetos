// Classe que "comanda" o programa: guarda a lista de metas e a pontuação,
// mostra o menu e salva/carrega o arquivo.
public class GerenciadorDeMetas
{
    private List<Meta> _metas;
    private int _pontuacao;

    // EXTRA (gamificação): a cada 1000 pontos o usuário sobe de nível
    // e ganha um novo título. Depois do último título, continua subindo de nível.
    private const int PontosPorNivel = 1000;
    private string[] _titulos =
    {
        "Aprendiz da Jornada",
        "Discípulo Dedicado",
        "Servo Fiel",
        "Missionário Valente",
        "Guardião do Convênio",
        "Herói de Helamã",
        "Pioneiro Incansável",
        "Ninja Unicórnio Eterno"
    };

    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontuacao = 0;
    }

    public void Iniciar()
    {
        string opcao = "";

        while (opcao != "7")
        {
            Console.WriteLine();
            ExibirInfoJogador();
            Console.WriteLine();
            Console.WriteLine("Opções do menu:");
            Console.WriteLine("  1. Criar nova meta");
            Console.WriteLine("  2. Listar metas");
            Console.WriteLine("  3. Salvar metas");
            Console.WriteLine("  4. Carregar metas");
            Console.WriteLine("  5. Registrar evento");
            Console.WriteLine("  6. Excluir meta");
            Console.WriteLine("  7. Sair");
            Console.Write("Selecione uma opção do menu: ");
            opcao = Console.ReadLine() ?? "7";

            switch (opcao)
            {
                case "1": CriarMeta(); break;
                case "2": ListarDetalhesDasMetas(); break;
                case "3": SalvarMetas(); break;
                case "4": CarregarMetas(); break;
                case "5": RegistrarEvento(); break;
                case "6": ExcluirMeta(); break;
                case "7": Console.WriteLine("Até logo! Continue firme na sua Missão Eterna."); break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }

    // ---------- Pontuação e nível ----------

    private int CalcularNivel(int pontos)
    {
        if (pontos < 0)
        {
            return 1;
        }
        return pontos / PontosPorNivel + 1;
    }

    private string ObterTitulo(int nivel)
    {
        int indice = Math.Min(nivel - 1, _titulos.Length - 1);
        return _titulos[indice];
    }

    public void ExibirInfoJogador()
    {
        int nivel = CalcularNivel(_pontuacao);
        int faltam = nivel * PontosPorNivel - Math.Max(_pontuacao, 0);
        Console.WriteLine($"Você tem {_pontuacao} pontos.");
        Console.WriteLine($"Nível {nivel} - {ObterTitulo(nivel)} (faltam {faltam} pontos para o próximo nível)");
    }

    // ---------- Listagens ----------

    public void ListarNomesDasMetas()
    {
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_metas[i].ObterNome()}");
        }
    }

    public void ListarDetalhesDasMetas()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Você ainda não tem metas.");
            return;
        }

        Console.WriteLine("Suas metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            // Polimorfismo: cada meta mostra seus próprios detalhes.
            Console.WriteLine($"  {i + 1}. {_metas[i].ObterDetalhes()}");
        }
    }

    // ---------- Criar ----------

    public void CriarMeta()
    {
        Console.WriteLine("Os tipos de metas são:");
        Console.WriteLine("  1. Meta Simples");
        Console.WriteLine("  2. Meta Eterna");
        Console.WriteLine("  3. Meta de Lista de Tarefas (Checklist)");
        Console.WriteLine("  4. Meta Negativa (mau hábito - perde pontos)");
        Console.Write("Que tipo de meta você gostaria de criar? ");
        string tipo = Console.ReadLine();

        if (tipo != "1" && tipo != "2" && tipo != "3" && tipo != "4")
        {
            Console.WriteLine("Tipo inválido.");
            return;
        }

        string nome = LerTexto("Qual é o nome da sua meta? ");
        string descricao = LerTexto("Qual é uma breve descrição dela? ");

        string perguntaPontos = tipo == "4"
            ? "Quantos pontos você PERDE cada vez que cair nesse hábito? "
            : "Qual é a quantidade de pontos associada a esta meta? ";
        int pontos = LerInteiro(perguntaPontos);

        switch (tipo)
        {
            case "1":
                _metas.Add(new MetaSimples(nome, descricao, pontos));
                break;
            case "2":
                _metas.Add(new MetaEterna(nome, descricao, pontos));
                break;
            case "3":
                int alvo = LerInteiro("Quantas vezes esta meta precisa ser cumprida para receber o bônus? ");
                int bonus = LerInteiro("Qual é o bônus por cumpri-la tantas vezes? ");
                _metas.Add(new MetaChecklist(nome, descricao, pontos, alvo, bonus));
                break;
            case "4":
                _metas.Add(new MetaNegativa(nome, descricao, pontos));
                break;
        }

        Console.WriteLine("Meta criada!");
    }

    // ---------- Registrar ----------

    public void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Você ainda não tem metas para registrar.");
            return;
        }

        Console.WriteLine("As metas são:");
        ListarNomesDasMetas();
        int escolha = LerInteiro("Qual meta você realizou? ");

        if (escolha < 1 || escolha > _metas.Count)
        {
            Console.WriteLine("Número de meta inválido.");
            return;
        }

        int nivelAntes = CalcularNivel(_pontuacao);

        // Polimorfismo: o mesmo comando funciona diferente para cada tipo de meta.
        int pontosGanhos = _metas[escolha - 1].RegistrarEvento();
        _pontuacao += pontosGanhos;

        if (pontosGanhos > 0)
        {
            Console.WriteLine($"Parabéns! Você ganhou {pontosGanhos} pontos!");
        }
        else if (pontosGanhos < 0)
        {
            Console.WriteLine($"Você perdeu {-pontosGanhos} pontos.");
        }

        Console.WriteLine($"Agora você tem {_pontuacao} pontos.");

        int nivelDepois = CalcularNivel(_pontuacao);
        if (nivelDepois > nivelAntes)
        {
            Console.WriteLine();
            Console.WriteLine("**********************************************");
            Console.WriteLine($"   SUBIU DE NÍVEL! Agora você é nível {nivelDepois}!");
            Console.WriteLine($"   Novo título: {ObterTitulo(nivelDepois)}");
            Console.WriteLine("**********************************************");
        }
    }

    // ---------- Excluir ----------

    // EXTRA: remove uma meta criada por engano. Os pontos já ganhos continuam.
    public void ExcluirMeta()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Você ainda não tem metas para excluir.");
            return;
        }

        Console.WriteLine("As metas são:");
        ListarNomesDasMetas();
        int escolha = LerInteiro("Qual meta você quer excluir? (0 para cancelar) ");

        if (escolha == 0)
        {
            Console.WriteLine("Exclusão cancelada.");
            return;
        }

        if (escolha > _metas.Count)
        {
            Console.WriteLine("Número de meta inválido.");
            return;
        }

        Meta meta = _metas[escolha - 1];
        Console.Write($"Tem certeza que quer excluir \"{meta.ObterNome()}\"? (s/n) ");
        string resposta = (Console.ReadLine() ?? "").Trim().ToLower();

        if (resposta == "s")
        {
            _metas.RemoveAt(escolha - 1);
            Console.WriteLine("Meta excluída. Lembre-se de salvar (opção 3) para gravar a mudança no arquivo.");
        }
        else
        {
            Console.WriteLine("Exclusão cancelada.");
        }
    }

    // ---------- Salvar e carregar ----------

    public void SalvarMetas()
    {
        string nomeDoArquivo = LerTexto("Qual é o nome do arquivo para salvar as metas? ");

        using (StreamWriter arquivoSaida = new StreamWriter(nomeDoArquivo))
        {
            // Primeira linha: a pontuação. Depois, uma meta por linha.
            arquivoSaida.WriteLine(_pontuacao);
            foreach (Meta meta in _metas)
            {
                arquivoSaida.WriteLine(meta.ObterRepresentacaoString());
            }
        }

        Console.WriteLine($"Metas salvas em {nomeDoArquivo}.");
    }

    public void CarregarMetas()
    {
        string nomeDoArquivo = LerTexto("Qual é o nome do arquivo para carregar as metas? ");

        if (!File.Exists(nomeDoArquivo))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(nomeDoArquivo);
        _metas.Clear();
        _pontuacao = int.Parse(linhas[0]);

        for (int i = 1; i < linhas.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(linhas[i]))
            {
                continue;
            }

            string[] partes = linhas[i].Split("|");
            string tipo = partes[0];
            string nome = partes[1];
            string descricao = partes[2];
            int pontos = int.Parse(partes[3]);

            switch (tipo)
            {
                case "MetaSimples":
                    _metas.Add(new MetaSimples(nome, descricao, pontos, bool.Parse(partes[4])));
                    break;
                case "MetaEterna":
                    _metas.Add(new MetaEterna(nome, descricao, pontos, int.Parse(partes[4])));
                    break;
                case "MetaChecklist":
                    int bonus = int.Parse(partes[4]);
                    int alvo = int.Parse(partes[5]);
                    int atual = int.Parse(partes[6]);
                    _metas.Add(new MetaChecklist(nome, descricao, pontos, alvo, bonus, atual));
                    break;
                case "MetaNegativa":
                    _metas.Add(new MetaNegativa(nome, descricao, pontos, int.Parse(partes[4])));
                    break;
            }
        }

        Console.WriteLine($"{_metas.Count} meta(s) carregada(s).");
    }

    // ---------- Ajudantes de entrada ----------

    // Lê um texto não vazio. Troca "|" por "/" porque "|" é o separador do arquivo.
    private string LerTexto(string pergunta)
    {
        string texto = "";
        while (string.IsNullOrWhiteSpace(texto))
        {
            Console.Write(pergunta);
            texto = Console.ReadLine() ?? "";
        }
        return texto.Trim().Replace("|", "/");
    }

    // Lê um número inteiro, perguntando de novo se o usuário digitar algo inválido.
    private int LerInteiro(string pergunta)
    {
        while (true)
        {
            Console.Write(pergunta);
            if (int.TryParse(Console.ReadLine(), out int valor) && valor >= 0)
            {
                return valor;
            }
            Console.WriteLine("Digite um número inteiro (0 ou maior).");
        }
    }
}
