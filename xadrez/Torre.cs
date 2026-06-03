using tabuleiro;

namespace xadrez
{
      class Torre : Peca
      {
            public Torre(Tabuleiro tab, Cor cor) : base(tab, cor)
            {
                  Nome = "Torre";
            }

            /// <summary>Recebe a posição retorna verdadeiro se nulo ou a cor da peça diferente</summary>
            /// <param name="pos"></param>
            /// <returns></returns>
            protected override bool PodeMover(Posicao pos)
            {
                  Peca p = Tab.Peca(pos);
                  return p == null || p.Cor != Cor;
            }

            public override string ToString()
            {
                  if (Cor == Cor.Branca)
                  {
                        return " \u2656 ";
                  }
                  return " \u265c ";
            }

            /// <summary>Movimento especifico da torre</summary>
            /// <returns></returns>
            public override bool[,] MovimentosPossiveis()
            {
                  bool[,] mat = new bool[Tab.Linhas, Tab.Colunas];

                  Posicao pos = new Posicao(0, 0);

                  //acima
                  pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.Linha = pos.Linha - 1;
                  }

                  //abaixo
                  pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.Linha = pos.Linha + 1;
                  }

                  //direita
                  pos.DefinirValores(Posicao.Linha, Posicao.Coluna + 1);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.Coluna = pos.Coluna + 1;
                  }

                  //esquerda
                  pos.DefinirValores(Posicao.Linha, Posicao.Coluna - 1);
                  while (Tab.PosicaoValida(pos) && PodeMover(pos))
                  {
                        mat[pos.Linha, pos.Coluna] = true;
                        if (Tab.Peca(pos) != null && Tab.Peca(pos).Cor != Cor)
                        {
                              break;
                        }
                        pos.Coluna = pos.Coluna - 1;
                  }


                  return mat;
            }
      }
}
