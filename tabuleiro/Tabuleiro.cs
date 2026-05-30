namespace tabuleiro
{
      class Tabuleiro
      {
            public int Linhas { get; set; }
            public int Colunas { get; set; }
            private Peca[,] Pecas;

            public Tabuleiro(int linhas, int colunas)
            {
                  Linhas = linhas;
                  Colunas = colunas;
                  Pecas = new Peca[linhas, colunas];
            }

            /// <summary>Metodo para ter acesso a matriz [,] de Pecas</summary>
            /// <param name="linha"></param>
            /// <param name="coluna"></param>
            /// <returns>peça na posição linha coluna</returns>
            public Peca Peca(int linha, int coluna)
            {
                  return Pecas[linha, coluna];
            }

            public void ColocarPeca(Peca p, Posicao pos)
            {
                  Pecas[pos.Linha, pos.Coluna] = p;
                  p.Posicao = pos;
            }
      }
}
