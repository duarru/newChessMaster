using tabuleiro;

namespace xadrez
{
      class PosicaoXadrez
      {
            public char Coluna { get; set; }
            public int Linha { get; set; }

            public PosicaoXadrez(char coluna, int linha)
            {
                  Coluna = coluna;
                  Linha = linha;
            }

            /// <summary>Retorna posição de um jogo de xadrez fisico</summary>
            /// <returns></returns>
            public Posicao ToPosicao()
            {
                  return new Posicao(8 - Linha, Coluna - 'a');
            }

            public override string ToString()
            {
                  return "" + Coluna + Linha;
            }
      }
}
