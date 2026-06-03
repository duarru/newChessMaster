using exceptions;
using tabuleiro;
namespace xadrez
{
      class PartidaDeXadrez
      {
            public Tabuleiro Tab { get; private set; }
            public int Turno { get; private set; }
            public Cor JogadorAtual { get; private set; }
            public bool Terminada { get; private set; }

            public PartidaDeXadrez()
            {
                  Tab = new Tabuleiro(8, 8);
                  Turno = 1;
                  JogadorAtual = Cor.Branca;
                  Terminada = false;
                  ColocarPecas();
            }

            /// <summary>Retira a peça de sua posição de origem e coloca no destino</summary>
            /// <param name="origem"></param>
            /// <param name="destino"></param>
            public void ExecutarMovimento(Posicao origem, Posicao destino)
            {
                  Peca p = Tab.RetirarPeca(origem);
                  p.IncrementarQtdMovimentos();
                  Peca pecaCapturada = Tab.RetirarPeca(destino);
                  Tab.ColocarPeca(p, destino);
            }

            /// <summary>Executa o movimento acrescenta turno e muda o jogador</summary>
            /// <param name="origem"></param>
            /// <param name="destino"></param>
            public void RealizaJogada(Posicao origem, Posicao destino)
            {
                  ExecutarMovimento(origem, destino);
                  Turno++;
                  MudarJogador();
            }

            /// <summary>Verifica vez do jogador</summary>
            public void MudarJogador()
            {
                  if(JogadorAtual == Cor.Branca)
                  {
                        JogadorAtual = Cor.Preta;
                  }
                  else
                  {
                        JogadorAtual = Cor.Branca;
                  }
            }

            /// <summary>Valida a posição da peça</summary>
            /// <param name="pos"></param>
            /// <exception cref="TabuleiroException">mensagem de exceção</exception>
            public void ValidarPosicaoDeOrigem(Posicao pos)
            {
                  if(Tab.Peca(pos) == null)
                  {
                        throw new TabuleiroException("Não existe peça na posição de origem escolhida");
                  }
                  if(JogadorAtual != Tab.Peca(pos).Cor)
                  {
                        throw new TabuleiroException("A peça de origem escolhida não é sua!");
                  }
                  if (!Tab.Peca(pos).ExiteMovimentosPossiveis())
                  {
                        throw new TabuleiroException("Não há movimentos possíveis para a peça de origem escolhida");
                  }
            }

            /// <summary>Verifica posição de destino inválida</summary>
            /// <param name="origem"></param>
            /// <param name="destino"></param>
            /// <exception cref="TabuleiroException">mensagem de exceção de destino inválido</exception>
            public void ValidarPosicaoDeDestino(Posicao origem, Posicao destino)
            {
                  if (!Tab.Peca(origem).PodeMoverPara(destino))
                  {
                        throw new TabuleiroException("Posição de destino inválida");
                  }
            }

            /// <summary>Peças iniciais no tabuleiro</summary>
            private void ColocarPecas()
            {
                  Tab.ColocarPeca(new Torre(Tab, Cor.Branca), new PosicaoXadrez('c', 1).ToPosicao());
                  Tab.ColocarPeca(new Torre(Tab, Cor.Branca), new PosicaoXadrez('c', 2).ToPosicao());
                  Tab.ColocarPeca(new Torre(Tab, Cor.Branca), new PosicaoXadrez('d', 2).ToPosicao());
                  Tab.ColocarPeca(new Rei(Tab, Cor.Branca), new PosicaoXadrez('d', 1).ToPosicao());
                  Tab.ColocarPeca(new Torre(Tab, Cor.Branca), new PosicaoXadrez('e', 2).ToPosicao());
                  Tab.ColocarPeca(new Torre(Tab, Cor.Branca), new PosicaoXadrez('e', 1).ToPosicao());

                  Tab.ColocarPeca(new Torre(Tab, Cor.Preta), new PosicaoXadrez('c', 8).ToPosicao());
                  Tab.ColocarPeca(new Torre(Tab, Cor.Preta), new PosicaoXadrez('c', 7).ToPosicao());
                  Tab.ColocarPeca(new Torre(Tab, Cor.Preta), new PosicaoXadrez('d', 7).ToPosicao());
                  Tab.ColocarPeca(new Rei(Tab, Cor.Preta), new PosicaoXadrez('d', 8).ToPosicao());
                  Tab.ColocarPeca(new Torre(Tab, Cor.Preta), new PosicaoXadrez('e', 7).ToPosicao());
                  Tab.ColocarPeca(new Torre(Tab, Cor.Preta), new PosicaoXadrez('e', 8).ToPosicao());
            }
      }
}
