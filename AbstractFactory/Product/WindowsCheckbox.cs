namespace AbstractFactory.Product
{
    internal class WindowsCheckbox : ICheckbox
    {
        public void Paint()
        {
            Console.WriteLine("Drawing Checkbox in Windows O.S");
        }
    }
}
