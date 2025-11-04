
using System.Runtime.Serialization;

namespace DO;

/// <summary>
/// remainder to change it to "internal"
/// </summary>
public class Order
{
    internal const int IdStart = 100;
    internal static int ids = IdStart;
    internal static int Id { get => ids++; }




}
