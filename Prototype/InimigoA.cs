namespace Prototype
{
    internal class InimigoA : Inimigo, IInimigoPrototype
    {
        public Inimigo DeepCopy()
        {
            var result  = (Inimigo)this.MemberwiseClone();
            result.Arma = new Arma("Espada");
            return result;
        }

        public Inimigo ShallowCopy()
        {
            return (Inimigo)this.MemberwiseClone();
        }
    }
}
