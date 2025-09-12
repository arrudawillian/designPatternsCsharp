namespace ClassAdapter.Libs
{
    internal class Mp3Player
    {
        private string File = "";

        public Mp3Player()
        {
            
        }

        public Mp3Player(string file) => File = file;
        
        public void Run()
        {
            Console.WriteLine($"Playing mp3 file: {File}");
        }
    }
}
