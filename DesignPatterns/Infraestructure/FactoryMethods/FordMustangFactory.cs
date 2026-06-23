using DesignPatterns.Models;

namespace DesignPatterns.FactoryMethods
{
    // Implementacion del Factory Method
    public class FordMustangFactory : CarFactory
    {
        public override Car Create()
        {
            return new Car("red", "Ford", "Mustang", 2025);        
        }
    }
}