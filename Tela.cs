using tabuleiro;
using xadrez;
namespace xadrez_console
{
      class Tela
      {
            public static void ImprimirPartida(PartidaDeXadrez partida)
            {
                  Console.Clear();
                  Tela.ImprimirTabuleiro(partida.Tab);
                  Console.WriteLine();
                  ImprimirPecasCapturadas(partida);
                  Console.WriteLine();
                  Console.WriteLine("Turno: " + partida.Turno);

                  if (!partida.Terminada)
                  {
                        Console.WriteLine("Aguardando jogada... " + partida.JogadorAtual);
                        Console.WriteLine();
                        if (partida.Xeque)
                        {
                              Console.WriteLine("╔════════════════╗");
                              Console.WriteLine("║ ⚠  XEQUE!!! ⚠  ║");
                              Console.WriteLine("╚════════════════╝");
                        }
                  }
                  else
                  {
                        Console.WriteLine("╔════════════════════╗");
                        Console.WriteLine("║ 💀 XEQUEMATE!!!💀  ║");
                        Console.WriteLine("╚════════════════════╝");

                        Console.WriteLine("Vencedor " + partida.JogadorAtual);
                  }


            }

            public static void ImprimirPecasCapturadas(PartidaDeXadrez partida)
            {
                  Console.WriteLine("Peças capturadas: ");
                  Console.Write("Brancas: ");
                  ImprimirConjunto(partida.PecasCapturadas(Cor.Branca));
                  Console.WriteLine();
                  Console.Write("Pretas: ");
                  ImprimirConjunto(partida.PecasCapturadas(Cor.Preta));
            }

            public static void ImprimirConjunto(HashSet<Peca> conjunto)
            {
                  Console.Write('[');
                  foreach (Peca x in conjunto)
                  {
                        Console.Write(x + " ");
                  }
                  Console.Write(']');
            }
            /// <summary>Imprime o tabuleiro
            /// - - - - - - - -
            /// - - - - - - - -
            /// - - - - - - - -
            /// - - - - - - - -
            /// - - - - - - - -
            /// - - - - - - - - 
            /// - - - - - - - - 
            /// - - - - - - - -
            /// </summary>
            /// <param name="tab"></param>
            public static void ImprimirTabuleiro(Tabuleiro tab)
            {
                  for (int i = 0; i < tab.Linhas; i++)
                  {
                        Console.Write(8 - i + " ");

                        for (int j = 0; j < tab.Colunas; j++)
                        {
                              ImprimirPeca(i, j, tab.Peca(i, j));
                        }
                        Console.WriteLine();
                  }
                  Console.WriteLine("   a  b  c  d  e  f  g  h");
            }

            /// <summary>Imprime a peça ou a casa</summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="peca"></param>
            public static void ImprimirPeca(int i, int j, Peca peca)
            {
                  string casa = (i + j) % 2 == 0 ? " \u2b1c" : " \u2b1b"; // quadrado branco e preto
                  if (peca != null)
                  {
                        Console.Write(peca);
                  }
                  else
                  {
                        Console.Write(casa);
                  }
            }

            /// <summary>Imprime o tabuleiro e os possíveis movimentos da peça selecionada</summary>
            /// <param name="tab"></param>
            public static void ImprimirTabuleiro(Tabuleiro tab, bool[,] posicoesPossiveis)
            {
                  ConsoleColor fundoOriginal = Console.BackgroundColor;
                  ConsoleColor fundoAlterado = ConsoleColor.DarkGray;
                  for (int i = 0; i < tab.Linhas; i++)
                  {
                        Console.Write(8 - i + " ");
                        for (int j = 0; j < tab.Colunas; j++)
                        {
                              Console.BackgroundColor = posicoesPossiveis[i, j] ? fundoAlterado : fundoOriginal;
                              ImprimirPeca(i, j, tab.Peca(i, j));
                              Console.BackgroundColor = fundoOriginal;
                        }
                        Console.WriteLine();
                  }
                  Console.WriteLine("   a  b  c  d  e  f  g  h");
                  Console.BackgroundColor = fundoOriginal;
            }

            /// <summary>Leitura da posição da peça pelo console</summary>
            /// <returns>uma nova posição</returns>
            public static PosicaoXadrez LerPosicaoXadrez()
            {
                  string s = Console.ReadLine();
                  char coluna = s[0];
                  int linha = int.Parse(s[1] + "");
                  return new PosicaoXadrez(coluna, linha);
            }
      }
}
