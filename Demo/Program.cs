using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using RoomService;

namespace Demo;

public class Program
{
    static int Main(string[] args)
    {
        Order order = new()
        {
            OrderTime = Timestamp.FromDateTime(DateTime.UtcNow),
            Cost = 19.42f,
        };

        order.Meals.Add(
            "Arthur",
            new Meal
            {
                Entree = new Entree
                {
                    Type = "Cheeseburger",
                    Notes = { "hold the onion" }
                },
                Drink = new Drink
                {
                    Type = "Coke",
                    Size = Size.Medium
                },
                Sides =
                    {
                        new Side
                        {
                            Type = "French fries",
                            Size = Size.Large
                        }
                    }
            }
        );

        using var stdout = Console.OpenStandardOutput();
        order.WriteTo(stdout);

        Order orderTwo = Order.Parser.ParseFrom(order.ToByteArray());

        Console.WriteLine(orderTwo.ToString());

        return 0;
    }
}
