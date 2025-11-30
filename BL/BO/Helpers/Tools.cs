namespace Helpers;
using System.Reflection;
using System.Collections;

internal static class Tools
{
    // הדפסת אובייקט לפי Properties (כולל כניסה לרשימות)
    public static string ToStringProperty<T>(this T obj)
    {
        if (obj is null) return "null";
        var t = obj!.GetType();
        var props = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var parts = props.Select(p =>
        {
            var val = p.GetValue(obj);
            if (val is IEnumerable e && val is not string)
            {
                var items = string.Join(", ", e.Cast<object?>().Select(x => x?.ToString() ?? "null"));
                return $"{p.Name}=[{items}]";
            }
            return $"{p.Name}={val}";
        });
        return $"{t.Name}{{{string.Join("; ", parts)}}}";
    }
}
