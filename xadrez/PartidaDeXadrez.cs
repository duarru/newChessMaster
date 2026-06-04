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
            public HashSet<Peca> Pecas { get; set; }
            public HashSet<Peca> Capturadas { get; set; }
            public PartidaDeXadrez()
            {
                  Tab = new Tabuleiro(8, 8);
                  Turno = 1;
                  JogadorAtual = Cor.Branca;
                  Terminada = false;
                  Pecas = new HashSet<Peca>();
                  Capturadas = new HashSet<Peca>();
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
                  if (pecaCapturada != null)
                  {
                        Capturadas.Add(pecaCapturada);
                  }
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
                  if (JogadorAtual == Cor.Preta)
                  {
                        JogadorAtual = Cor.Branca;
                  }
                  else
                  {
                        JogadorAtual = Cor.Preta;
                  }
            }

            /// <summary>Valida a posição da peça</summary>
            /// <param name="pos"></param>
            /// <exception cref="TabuleiroException">mensagem de exceção</exception>
            public void ValidarPosicaoDeOrigem(Posicao pos)
            {
                  if (Tab.Peca(pos) == null)
                  {
                        throw new TabuleiroException("Não existe peça na posição de origem escolhida");
                  }
                  if (JogadorAtual != Tab.Peca(pos).Cor)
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

            /// <summary>Captura e separa determinada cor no conjunto</summary>
            /// <param name="cor"></param>
            /// <returns></returns>
            public HashSet<Peca> PecasCapturadas(Cor cor)
            {
                  HashSet<Peca> aux = new HashSet<Peca>();
                  foreach (Peca x in Capturadas)
                  {
                        if (x.Cor == cor)
                        {
                              aux.Add(x);
                        }
                  }
                  return aux;
            }

            /// <summary>Separa por cor as peças de peças capturadas</summary>
            /// <param name="cor"></param>
            /// <returns></returns>
            public HashSet<Peca> PecasEmJogo(Cor cor)
            {
                  HashSet<Peca> aux = new HashSet<Peca>();
                  foreach (Peca x in Pecas)
                  {
                        if (x.Cor == cor)
                        {
                              aux.Add(x);
                        }
                  }
                  aux.ExceptWith(PecasCapturadas(cor));
                  return aux;
            }

            public void ColocarNovaPeca(char coluna, int linha, Peca peca)
            {
                  Tab.ColocarPeca(peca, new PosicaoXadrez(coluna, linha).ToPosicao());
                  Pecas.Add(peca);
            }



            /// <summary>Peças iniciais no tabuleiro</summary>
            private void ColocarPecas()
            {
                  ColocarNovaPeca('c', 1, new Torre(Tab, Cor.Branca));
                  ColocarNovaPeca('c', 2, new Torre(Tab, Cor.Branca));
                  ColocarNovaPeca('d', 2, new Torre(Tab, Cor.Branca));
                  ColocarNovaPeca('d', 1, new Rei(Tab, Cor.Branca));
                  ColocarNovaPeca('e', 2, new Torre(Tab, Cor.Branca));
                  ColocarNovaPeca('e', 1, new Torre(Tab, Cor.Branca));

                  ColocarNovaPeca('c', 8, new Torre(Tab, Cor.Preta));
                  ColocarNovaPeca('c', 7,new Torre(Tab, Cor.Preta));
                  ColocarNovaPeca('d', 7, new Torre(Tab,Cor.Preta ));
                  ColocarNovaPeca('d', 8, new Rei(Tab, Cor.Preta));
                  ColocarNovaPeca('e', 7, new Torre(Tab, Cor.Preta));
                  ColocarNovaPeca('e', 8, new Torre(Tab, Cor.Preta));
            }
      }
}
