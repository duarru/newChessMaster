using tabuleiro;

namespace tabuleiro
{
      class Peca
      {
            public Posicao Posicao { get; set; }

            /// <summary>
            /// protected da acesso para essa classe e as sub classes dela.
            /// </summary>
            public Cor Cor { get; protected set; } 
            public int QtdMovimentos { get; protected set; }
            public Tabuleiro Tabuleiro { get; protected set; }

            public Peca(Posicao posicao, Tabuleiro tabuleiro, Cor cor)
            {
                  Posicao = posicao;
                  Tabuleiro = tabuleiro;
                  Cor = cor;
                  QtdMovimentos = 0;
            }
      }
}
