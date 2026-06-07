using tabuleiro;
namespace xadrez
{
      class Rei : Peca
      {
            public Rei(Tabuleiro tab, Cor cor) : base(tab, cor)
            {
                  Nome = "Rei";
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
                        return " \u265a ";
                  }
                  return " \u2654 ";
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

                  return mat;
            }
      }
}
