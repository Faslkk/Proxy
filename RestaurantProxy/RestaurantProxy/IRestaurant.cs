namespace RestaurantProxy
{
    public interface IRestaurant
    {
        string PlaceOrder(int table, string dish, int count);
        int GetTotal();
    }
}
