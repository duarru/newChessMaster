namespace tabuleiro
{
      class Posicao
      {
            public int Linha { get; set; }
            public int Coluna { get; set; }

            public Posicao(int linha, int coluna)
            {
                  Linha = linha;
                  Coluna = coluna;
            }

            // imprime no console os valores da linha e coluna
            public override string ToString()
            {
                  return Linha + ", " + Coluna;
            }
      }
}
