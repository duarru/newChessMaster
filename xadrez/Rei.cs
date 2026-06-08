using tabuleiro;
namespace xadrez
{
      class Rei : Peca
      {
            private PartidaDeXadrez Partida { get; set; }

            public Rei(Tabuleiro tab, Cor cor, PartidaDeXadrez partida) : base(tab, cor)
            {
                  Nome = "Rei";
                  Partida = partida;
            }

            /// <summary>Habilita movimento especial Roque</summary>
            /// <param name="pos"></param>
            /// <returns>Posição se a casa for nulo, se a peça for uma Torre de mesma cor e não foi mexida</returns>
            private bool Roque(Posicao pos)
            {
                  Peca p = Tab.Peca(pos);
                  return p != null && p is Torre && p.Cor == Cor && p.QtdMovimentos == 0;
            }

            /// <summary>Movimento especial roque lado rei</summary>
            /// <param name="mat"></param>
            /// <returns>matriz posição</returns>
            private bool[,] RoqueLadoRei(bool[,] mat)
            {
                  if (QtdMovimentos == 0 && !Partida.Xeque)
                  {
                        Posicao origemTorreParaRei = new Posicao(Posicao.Linha, Posicao.Coluna + 3);
                        if (Roque(origemTorreParaRei))
                        {
                              Posicao destinoTorreParaRei = new Posicao(Posicao.Linha, Posicao.Coluna + 1);
                              Posicao destinoReiParaTorre = new Posicao(Posicao.Linha, Posicao.Coluna + 2);
                              if (Tab.Peca(destinoTorreParaRei) == null && Tab.Peca(destinoReiParaTorre) == null)
                              {
                                    mat[Posicao.Linha, Posicao.Coluna + 2] = true;
                              }
                        }
                  }
                  return mat;
            }

            /// <summary>Movimento especial roque lado rainha</summary>
            /// <param name="mat"></param>
            /// <returns>matriz posição</returns>
            private bool[,] RoqueLadoRainha(bool[,] mat)
            {
                  if (QtdMovimentos == 0 && !Partida.Xeque)
                  {
                        Posicao origemTorreParaRei = new Posicao(Posicao.Linha, Posicao.Coluna - 4);
                        if (Roque(origemTorreParaRei))
                        {
                              Posicao destinoTorreParaRei = new Posicao(Posicao.Linha, Posicao.Coluna - 1);
                              Posicao destinoReiParaTorre1 = new Posicao(Posicao.Linha, Posicao.Coluna - 2);
                              Posicao destinoReiParaTorre2 = new Posicao(Posicao.Linha, Posicao.Coluna - 3);

                              if (Tab.Peca(destinoTorreParaRei) == null && Tab.Peca(destinoReiParaTorre1) == null && Tab.Peca(destinoReiParaTorre2) == null)
                              {
                                    mat[Posicao.Linha, Posicao.Coluna - 2] = true;
                              }
                        }
                  }
                  return mat;
            }

            public override string ToString()
            {
                  if (Cor == Cor.Preta)
                  {
                        return " \u265a ";
                  }
                  return " \u2654 ";
            }
            
            /// <summary>Pode mover a peça</summary>
            /// <param name="pos"></param>
            /// <returns>se posição vazia ou peça de cor oposta(captura)</returns>
            protected override bool PodeMover(Posicao pos)
            {
                  Peca p = Tab.Peca(pos);
                  return p == null || p.Cor != Cor;
            }
           
            /// <summary> Movimentos do Rei</summary>
            /// <returns>matriz dos movimentos possiveis do rei</returns>
            public override bool[,] MovimentosPossiveis()
            {

                  bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];

                  Posicao pos = new Posicao(0, 0);

                  //Norte ⬆️
                  pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Nordeste ↗
                  pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna + 1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Leste ➡️
                  pos.DefinirValores(Posicao.Linha, Posicao.Coluna + 1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Sudeste ↘ 
                  pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna + 1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Sul ⬇️
                  pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Sudoeste ↙️
                  pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna - 1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }
                  //Oeste ⬅️
                  pos.DefinirValores(Posicao.Linha, Posicao.Coluna - 1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  //Noroest ↖
                  pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna - 1);
                  if (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                  }

                  RoqueLadoRei(mat); //"♔⬜⬛♖  ➡️  ⬛♖♔⬜"
                  RoqueLadoRainha(mat);//"♖⬛⬜⬛♔ ➡️ ⬜⬛♔♖⬜"
                  return mat;
            }
      }
}
