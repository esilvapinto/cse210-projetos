// EXTRA (além dos requisitos): meta para abandonar um MAU HÁBITO.
// Cada vez que o usuário registra que caiu no hábito, ele PERDE pontos.
// Ex.: "Rede social antes de dormir" -> perde 50 pontos cada vez.
public class MetaNegativa : Meta
{
    private int _deslizes;

    public MetaNegativa(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _deslizes = 0;
    }

    public MetaNegativa(string nome, string descricao, int pontos, int deslizes)
        : base(nome, descricao, pontos)
    {
        _deslizes = deslizes;
    }

    public override int RegistrarEvento()
    {
        _deslizes++;
        Console.WriteLine("Tudo bem, amanhã é um novo dia. Continue tentando!");
        return -ObterPontos();
    }

    // Um mau hábito nunca fica "concluído": a luta é contínua.
    public override bool EstaConcluida()
    {
        return false;
    }

    // Símbolo diferente para destacar que é um mau hábito.
    public override string ObterMarcador()
    {
        return "[!]";
    }

    public override string ObterDetalhes()
    {
        return $"{base.ObterDetalhes()} -- Mau hábito: -{ObterPontos()} pts por deslize ({_deslizes} deslize(s))";
    }

    public override string ObterRepresentacaoString()
    {
        return $"MetaNegativa|{ObterNome()}|{ObterDescricao()}|{ObterPontos()}|{_deslizes}";
    }
}
