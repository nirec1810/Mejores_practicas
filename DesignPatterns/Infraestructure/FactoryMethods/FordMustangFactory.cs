using DesignPatterns.Models;

namespace DesignPatterns.FactoryMethods
{
    public class FordMustangFactory : CarFactory
    {
        public override Car Create()
        {
            return new Car("red", "Ford", "Mustang");        
        }
    }
}