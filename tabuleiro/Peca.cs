namespace tabuleiro
{
      abstract class Peca
      {
            public Posicao Posicao { get; set; }
            /// <summary>
            /// protected da acesso para essa classe e as sub classes dela.
            /// </summary>
            public string Nome { get;  protected set; }
            public Cor Cor { get; protected set; }
            public int QtdMovimentos { get; protected set; }
            public Tabuleiro Tab { get; protected set; }
           
            public Peca(Tabuleiro tab, Cor cor)
            {
                  Posicao = null;
                  Tab = tab;
                  Cor = cor;
                  QtdMovimentos = 0;
            }

            /// <summary>Incrementa quantidade no movimento</summary>
            public void IncrementarQtdMovimentos()
            {
                  QtdMovimentos++;
            }

            /// <summary>Decrementa quantidade no movimento</summary>
            public void DecrementarQtdMovimentos()
            {
                  QtdMovimentos--;
            }

            /// <summary>Existe movimento possiveis</summary>
            /// <returns>true ou false</returns>
            public bool ExiteMovimentosPossiveis()
            {
                  bool[,] mat = MovimentosPossiveis();
                  for (int i = 0; i < Tab.Linhas; i++)
                  {
                        for (int j = 0; j < Tab.Colunas; j++)
                        {
                              if (mat[i, j])
                              {
                                    return true;
                              }
                        }
                  }
                  return false;
            }

            /// <summary>Pode mover para determinado ponto</summary>
            /// <param name="pos"></param>
            /// <returns></returns>
            public bool MovimentoPossivel(Posicao pos)
            {
                  return MovimentosPossiveis()[pos.Linha, pos.Coluna];
            }
            /// <summary>
            /// Identifica a movimentação de cada peça, onde pode 
            /// </summary>
            /// <returns></returns>            
            
            protected abstract bool PodeMover(Posicao pos);
            public abstract bool[,] MovimentosPossiveis();
      }
}
