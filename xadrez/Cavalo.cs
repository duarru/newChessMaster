using tabuleiro;

namespace xadrez
{
      class Cavalo : Peca
      {
            public Cavalo(Tabuleiro tab, Cor cor) : base(tab, cor)
            {
                  Nome = "Cavalo";
            }

            /// <summary>Pode mover a peça</summary>
            /// <param name="pos"></param>
            /// <returns>se posição vazia ou peça de cor oposta(captura)</returns>
            protected override bool PodeMover(Posicao pos)
            {
                  Peca p = Tab.Peca(pos);
                  return p == null || p.Cor != Cor;
            }

            public override string ToString()
            {
                  if (Cor == Cor.Preta)
                  {
                        return " \u265e ";
                  }
                  return " \u2658 ";
            }
            /// <summary> Movimentos do cavalo</summary>
            /// <returns>matriz dos movimentos possiveis do cavalo</returns>
            public override bool[,] MovimentosPossiveis()
            {
                  bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];

                  Posicao pos = new Posicao(0, 0);

                  //Norte ⬆️ duas casas e Leste ➡️ uma casa
                  pos.DefinirValores(Posicao.Linha-2, Posicao.Coluna + 1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Norte ⬆️ uma casa e Leste ➡️ duas casa
                  pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna + 2);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Leste ➡️ duas casas e Sul ⬇️ uma casa
                  pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna + 2);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Sul ⬇️ duas casa e  Leste ➡️ uma casa
                  pos.DefinirValores(Posicao.Linha + 2, Posicao.Coluna + 1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Sul ⬇️ duas casa e  Oeste ⬅️ uma casa
                  pos.DefinirValores(Posicao.Linha + 2, Posicao.Coluna -1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Sul ⬇️ uma casa e  Oeste ⬅️ duas casa
                  pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna - 2);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Norte ⬆️ uma casa e  Oeste ⬅️ duas casa
                  pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna - 2);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Norte ⬆️ duas casas e  Oeste ⬅️ uma casa
                  pos.DefinirValores(Posicao.Linha - 2, Posicao.Coluna - 1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  return mat;
            }


      }
}
