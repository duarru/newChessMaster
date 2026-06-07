using tabuleiro;

namespace xadrez
{
      class Peao : Peca
      {
            public Peao(Tabuleiro tab, Cor cor) : base(tab, cor)
            {
                  Nome = "Peão";
            }

            /// <summary>Pode mover a peça se quadrante inimigo não nulo</summary>
            /// <param name="pos"></param>
            /// <returns>se posição vazia ou peça de cor oposta(captura)</returns>
            protected override bool PodeMover(Posicao pos)
            {
                  Peca p = Tab.Peca(pos);
                  return p != null && p.Cor != Cor;
            }

            private bool CaminhoLivre(Posicao pos)
            {
                  return Tab.Peca(pos) == null;
            }

            public override string ToString()
            {
                  if (Cor == Cor.Preta)
                  {
                        return " \u265f ";
                  }
                  return " \u2659 ";
            }

            /// <summary>Movimentos do peão</summary>
            /// <returns>matriz dos movimento possiveis do peão</returns>
            public override bool[,] MovimentosPossiveis()
            {
                  bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];

                  Posicao pos = new Posicao(0, 0);

                  if (Cor == Cor.Branca)
                  {
                        //Norte ⬆️ uma casa
                        pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna);
                        if (Tab.PosicaoValida(pos) && CaminhoLivre(pos))
                        {
                              mat[pos.Linha, pos.Coluna] = true;
                        }

                        //Norte ⬆️ duas casas
                        pos.DefinirValores(Posicao.Linha - 2, Posicao.Coluna);
                        if (Tab.PosicaoValida(pos) && CaminhoLivre(pos) && QtdMovimentos == 0)
                        {
                              mat[pos.Linha, pos.Coluna] = true;
                        }

                        //Nordeste ↗️ uma casa, movimento de captura
                        pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna -1);
                        if (Tab.PosicaoValida(pos) && PodeMover(pos))
                        {
                              mat[pos.Linha, pos.Coluna] = true;
                        }

                        //Noroeste ↖️ uma casa, movimento de captura
                        pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna + 1);
                        if (Tab.PosicaoValida(pos) && PodeMover(pos))
                        {
                              mat[pos.Linha, pos.Coluna] = true;
                        }
                  }
                  else
                  {
                        //Sul ⬇️ uma casa
                        pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna);
                        if (Tab.PosicaoValida(pos) && CaminhoLivre(pos))
                        {
                              mat[pos.Linha, pos.Coluna] = true;
                        }

                        //Sul ⬇️ duas casas
                        pos.DefinirValores(Posicao.Linha + 2, Posicao.Coluna);
                        if (Tab.PosicaoValida(pos) && CaminhoLivre(pos) && QtdMovimentos == 0)
                        {
                              mat[pos.Linha, pos.Coluna] = true;
                        }

                        //Sudeste ↘️ uma casa, movimento de captura
                        pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna + 1);
                        if (Tab.PosicaoValida(pos) && PodeMover(pos))
                        {
                              mat[pos.Linha, pos.Coluna] = true;
                        }

                        //Sudoeste ↙️ uma casa, movimento de captura
                        pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna - 1);
                        if (Tab.PosicaoValida(pos) && PodeMover(pos))
                        {
                              mat[pos.Linha, pos.Coluna] = true;
                        }
                  }

                  return mat;
            }


      }
}
