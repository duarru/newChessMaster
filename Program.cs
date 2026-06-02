using System.Security;
using System.Text;
using exceptions;
using tabuleiro;
using xadrez;
namespace xadrez_console
{
      class Program
      {
            static void Main(string[] args)
            {
                  Console.OutputEncoding = Encoding.UTF8;

                  try
                  {
                        PartidaDeXadrez partida = new PartidaDeXadrez();

                        while (!partida.Terminada)
                        {
                              try
                              {
                                    Console.Clear();
                                    Tela.ImprimirTabuleiro(partida.Tab);
                                    Console.WriteLine();

                                    Console.WriteLine("Turno: " + partida.Turno);
                                    Console.WriteLine("Aguardando jogada: " + partida.JogadorAtual);
                                    Console.WriteLine();

                                    Console.Write("Origem: ");
                                    Posicao origem = Tela.LerPosicaoXadrez().ToPosicao();
                                    partida.ValidarPosicaoDeOrigem(origem);
                                    bool[,] posicoesPossiveis = partida.Tab.Peca(origem).MovimentosPossiveis();


                                    Console.Clear();
                                    Tela.ImprimirTabuleiro(partida.Tab, posicoesPossiveis);

                                    Console.WriteLine();
                                    Console.WriteLine("Turno: " + partida.Turno);
                                    Console.WriteLine("Peça Selecionada ");
                                    Console.Write("Destino: ");
                                    Posicao destino = Tela.LerPosicaoXadrez().ToPosicao();
                                    partida.ValidarPosicaoDeDestino(origem, destino);
                                    partida.RealizaJogada(origem, destino);
                              }
                              catch (TabuleiroException te)
                              {
                                    Console.WriteLine(te.Message);
                                    Console.ReadLine();
                              }
                        }

                  }
                  catch (TabuleiroException te)
                  {
                        Console.WriteLine(te.Message);
                  }
                  Console.ReadLine();

            }
      }
}
