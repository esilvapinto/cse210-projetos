using System;

// =====================================================================
// S06 - Projeto: Programa de Metas Eternas
// Aluno: Elias Pinto
//
// O QUE FIZ PARA SUPERAR OS REQUISITOS:
//
// 1. Níveis e títulos (gamificação): a cada 1000 pontos o usuário sobe
//    de nível e recebe um novo título (de "Aprendiz da Jornada" até
//    "Ninja Unicórnio Eterno"). O menu sempre mostra o nível atual e
//    quantos pontos faltam para o próximo, e o programa faz uma
//    comemoração na tela quando o usuário sobe de nível.
//
// 2. Novo tipo de meta - Meta Negativa (classe MetaNegativa): serve para
//    abandonar maus hábitos. Cada vez que o usuário registra um deslize,
//    ele PERDE pontos. Aparece na lista com o marcador [!] e mostra
//    quantos deslizes já aconteceram (sobrescreve ObterMarcador e
//    ObterDetalhes - mais um exemplo de polimorfismo).
//
// 3. Meta Eterna mostra quantas vezes já foi registrada.
//
// 4. Opção "Excluir meta" no menu: remove uma meta criada por engano
//    (pede confirmação; os pontos já ganhos continuam).
//
// 5. Proteções: meta simples ou checklist já concluída não dá pontos
//    de novo; números digitados errado são pedidos outra vez; o arquivo
//    usa "|" como separador (assim a descrição pode ter vírgulas), e
//    o programa avisa se o arquivo para carregar não existe.
// =====================================================================

class Program
{
    static void Main(string[] args)
    {
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();
        gerenciador.Iniciar();
    }
}
