using tabuleiro;

namespace xadrez
{
      class Rainha : Peca
      {
            public Rainha(Tabuleiro tab, Cor cor) : base(tab, cor)
            {
                  Nome = "Rainha";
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
                        return " \u265B ";
                  }
                  return " \u2655 ";
            }

            /// <summary>Movimentos da rainha</summary>
            /// <returns>matriz dos movimento possiveis da rainha</returns>
            public override bool[,] MovimentosPossiveis()
            {
                  bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];
                  Posicao pos = new Posicao(0, 0);

                  //Norte ⬆️
                  pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.DefinirValores(pos.Linha - 1, pos.Coluna);
                  }

                  //Nordeste ↗
                  pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna + 1);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.DefinirValores(pos.Linha - 1, pos.Coluna + 1);
                  }

                  //Leste ➡️
                  pos.DefinirValores(Posicao.Linha, Posicao.Coluna + 1);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.DefinirValores(pos.Linha, pos.Coluna + 1);
                  }

                  //Sudeste ↘ 
                  pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna + 1);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.DefinirValores(pos.Linha + 1, pos.Coluna + 1);
                  }

                  //Sul ⬇️
                  pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.DefinirValores(pos.Linha + 1, pos.Coluna);
                  }

                  //Sudoeste ↙️
                  pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna - 1);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.DefinirValores(pos.Linha + 1, pos.Coluna - 1);
                  }

                  //Oeste ⬅️
                  pos.DefinirValores(Posicao.Linha, Posicao.Coluna - 1);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.DefinirValores(pos.Linha, pos.Coluna - 1);
                  }

                  //Noroest ↖
                  pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna - 1);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.DefinirValores(pos.Linha - 1, pos.Coluna - 1);
                  }
                  return mat;
            }
      }
}