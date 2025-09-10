using AbstractFactory.Product;

namespace AbstractFactory.Factory
{
    internal interface IGUIFactory
    {
        IButton createButton();
        ICheckbox createCheckbox();
    }
}
