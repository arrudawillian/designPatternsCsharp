using FactoryMethod.Product;

namespace FactoryMethod.Creator
{
    internal class ConcreteTelaSmarttvCreator : TelaCreator
    {
        public override Tela CriaTela()
        {
            return new TelaSmarttv();
        }
    }
}
