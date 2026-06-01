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
                              Console.Clear();
                              Tela.ImprimirTabuleiro(partida.Tab);

                              Console.WriteLine();
                              Console.Write("Origem: ");
                              Posicao origem = Tela.LerPosicaoXadrez().ToPosicao();

                              bool[,] posicoesPossiveis = partida.Tab.Peca(origem).MovimentosPossiveis();

                              Console.Clear();
                              Tela.ImprimirTabuleiro(partida.Tab, posicoesPossiveis);

                              Console.WriteLine();
                              Console.Write("Destino: ");
                              Posicao destino = Tela.LerPosicaoXadrez().ToPosicao();

                              partida.ExecutarMovimento(origem, destino);
                        }

                  }
                  catch (TabuleiroException ex)
                  {
                        Console.WriteLine(ex.Message);
                  }
                  Console.ReadLine();

            }
      }
}
