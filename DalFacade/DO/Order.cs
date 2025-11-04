
using System.Runtime.Serialization;

namespace DO;

internal class Order
{
    internal const int IdStart = 100;
    internal static int ids = IdStart;
    internal static int Id { get => ids++; }




}
