using tabuleiro;

namespace xadrez
{
      class Torre : Peca
      {
            public Torre(Tabuleiro tab, Cor cor) : base(tab, cor)
            {
            }

            public override string ToString()
            {
                  if (Cor == Cor.Branca)
                  {
                        return " \u2656 ";
                  }
                  return " \u265c ";
            }
      }
}
