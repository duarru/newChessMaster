using System.Text;
using exceptions;
using tabuleiro;
using xadrez;
namespace xadrez_console
{
      internal class Program
      {
            static void Main(string[] args)
            {
                  Console.OutputEncoding = Encoding.UTF8;
                  try
                  {
                        Tabuleiro tab = new Tabuleiro(8, 8);
                        tab.ColocarPeca(new Torre(tab, Cor.Branca), new Posicao(0, 2));
                        tab.ColocarPeca(new Torre(tab, Cor.Preta), new Posicao(5, 5));
                        tab.ColocarPeca(new Rei(tab, Cor.Branca), new Posicao(0, 3));

                        Tela.ImprimirTabuleiro(tab);
                  }
                  catch (TabuleiroException ex)
                  {
                        Console.WriteLine(ex.Message);
                  }
                  Console.ReadLine();

            }
      }
}
