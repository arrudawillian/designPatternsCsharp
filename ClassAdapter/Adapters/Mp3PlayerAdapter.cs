using ClassAdapter.Libs;

namespace ClassAdapter.Adapters
{
    internal class Mp3PlayerAdapter : IPlayer
    {
        public void Play(string arquivo)
        {
            var mp3Player = new Mp3Player(arquivo);
            mp3Player.Run();
        }
    }
}
