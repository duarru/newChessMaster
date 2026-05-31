using tabuleiro;
namespace xadrez
{
      class Rei : Peca
      {
            public Rei(Tabuleiro tab, Cor cor) : base(tab, cor)
            {
            }

            public override string ToString()
            {
                  if (Cor == Cor.Branca)
                  {
                        return " \u265A ";
                  }
                  return " \u2654 ";
            }
      }
}
