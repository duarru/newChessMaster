using tabuleiro;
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
                              string casa = (i + j) % 2 == 0 ? " ⬜" : " ⬛";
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
      }
}
