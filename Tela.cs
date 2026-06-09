using exceptions;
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
                        Console.Write("Origem: ");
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
                  ConsoleColor fundoBranco = ConsoleColor.White;
                  ConsoleColor fundoPreto = ConsoleColor.DarkGray;
                  for (int i = 0; i < tab.Linhas; i++)
                  {
                        Console.Write(8 - i + " ");

                        for (int j = 0; j < tab.Colunas; j++)
                        {
                              Console.BackgroundColor = i % 2 != 0 && j % 2 != 0 || i % 2 == 0 && j % 2 == 0 ? fundoBranco : fundoPreto;
                              ImprimirPeca(tab.Peca(i, j));
                        }
                        Console.WriteLine();
                        Console.ResetColor();
                  }
                  Console.WriteLine("   a  b  c  d  e  f  g  h");
            }

            /// <summary>Imprime a peça ou a casa</summary>
            /// <param name="i"></param>
            /// <param name="j"></param>
            /// <param name="peca"></param>
            public static void ImprimirPeca(Peca peca)
            {
                  if (peca != null)
                  {
                        Console.Write(peca);
                  }
                  else
                  {
                        Console.Write("   ");
                  }
            }

            /// <summary>(Sobrecarca)Imprime o tabuleiro e os possíveis movimentos da peça selecionada</summary>
            /// <param name="tab"></param>
            public static void ImprimirTabuleiro(Tabuleiro tab, bool[,] posicoesPossiveis)
            {

                  ConsoleColor fundoBranco = ConsoleColor.White;
                  ConsoleColor fundoPreto = ConsoleColor.DarkGray;
                  ConsoleColor fundoVerde = ConsoleColor.Green;
                  ConsoleColor fundoVerdeEscuro = ConsoleColor.DarkGreen;

                  for (int i = 0; i < tab.Linhas; i++)
                  {
                        Console.Write(8 - i + " ");
                        for (int j = 0; j < tab.Colunas; j++)
                        {
                              Console.BackgroundColor = i % 2 != 0 && j % 2 != 0 || i % 2 == 0 && j % 2 == 0 ? fundoBranco : fundoPreto;
                              ConsoleColor Original = Console.BackgroundColor;
                              Console.BackgroundColor = i % 2 != 0 && j % 2 != 0 || i % 2 == 0 && j % 2 == 0 ? fundoVerde : fundoVerdeEscuro;
                              ConsoleColor Alterado = Console.BackgroundColor;
                              Console.BackgroundColor = posicoesPossiveis[i, j] ? Alterado : Original;
                              ImprimirPeca(tab.Peca(i, j));
                              Console.ResetColor();
                        }
                        Console.WriteLine();
                  }

                  Console.WriteLine("   a  b  c  d  e  f  g  h");
                  Console.ResetColor();
            }

            /// <summary>Leitura da posição da peça pelo console</summary>
            /// <returns>uma nova posição</returns>
            public static PosicaoXadrez LerPosicaoXadrez()
            {

                  string s = Console.ReadLine()?.Trim();
                  if (string.IsNullOrEmpty(s))
                  {
                        throw new TabuleiroException("Você não digitou nenhuma posição.");
                  }

                  if (s.Length < 2)
                  {
                        throw new TabuleiroException("Posição inválida. Use o formato 'a1', 'e4', etc.");
                  }
                  char coluna = s[0];
                  int linha = int.Parse(s[1] + "");
                  
                  if (coluna < 'a' || coluna > 'h' || linha < 1 || linha > 8)
                  {
                        throw new Exception("Posição fora do tabuleiro.");
                  }
                  return new PosicaoXadrez(coluna, linha);
            }
      }
}
