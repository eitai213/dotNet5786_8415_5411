namespace BL.Helpers;

internal static class Validation
{
    internal static void NotEmpty(string? s, string field)
    {
        if (string.IsNullOrWhiteSpace(s))
            throw new BO.BlArgumentException($"{field} must not be empty.");
    }

    internal static void Phone(string? s, string field)
    {
        NotEmpty(s, field);
        // דוגמה בסיסית: 7–15 ספרות (אפשר להחליף לרג'קס שלך)
        var digits = new string(s!.Where(char.IsDigit).ToArray());
        if (digits.Length < 7 || digits.Length > 15)
            throw new BO.BlArgumentException($"{field} is invalid.");
    }

    internal static void LatLon(double lat, double lon)
    {
        if (lat < -90 || lat > 90) throw new BO.BlArgumentException("Latitude out of range (-90..90).");
        if (lon < -180 || lon > 180) throw new BO.BlArgumentException("Longitude out of range (-180..180).");
    }

    internal static void Positive(double? val, string field, bool allowZero = false)
    {
        if (val is null) return;
        if (val < 0 || (!allowZero && val == 0))
            throw new BO.BlArgumentException($"{field} must be {(allowZero ? ">= 0" : "> 0")}.");
    }

    internal static void IdPositive(int id, string field = "Id")
    {
        if (id <= 0) throw new BO.BlArgumentException($"{field} must be positive.");
    }
}
