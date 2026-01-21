using System;

namespace Com.Wipro.Restaurant.Util
{
    public class InsufficientIngredientException : Exception
    {
        public override string ToString()
        {
            return "INSUFFICIENT INGREDIENT STOCK";
        }
    }
}
 