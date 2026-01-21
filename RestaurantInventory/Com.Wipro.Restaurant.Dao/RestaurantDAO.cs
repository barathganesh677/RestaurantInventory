using System;
using System.Data.SqlClient;
using Com.Wipro.Restaurant.Util;
using Com.Wipro.Restaurant.Bean;

namespace Com.Wipro.Restaurant.Dao
{
    public class RestaurantDAO
    {
        public int generateSequenceNumber()
        {
            Random r = new Random();
            return r.Next(1000, 9999);
        }

        public bool validateIngredient(string ingredientID)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            SqlCommand cmd =
                new SqlCommand("SELECT COUNT(*) FROM INGREDIENT_TBL WHERE Ingredient_ID=@id", con);

            cmd.Parameters.AddWithValue("@id", ingredientID);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();

            return count > 0;
        }

        public int getAvailableStock(string ingredientID)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            SqlCommand cmd =
                new SqlCommand("SELECT Stock_Quantity FROM INGREDIENT_TBL WHERE Ingredient_ID=@id", con);

            cmd.Parameters.AddWithValue("@id", ingredientID);

            int stock = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();

            return stock;
        }

        public bool updateIngredientStock(string ingredientID, int newStock)
        {
            SqlConnection con = DBUtil.GetDBConnection();
            SqlCommand cmd =
                new SqlCommand("UPDATE INGREDIENT_TBL SET Stock_Quantity=@s WHERE Ingredient_ID=@id", con);

            cmd.Parameters.AddWithValue("@s", newStock);
            cmd.Parameters.AddWithValue("@id", ingredientID);

            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows > 0;
        }

        public bool recordUsage(UsageBean usageBean)
        {
            SqlConnection con = DBUtil.GetDBConnection();

            SqlCommand cmd =
                new SqlCommand("INSERT INTO USAGE_TBL VALUES(@u,@i,@q,@d)", con);

            cmd.Parameters.AddWithValue("@u", generateSequenceNumber());
            cmd.Parameters.AddWithValue("@i", usageBean.IngredientID);
            cmd.Parameters.AddWithValue("@q", usageBean.QuantityUsed);
            cmd.Parameters.AddWithValue("@d", DateTime.Now);

            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows > 0;
        }
    }
}
