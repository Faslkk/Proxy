using System.Collections.Generic;

namespace RestaurantProxy
{
    public class OrderProxy : IRestaurant
    {
        private Kitchen kitchen;
        private List<string> log = new List<string>();

        public string PlaceOrder(int table, string dish, int count)
        {
            if (table < 1 || table > 20)
            {
                return Reject("номер столика має бути від 1 до 20");
            }
            if (count < 1 || count > 10)
            {
                return Reject("кількість порцій має бути від 1 до 10");
            }
            if (dish == "")
            {
                return Reject("не обрано страву");
            }

            log.Add("[Проксі] Замовлення перевірено: столик " + table + ", " + dish + " x" + count);
            if (kitchen == null)
            {
                kitchen = new Kitchen();
                log.Add("[Проксі] Кухню створено при першому замовленні");
            }

            string result = kitchen.PlaceOrder(table, dish, count);
            log.Add("[Кухня] " + result);
            return result;
        }

        public int GetTotal()
        {
            if (kitchen == null)
            {
                return 0;
            }
            return kitchen.GetTotal();
        }

        public bool IsKitchenCreated()
        {
            return kitchen != null;
        }

        public List<string> GetLog()
        {
            return log;
        }

        private string Reject(string reason)
        {
            string message = "Замовлення відхилено: " + reason;
            log.Add("[Проксі] " + message);
            return message;
        }
    }
}
