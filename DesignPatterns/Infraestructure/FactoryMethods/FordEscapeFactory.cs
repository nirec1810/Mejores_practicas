using DesignPatterns.Models;

namespace DesignPatterns.FactoryMethods
{
    // Implementacion del Factory Method
    public class FordEscapeFactory : CarFactory
    {
        public override Car Create()
        {
            return new Car("blue", "Ford", "Escape", 2024);        
        }
    }
}