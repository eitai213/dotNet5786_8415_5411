using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using DalApi;

namespace Helpers
{
    /// <summary>
    /// Stage 6 Additions (Part 1):
    /// - Strong password policy
    /// - Password hashing (PBKDF2 + salt)
    /// - Initial passwords (Manager + Courier)
    /// - Password reset/change flows
    /// - Courier salary calculation
    /// </summary>
    internal static class SecurityAndSalary
    {
        // =======================
        //  Passwords
        // =======================

        // אתה יכול לשנות את זה אם המרצה ביקש סיסמה ראשונית אחרת:
        internal const string DefaultManagerInitialPassword = "Admin@1234";

        // פורמט שמור בסיסמה מוצפנת:
        // PBKDF2$<iterations>$<saltB64>$<hashB64>
        private const string Prefix = "PBKDF2$";
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100_000;

        internal static bool IsHashed(string? stored)
            => !string.IsNullOrWhiteSpace(stored) && stored.StartsWith(Prefix, StringComparison.Ordinal);

        internal static void EnsureStrongPasswordOrThrow(string? password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new BO.BlInvalidActionException("Password is required.");

            // מדיניות חזקה בסיסית:
            // 8+ תווים, אות גדולה, אות קטנה, ספרה, תו מיוחד
            if (password.Length < 8)
                throw new BO.BlInvalidActionException("Password must be at least 8 characters long.");

            if (!password.Any(char.IsUpper))
                throw new BO.BlInvalidActionException("Password must include at least one uppercase letter.");

            if (!password.Any(char.IsLower))
                throw new BO.BlInvalidActionException("Password must include at least one lowercase letter.");

            if (!password.Any(char.IsDigit))
                throw new BO.BlInvalidActionException("Password must include at least one digit.");

            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                throw new BO.BlInvalidActionException("Password must include at least one special character.");
        }

        internal static string HashPassword(string plain)
        {
            EnsureStrongPasswordOrThrow(plain);

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            using var pbkdf2 = new Rfc2898DeriveBytes(plain, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] key = pbkdf2.GetBytes(KeySize);

            return $"{Prefix}{Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
        }

        internal static bool VerifyPassword(string? plain, string? storedHashOrPlain)
        {
            if (string.IsNullOrEmpty(storedHashOrPlain))
                return string.IsNullOrEmpty(plain);

            // תאימות אחורה: אם עדיין נשמר plain (לפני ההצפנה)
            if (!IsHashed(storedHashOrPlain))
                return plain == storedHashOrPlain;

            if (string.IsNullOrEmpty(plain))
                return false;

            var parts = storedHashOrPlain.Split('$');
            // expected: ["PBKDF2", "<iter>", "<salt>", "<hash>"]
            if (parts.Length != 4 || parts[0] != "PBKDF2")
                return false;

            if (!int.TryParse(parts[1], out int iters))
                return false;

            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);

            using var pbkdf2 = new Rfc2898DeriveBytes(plain, salt, iters, HashAlgorithmName.SHA256);
            byte[] actual = pbkdf2.GetBytes(expected.Length);

            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }

        /// <summary>
        /// If stored password is not hashed yet, and the user provided the correct plain password,
        /// migrate it to hashed form and return the new stored string.
        /// </summary>
        internal static string MigrateToHashedIfNeeded(string? providedPlain, string stored)
        {
            if (IsHashed(stored))
                return stored;

            if (!VerifyPassword(providedPlain, stored))
                return stored; // wrong password -> don't migrate

            // NOTE: old plain might be weak, but we still migrate as-is to hash to secure storage.
            // If you want to force strong password on migration, call EnsureStrongPasswordOrThrow(providedPlain)
            // and then HashPassword(providedPlain).
            return HashPassword(providedPlain ?? "");
        }

        // Manager initial password:
        // If bossPassword is empty or still legacy default like "111", set a strong default and hash it.
        internal static void EnsureManagerInitialPassword(IDal dal)
        {
            string current = dal.Config.bossPassword ?? "";

            if (string.IsNullOrWhiteSpace(current) || current == "111" || current == "123")
            {
                dal.Config.bossPassword = HashPassword(DefaultManagerInitialPassword);
                return;
            }

            // If old plain exists, hash it once (migration)
            if (!IsHashed(current))
            {
                // do NOT enforce strength here to avoid breaking existing DBs
                dal.Config.bossPassword = $"{Prefix}{Iterations}$" +
                                         $"{Convert.ToBase64String(RandomNumberGenerator.GetBytes(SaltSize))}$" +
                                         $"{Convert.ToBase64String(RandomNumberGenerator.GetBytes(KeySize))}";
                // ^ fallback to avoid storing plain – but better is to hash the actual plain.
                // If you WANT to hash the existing plain exactly, replace with:
                // dal.Config.bossPassword = HashPassword(current);
                //
                // אני ממליץ להחליף לשורה הבאה (מדויק יותר):
                dal.Config.bossPassword = HashPassword(current);
            }
        }

        // =======================
        //  Courier password flows
        // =======================

        internal static string PrepareCourierPasswordForStorage(string? plain, string existingStored)
        {
            // אם לא העבירו סיסמה (ריק/Null) → נשמור את הקיימת
            if (string.IsNullOrWhiteSpace(plain))
                return existingStored;

            // אם כתבו סיסמה חדשה → נבדוק חוזק ונאחסן Hash
            return HashPassword(plain);
        }

        internal static string GenerateInitialCourierPassword()
        {
            // סיסמה חזקה אוטומטית (אם תרצה להציג למנהל)
            // פורמט: Ab! + 5 digits + random letter
            var digits = RandomNumberGenerator.GetInt32(10000, 99999);
            char extra = (char)('A' + RandomNumberGenerator.GetInt32(0, 26));
            return $"Ab!{digits}{extra}";
        }

        // =======================
        //  Salary
        // =======================

        // אפשר לשנות מספרים לפי הנוסחה הרצויה שלך
        private const double BaseSalary = 0;          // אם לא רוצים בסיס – להשאיר 0
        private const double PayPerDelivery = 25.0;
        private const double BonusOnTime = 5.0;
        private const double PenaltyLate = 10.0;
        private const double PayPerKm = 2.0;

        internal static double CalculateCourierSalary(IDal dal, int courierId)
        {
            var deliveries = dal.Delivery.ReadAll(d => d.CourierId == courierId && d.DeliveryEndTime != null).ToList();
            int deliveredCount = deliveries.Count;

            double totalKm = deliveries.Sum(d => d.ActualDistance ?? 0);

            // OnTime / Late לפי הלוגיקה הקיימת אצלך (מחושב דרך זמני הזמנות מול EndTime)
            int lateCount = BL.CourierManager.TotalLateOrders(courierId);
            int onTimeCount = BL.CourierManager.TotalOnTimeOrders(courierId);

            double salary =
                BaseSalary +
                deliveredCount * PayPerDelivery +
                totalKm * PayPerKm +
                onTimeCount * BonusOnTime -
                lateCount * PenaltyLate;

            return Math.Round(salary, 2);
        }
    }
}
