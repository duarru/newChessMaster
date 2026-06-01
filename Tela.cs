using tabuleiro;
using xadrez;
namespace xadrez_console
{
      class Tela
      {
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
                              string casa = (i + j) % 2 == 0 ? " \u2b1c" : " \u2b1b"; // quadrado branco e preto
                              if (tab.Peca(i, j) != null)
                              {
                                    Console.Write(tab.Peca(i, j));
                              }
                              else
                              {
                                    Console.Write(casa);
                              }
                        }
                        Console.WriteLine();
                  }
                  Console.WriteLine("   a  b  c  d  e  f  g  h");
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
                              string casa = (i + j) % 2 == 0 ? " \u2b1c" : " \u2b1b"; // quadrado branco e preto

                              if (tab.Peca(i, j) != null)
                              {
                                    Console.Write(tab.Peca(i, j));
                              }
                              else
                              {
                                    Console.Write(casa);
                              }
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
