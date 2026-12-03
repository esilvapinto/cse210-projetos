// Meta que NUNCA termina. Cada registro dá pontos. Ex.: ler as escrituras.
public class MetaEterna : Meta
{
    // Extra: conta quantas vezes a meta já foi registrada.
    private int _vezesRegistrada;

    public MetaEterna(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _vezesRegistrada = 0;
    }

    public MetaEterna(string nome, string descricao, int pontos, int vezesRegistrada)
        : base(nome, descricao, pontos)
    {
        _vezesRegistrada = vezesRegistrada;
    }

    public override int RegistrarEvento()
    {
        _vezesRegistrada++;
        return ObterPontos();
    }

    // Nunca fica concluída.
    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterDetalhes()
    {
        return $"{base.ObterDetalhes()} -- Registrada {_vezesRegistrada} vez(es)";
    }

    public override string ObterRepresentacaoString()
    {
        return $"MetaEterna|{ObterNome()}|{ObterDescricao()}|{ObterPontos()}|{_vezesRegistrada}";
    }
}
