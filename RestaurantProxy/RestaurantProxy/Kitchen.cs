using System.Collections.Generic;

namespace RestaurantProxy
{
    public class Kitchen : IRestaurant
    {
        private Dictionary<string, int> prices = new Dictionary<string, int>();
        private int total;

        public Kitchen()
        {
            prices.Add("Борщ", 90);
            prices.Add("Вареники", 80);
            prices.Add("Котлета з пюре", 120);
            prices.Add("Салат", 70);
            prices.Add("Компот", 30);
        }

        public string PlaceOrder(int table, string dish, int count)
        {
            if (!prices.ContainsKey(dish))
            {
                return "Страви \"" + dish + "\" немає в меню";
            }

            int sum = prices[dish] * count;
            total += sum;
            return "Столик " + table + ": " + dish + " x" + count + " = " + sum + " грн";
        }

        public int GetTotal()
        {
            return total;
        }
    }
}
