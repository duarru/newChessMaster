namespace exceptions
{
      class TabuleiroException : Exception
      {
            /// <summary>Tratamento de erro durante o jogo</summary>
            /// <param name="msg"></param>
            public TabuleiroException(string msg) : base(msg)
            {
            }
      }
}
