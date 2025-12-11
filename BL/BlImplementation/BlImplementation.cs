using BlApi;

namespace BlImplementation;

/// <summary>
/// מחלקת מימוש ראשית של IBl
/// יוצרת מופעים של כל השירותים הלוגיים.
/// </summary>
internal class Bl : IBl
{
    public IAdmin Admin { get; } = new AdminImplementation();
    public ICourier Courier { get; } = new CourierImplementation();
    public IOrder Order { get; } = new OrderImplementation();

}
