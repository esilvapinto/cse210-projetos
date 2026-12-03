// Meta que precisa ser feita X vezes. Cada vez dá pontos;
// ao atingir o total, ganha um BÔNUS. Ex.: ir ao templo 10 vezes.
public class MetaChecklist : Meta
{
    private int _quantidadeAtual;
    private int _quantidadeAlvo;
    private int _bonus;

    public MetaChecklist(string nome, string descricao, int pontos, int quantidadeAlvo, int bonus)
        : base(nome, descricao, pontos)
    {
        _quantidadeAtual = 0;
        _quantidadeAlvo = quantidadeAlvo;
        _bonus = bonus;
    }

    public MetaChecklist(string nome, string descricao, int pontos, int quantidadeAlvo, int bonus, int quantidadeAtual)
        : base(nome, descricao, pontos)
    {
        _quantidadeAtual = quantidadeAtual;
        _quantidadeAlvo = quantidadeAlvo;
        _bonus = bonus;
    }

    public override int RegistrarEvento()
    {
        if (EstaConcluida())
        {
            Console.WriteLine("Esta meta já foi concluída. Nenhum ponto a mais.");
            return 0;
        }

        _quantidadeAtual++;
        int ganhos = ObterPontos();

        if (EstaConcluida())
        {
            Console.WriteLine($"*** BÔNUS! Você completou a meta e ganhou mais {_bonus} pontos! ***");
            ganhos += _bonus;
        }

        return ganhos;
    }

    public override bool EstaConcluida()
    {
        return _quantidadeAtual >= _quantidadeAlvo;
    }

    public override string ObterDetalhes()
    {
        return $"{base.ObterDetalhes()} -- Concluída {_quantidadeAtual}/{_quantidadeAlvo} vezes";
    }

    public override string ObterRepresentacaoString()
    {
        return $"MetaChecklist|{ObterNome()}|{ObterDescricao()}|{ObterPontos()}|{_bonus}|{_quantidadeAlvo}|{_quantidadeAtual}";
    }
}
