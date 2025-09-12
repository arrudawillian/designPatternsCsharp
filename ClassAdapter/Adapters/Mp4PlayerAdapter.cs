using ClassAdapter.Libs;

namespace ClassAdapter.Adapters
{
    internal class Mp4PlayerAdapter : IPlayer
    {
        public void Play(string arquivo)
        {
            Mp4Player.Executar(arquivo);
        }
    }
}
