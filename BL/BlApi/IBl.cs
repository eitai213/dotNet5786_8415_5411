using DalApi;

namespace BlApi;


/// <summary>
/// ממשק ראשי של השכבה הלוגית.
/// מרכז את כל ישויות השירות הלוגיות ומאפשר גישה אליהן.
/// </summary>
public interface IBl
{
    IAdmin Admin { get; }
    ICourier Courier { get; }
    IOrder Order { get; }
}
