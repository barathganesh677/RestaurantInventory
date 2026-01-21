using System;
using Com.Wipro.Restaurant.Bean;
using Com.Wipro.Restaurant.Dao;
using Com.Wipro.Restaurant.Util;

namespace Com.Wipro.Restaurant.Service
{
    public class RestaurantMain
    {
        RestaurantDAO dao = new RestaurantDAO();

        public string viewIngredient(string ingredientID)
        {
            if (dao.validateIngredient(ingredientID))
                return "INGREDIENT DETAILS FOUND";
            else
                return "INVALID INGREDIENT ID";
        }

        public string update(UsageBean usageBean)
        {
            if (usageBean == null)
                return "INVALID";

            if (!dao.validateIngredient(usageBean.IngredientID))
                return "INVALID INGREDIENT ID";

            if (usageBean.QuantityUsed <= 0)
                return "INVALID";

            int stock = dao.getAvailableStock(usageBean.IngredientID);

            try
            {
                if (usageBean.QuantityUsed > stock)
                    throw new InsufficientIngredientException();

                dao.updateIngredientStock(
                    usageBean.IngredientID,
                    stock - usageBean.QuantityUsed
                );

                dao.recordUsage(usageBean);
                return "SUCCESS";
            }
            catch (InsufficientIngredientException e)
            {
                return e.ToString();
            }
        }

        public static void Main(string[] args)
        {
            RestaurantMain rm = new RestaurantMain();

            Console.WriteLine(rm.viewIngredient("ING101"));

            UsageBean u1 = new UsageBean();
            u1.IngredientID = "ING101";
            u1.QuantityUsed = 10;
            u1.UsageDate = DateTime.Now;
            Console.WriteLine(rm.update(u1));

            UsageBean u2 = new UsageBean();
            u2.IngredientID = "ING102";
            u2.QuantityUsed = 5;
            Console.WriteLine(rm.update(u2));

            // Assuming stock for ING101 is 10
            UsageBean u3 = new UsageBean() { IngredientID = "ING101", QuantityUsed = 100, UsageDate = DateTime.Now };
            Console.WriteLine(rm.update(u3)); // Expected: InsufficientIngredientException


            Console.WriteLine(rm.viewIngredient("ING999"));
            Console.WriteLine(rm.update(null));

            Console.ReadLine();
        }
    }
}
