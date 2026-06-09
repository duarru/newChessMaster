using exceptions;
using System.Threading.Channels;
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
            public bool Xeque { get; private set; }
            public Peca VulneravelEnPassant { get; protected set; }

            public PartidaDeXadrez()
            {
                  Tab = new Tabuleiro(8, 8);
                  Turno = 1;
                  JogadorAtual = Cor.Branca;
                  Terminada = false;
                  Xeque = false;
                  VulneravelEnPassant = null;
                  Pecas = new HashSet<Peca>();
                  Capturadas = new HashSet<Peca>();
                  ColocarPecas();
            }

            /// <summary>Retira a peça de sua posição de origem e coloca no destino</summary>
            /// <param name="origem"></param>
            /// <param name="destino"></param>
            public Peca ExecutarMovimento(Posicao origem, Posicao destino)
            {
                  Peca p = Tab.RetirarPeca(origem);
                  p.IncrementarQtdMovimentos();
                  Peca pecaCapturada = Tab.RetirarPeca(destino);
                  Tab.ColocarPeca(p, destino);
                  if (pecaCapturada != null)
                  {
                        Capturadas.Add(pecaCapturada);
                  }

                  //#jogada especial roque do rei (lado rei)
                  if (p is Rei && destino.Coluna == origem.Coluna + 2)
                  {
                        Posicao origemTorreParaRei = new Posicao(origem.Linha, origem.Coluna + 3);
                        Posicao destinoTorreParaRei = new Posicao(origem.Linha, origem.Coluna + 1);
                        Peca torre = Tab.RetirarPeca(origemTorreParaRei);
                        torre.IncrementarQtdMovimentos();
                        Tab.ColocarPeca(torre, destinoTorreParaRei);
                  }

                  //#jogada especial roque do rei (lado rainha)
                  if (p is Rei && destino.Coluna == origem.Coluna - 2)
                  {
                        Posicao origemTorreParaRei = new Posicao(origem.Linha, origem.Coluna - 4);
                        Posicao destinoTorreParaRei = new Posicao(origem.Linha, origem.Coluna - 1);
                        Peca torre = Tab.RetirarPeca(origemTorreParaRei);
                        torre.IncrementarQtdMovimentos();
                        Tab.ColocarPeca(torre, destinoTorreParaRei);
                  }

                  //#jogada especial peao en passant

                  if (p is Peao)
                  {
                        if (origem.Coluna != destino.Coluna && pecaCapturada == null)
                        {
                              Posicao posP;
                              if (p.Cor == Cor.Branca)
                              {
                                    posP = new Posicao(destino.Linha + 1, destino.Coluna);
                              }
                              else
                              {
                                    posP = new Posicao(destino.Linha - 1, destino.Coluna);
                              }
                              pecaCapturada = Tab.RetirarPeca(posP);
                              Capturadas.Add(pecaCapturada);
                        }
                  }
                  return pecaCapturada;
            }

            /// <summary>
            /// Recoloca a peça em sua posicao de origem quando seu Rei está em Xeque
            /// </summary>
            /// <param name="origem"></param>
            /// <param name="destino"></param>
            /// <param name="pecaCapturada">retorna para sua origem</param>
            public void DesfazMovimento(Posicao origem, Posicao destino, Peca pecaCapturada)
            {
                  Peca p = Tab.RetirarPeca(destino);
                  p.DecrementarQtdMovimentos();
                  if (pecaCapturada != null)
                  {
                        Tab.ColocarPeca(pecaCapturada, destino);
                        Capturadas.Remove(pecaCapturada);
                  }

                  //#desfaz jogada especial roque do rei (lado rei)
                  if (p is Rei && destino.Coluna == origem.Coluna + 2)
                  {
                        Posicao origemTorreParaRei = new Posicao(origem.Linha, origem.Coluna + 3);
                        Posicao destinoTorreParaRei = new Posicao(origem.Linha, origem.Coluna + 1);
                        Peca torre = Tab.RetirarPeca(destinoTorreParaRei);
                        torre.DecrementarQtdMovimentos();
                        Tab.ColocarPeca(torre, origemTorreParaRei);
                  }

                  //#desfaz jogada especial roque do rei (lado rainha)
                  if (p is Rei && destino.Coluna == origem.Coluna + 4)
                  {
                        Posicao origemTorreParaRei = new Posicao(origem.Linha, origem.Coluna + 4);
                        Posicao destinoTorreParaRei = new Posicao(origem.Linha, origem.Coluna + 1);
                        Peca torre = Tab.RetirarPeca(destinoTorreParaRei);
                        torre.DecrementarQtdMovimentos();
                        Tab.ColocarPeca(torre, origemTorreParaRei);
                  }

                  //#desfaz jogada especia peao en passant
                  if (p is Peao)
                  {
                        if (origem.Coluna != destino.Coluna && pecaCapturada == VulneravelEnPassant)
                        {
                              Peca peao = Tab.RetirarPeca(destino);
                              Posicao posP;
                              if (peao.Cor == Cor.Branca)
                              {
                                    posP = new Posicao(3, destino.Coluna);
                              }
                              else
                              {
                                    posP = new Posicao(4, destino.Coluna);
                              }
                              Tab.ColocarPeca(peao, posP);
                        }
                  }


                  Tab.ColocarPeca(p, origem);
            }

            /// <summary>Executa o movimento acrescenta turno e muda o jogador</summary>
            /// <param name="origem"></param>
            /// <param name="destino"></param>
            public void RealizaJogada(Posicao origem, Posicao destino)
            {
                  Peca pecaCapturada = ExecutarMovimento(origem, destino);

                  if (EstaEmXeque(JogadorAtual))
                  {
                        DesfazMovimento(origem, destino, pecaCapturada);
                        throw new TabuleiroException("Você não pode se colocar em Xeque!");
                  }

                  Peca p = Tab.Peca(destino);

                  //# jogada especial peão promoção
                  if (p is Peao)
                  {
                        if (p.Cor == Cor.Branca && destino.Linha == 0 || p.Cor == Cor.Preta && destino.Linha == 7)
                        {
                              p = Tab.RetirarPeca(destino);
                              Pecas.Remove(p);
                              
                              Peca[] promocao = new Peca[4];
                              promocao[0] = new Bispo(Tab, p.Cor);
                              promocao[1] = new Cavalo(Tab, p.Cor);
                              promocao[2] = new Torre(Tab, p.Cor);
                              promocao[3] = new Rainha(Tab, p.Cor);

                              string[] opcoes = p.Cor == Cor.Branca ? new string[] {
                                    "\u2657 Bispo",
                                    "\u2658 Cavalo",
                                    "\u2656 Torre",
                                    "\u2655 Rainha"
                                } : new string[] {
                                    "\u265d Bispo",
                                    "\u265e Cavalo",
                                    "\u265c Torre",
                                    "\u265b Rainha"
                                };
                             
                              int selecionado = 0;
                              ConsoleKey tecla;

                              do
                              {
                                    Console.Clear();
                                    Console.WriteLine("\u26E8 Seu peão foi promovido \u26E8");

                                    for (int i = 0; i < opcoes.Length; i++)
                                    {
                                          if (i == selecionado)
                                          {
                                                Console.ForegroundColor = ConsoleColor.DarkGreen;
                                                Console.BackgroundColor = ConsoleColor.White;
                                                Console.WriteLine($" ► {opcoes[i]} ");
                                                Console.ResetColor();
                                          }
                                          else
                                          {
                                                Console.WriteLine($"   {opcoes[i]} ");
                                          }
                                    }

                                    Console.WriteLine("\nUse ↑ ↓ para navegar | Enter para selecionar");

                                    tecla = Console.ReadKey(true).Key;

                                    switch (tecla)
                                    {
                                          case ConsoleKey.UpArrow:
                                                selecionado = (selecionado - 1 + opcoes.Length) % opcoes.Length;
                                                break;

                                          case ConsoleKey.DownArrow:
                                                selecionado = (selecionado + 1) % opcoes.Length;
                                                break;
                                    }

                              } while (tecla != ConsoleKey.Enter);

                              Console.Clear();
                              Console.WriteLine($"Promovido para {opcoes[selecionado]}");
                              Console.ReadKey();
                              Peca escolhida = promocao[selecionado];
                              Tab.ColocarPeca(escolhida, destino);
                              Pecas.Add(escolhida);
                        }
                  }

                  if (EstaEmXeque(adversaria(JogadorAtual)))
                  {
                        Xeque = true;
                  }
                  else
                  {
                        Xeque = false;
                  }

                  if (TesteXequeMate(adversaria(JogadorAtual)))
                  {
                        Terminada = true;
                  }
                  else
                  {
                        Turno++;
                        MudarJogador();
                  }

                  //#jogadaespecial peão en passant
                  if (p is Peao && (destino.Linha == origem.Linha - 2 || destino.Linha == origem.Linha + 2))
                  {
                        VulneravelEnPassant = p;
                  }
                  else
                  {
                        VulneravelEnPassant = null;
                  }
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
                  if (!Tab.Peca(origem).MovimentoPossivel(destino))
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

            /// <summary>Peça adversaria</summary>
            /// <param name="cor"></param>
            /// <returns>com base na cor</returns>
            private Cor adversaria(Cor cor)
            {
                  if (cor == Cor.Branca)
                  {
                        return Cor.Preta;
                  }
                  return Cor.Branca;
            }

            /// <summary>Xequemate se não tiver nenhum movimento possivel</summary>
            /// <param name="cor"></param>
            /// <returns>verdadeiro ou falso</returns>
            public bool TesteXequeMate(Cor cor)
            {
                  if (!EstaEmXeque(cor))
                  {
                        return false;
                  }

                  foreach (Peca x in PecasEmJogo(cor))
                  {
                        bool[,] mat = x.MovimentosPossiveis();
                        for (int i = 0; i < Tab.Linhas; i++)
                        {
                              for (int j = 0; j < Tab.Colunas; j++)
                              {
                                    if (mat[i, j])
                                    {
                                          Posicao origem = x.Posicao;
                                          Posicao destino = new Posicao(i, j);
                                          Peca pecaCapturada = ExecutarMovimento(origem, destino);
                                          bool testeXeque = EstaEmXeque(cor);
                                          DesfazMovimento(origem, destino, pecaCapturada);
                                          if (!testeXeque)
                                          {
                                                return false;
                                          }
                                    }
                              }
                        }
                  }
                  return true;
            }

            /// <summary>A peça é um rei?</summary>
            /// <param name="cor"></param>
            /// <returns>verdadeiro ou falso</returns>
            private Peca SouRei(Cor cor)
            {
                  foreach (Peca x in PecasEmJogo(cor))
                  {
                        if (x is Rei)
                        {
                              return x;
                        }
                  }
                  return null;
            }

            /// <summary>Peça em Xeque</summary>
            /// <param name="cor"></param>
            /// <returns>verdadeiro ou falso</returns>
            /// <exception cref="TabuleiroException"></exception>
            public bool EstaEmXeque(Cor cor)
            {
                  Peca R = SouRei(cor);
                  if (R == null)
                  {
                        throw new TabuleiroException("Não tem rei da cor " + cor + " no tabuleiro");
                  }
                  foreach (Peca x in PecasEmJogo(adversaria(cor)))
                  {
                        bool[,] mat = x.MovimentosPossiveis();
                        if (mat[R.Posicao.Linha, R.Posicao.Coluna])
                        {
                              return true;
                        }
                  }
                  return false;
            }

            /// <summary>Coloca peças no tabuleiro </summary>
            /// <param name="coluna"></param>
            /// <param name="linha"></param>
            /// <param name="peca"></param>
            public void ColocarNovaPeca(char coluna, int linha, Peca peca)
            {
                  Tab.ColocarPeca(peca, new PosicaoXadrez(coluna, linha).ToPosicao());
                  Pecas.Add(peca);
            }

            /// <summary>Peças iniciais no tabuleiro</summary>
            private void ColocarPecas()
            {
                  ColocarNovaPeca('a', 1, new Torre(Tab, Cor.Branca));
                  ColocarNovaPeca('b', 1, new Cavalo(Tab, Cor.Branca));
                  ColocarNovaPeca('c', 1, new Bispo(Tab, Cor.Branca));
                  ColocarNovaPeca('d', 1, new Rainha(Tab, Cor.Branca));
                  ColocarNovaPeca('e', 1, new Rei(Tab, Cor.Branca, this));
                  ColocarNovaPeca('f', 1, new Bispo(Tab, Cor.Branca));
                  ColocarNovaPeca('g', 1, new Cavalo(Tab, Cor.Branca));
                  ColocarNovaPeca('h', 1, new Torre(Tab, Cor.Branca));
                  ColocarNovaPeca('a', 2, new Peao(Tab, Cor.Branca, this));
                  ColocarNovaPeca('b', 2, new Peao(Tab, Cor.Branca, this));
                  ColocarNovaPeca('c', 2, new Peao(Tab, Cor.Branca, this));
                  ColocarNovaPeca('d', 2, new Peao(Tab, Cor.Branca, this));
                  ColocarNovaPeca('e', 2, new Peao(Tab, Cor.Branca, this));
                  ColocarNovaPeca('f', 2, new Peao(Tab, Cor.Branca, this));
                  ColocarNovaPeca('g', 2, new Peao(Tab, Cor.Branca, this));
                  ColocarNovaPeca('h', 2, new Peao(Tab, Cor.Branca, this));

                  ColocarNovaPeca('a', 8, new Torre(Tab, Cor.Preta));
                  ColocarNovaPeca('b', 8, new Cavalo(Tab, Cor.Preta));
                  ColocarNovaPeca('c', 8, new Bispo(Tab, Cor.Preta));
                  ColocarNovaPeca('d', 8, new Rainha(Tab, Cor.Preta));
                  ColocarNovaPeca('e', 8, new Rei(Tab, Cor.Preta, this));
                  ColocarNovaPeca('f', 8, new Bispo(Tab, Cor.Preta));
                  ColocarNovaPeca('g', 8, new Cavalo(Tab, Cor.Preta));
                  ColocarNovaPeca('h', 8, new Torre(Tab, Cor.Preta));
                  ColocarNovaPeca('a', 7, new Peao(Tab, Cor.Preta, this));
                  ColocarNovaPeca('b', 7, new Peao(Tab, Cor.Preta, this));
                  ColocarNovaPeca('c', 7, new Peao(Tab, Cor.Preta, this));
                  ColocarNovaPeca('d', 7, new Peao(Tab, Cor.Preta, this));
                  ColocarNovaPeca('e', 7, new Peao(Tab, Cor.Preta, this));
                  ColocarNovaPeca('f', 7, new Peao(Tab, Cor.Preta, this));
                  ColocarNovaPeca('g', 7, new Peao(Tab, Cor.Preta, this));
                  ColocarNovaPeca('h', 7, new Peao(Tab, Cor.Preta, this));

            }
      }
}
