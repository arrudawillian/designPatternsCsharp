namespace AbstractFactory.Product
{
    internal class WindowsButton : IButton
    {
        public void Paint()
        {
            Console.WriteLine("Drawing Button in Windows O.S");
        }
    }
}
