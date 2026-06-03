using exceptions;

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

            /// <summary>Sobrecarga Peca</summary>
            /// <param name="pos"></param>
            /// <returns>peça na posição linha coluna</returns>
            public Peca Peca(Posicao pos)
            {
                  return Pecas[pos.Linha, pos.Coluna];
            }

            /// <summary>Coloca a peça no tabuleiro</summary>
            /// <param name="p">peça</param>
            /// <param name="pos">posição</param>
            public void ColocarPeca(Peca p, Posicao pos)
            {
                  if (existePeca(pos))
                  {
                        throw new TabuleiroException("Já existe uma peça nessa posição");
                  }
                  Pecas[pos.Linha, pos.Coluna] = p;
                  p.Posicao = pos;
            }

            /// <summary>Retira peça do tabuleiro</summary>
            /// <param name="pos"></param>
            /// <returns>null</returns>
            public Peca RetirarPeca(Posicao pos)
            {
                  if (Peca(pos) == null)
                  {
                        return null;
                  }
                  Peca aux = Peca(pos);
                  aux.Posicao = null;
                  Pecas[pos.Linha, pos.Coluna] = null;
                  return aux;
            }

            /// <summary>Existe uma peça em determinada posição</summary>
            /// <param name="pos"></param>
            /// <returns></returns>
            public bool existePeca(Posicao pos)
            {
                  ValidarPosicao(pos);
                  return Peca(pos) != null;
            }

            /// <summary>Posição verdadeira ou falsa</summary>
            /// <param name="pos"></param>
            /// <returns>verdadeiro ou falso</returns>
            public bool PosicaoValida(Posicao pos)
            {
                  if (pos.Linha < 0 || pos.Linha >= Linhas || pos.Coluna < 0 || pos.Coluna >= Colunas)
                  {
                        return false;
                  }
                  return true;
            }

            /// <summary>Mensagem de exceção</summary>
            /// <param name="pos"></param>
            /// <exception cref="TabuleiroException">mensagem</exception>
            public void ValidarPosicao(Posicao pos)
            {
                  if (!PosicaoValida(pos))
                  {
                        throw new TabuleiroException("Posição inválida!");
                  }
            }
      }
}
