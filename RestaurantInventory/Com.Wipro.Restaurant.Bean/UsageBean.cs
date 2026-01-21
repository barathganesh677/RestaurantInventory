using System;

namespace Com.Wipro.Restaurant.Bean
{
    public class UsageBean
    {
        private int usageID;
        private string ingredientID;
        private int quantityUsed;
        private DateTime usageDate;

        public int UsageID
        {
            get { return usageID; }
            set { usageID = value; }
        }

        public string IngredientID
        {
            get { return ingredientID; }
            set { ingredientID = value; }
        }

        public int QuantityUsed
        {
            get { return quantityUsed; }
            set { quantityUsed = value; }
        }

        public DateTime UsageDate
        {
            get { return usageDate; }
            set { usageDate = value; }
        }
    }
}
