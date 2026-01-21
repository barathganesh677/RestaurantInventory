using System.Data.SqlClient;

namespace Com.Wipro.Restaurant.Util
{
    public class DBUtil
    {
        public static SqlConnection GetDBConnection()
        {
            SqlConnection con =
                new SqlConnection(
                "Data Source=localhost\\SQLEXPRESS;" +
                "Initial Catalog=restaurantdb;Integrated Security=True");

            con.Open();
            return con;
        }
    }
}
