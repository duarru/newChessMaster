namespace tabuleiro
{
      abstract class Peca
      {
            public Posicao Posicao { get; set; }

            /// <summary>
            /// protected da acesso para essa classe e as sub classes dela.
            /// </summary>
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

            public abstract bool[,] MovimentosPossiveis();
      }
}
