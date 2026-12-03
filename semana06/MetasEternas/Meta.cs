// Classe BASE (abstrata): guarda o que é comum a TODAS as metas.
// "abstract" significa que ninguém cria uma Meta "pura";
// só criamos as filhas (MetaSimples, MetaEterna, MetaChecklist, MetaNegativa).
public abstract class Meta
{
    // Privadas: só a própria classe Meta enxerga diretamente (encapsulamento).
    private string _nomeCurto;
    private string _descricao;
    private int _pontos;

    public Meta(string nome, string descricao, int pontos)
    {
        _nomeCurto = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    // Métodos públicos para LER os atributos privados.
    public string ObterNome()
    {
        return _nomeCurto;
    }

    public string ObterDescricao()
    {
        return _descricao;
    }

    public int ObterPontos()
    {
        return _pontos;
    }

    // Cada tipo de meta registra de um jeito diferente (polimorfismo).
    // Devolve quantos pontos o usuário ganhou (ou perdeu, se negativo).
    public abstract int RegistrarEvento();

    // Cada tipo decide se está concluída ou não.
    public abstract bool EstaConcluida();

    // Linha usada para salvar a meta no arquivo de texto.
    public abstract string ObterRepresentacaoString();

    // Caixinha mostrada na lista: [ ] ou [X].
    // "virtual" permite que uma filha troque o símbolo (a MetaNegativa usa [!]).
    public virtual string ObterMarcador()
    {
        return EstaConcluida() ? "[X]" : "[ ]";
    }

    // Texto mostrado na lista de metas. As filhas podem acrescentar detalhes.
    public virtual string ObterDetalhes()
    {
        return $"{ObterMarcador()} {_nomeCurto} ({_descricao})";
    }
}
