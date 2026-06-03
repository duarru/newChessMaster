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

            /// <summary>Valores da posição
            /// </summary>
            /// <param name="linha"></param>
            /// <param name="coluna"></param>
            public void DefinirValores(int linha, int coluna)
            {
                  Linha = linha;
                  Coluna = coluna;
            }

            /// <summary> imprime no console os valores da linha e coluna</summary>
            /// <returns>linha e coluna</returns>
            public override string ToString()
            {
                  return Linha + ", " + Coluna;
            }
      }
}
