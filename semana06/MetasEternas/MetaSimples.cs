// Meta que é feita UMA vez e fica concluída. Ex.: correr uma maratona.
public class MetaSimples : Meta
{
    private bool _concluida;

    public MetaSimples(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _concluida = false;
    }

    // Construtor usado ao CARREGAR do arquivo (já sabe se estava concluída).
    public MetaSimples(string nome, string descricao, int pontos, bool concluida)
        : base(nome, descricao, pontos)
    {
        _concluida = concluida;
    }

    public override int RegistrarEvento()
    {
        if (_concluida)
        {
            Console.WriteLine("Esta meta já foi concluída. Nenhum ponto a mais.");
            return 0;
        }

        _concluida = true;
        return ObterPontos();
    }

    public override bool EstaConcluida()
    {
        return _concluida;
    }

    public override string ObterRepresentacaoString()
    {
        return $"MetaSimples|{ObterNome()}|{ObterDescricao()}|{ObterPontos()}|{_concluida}";
    }
}
