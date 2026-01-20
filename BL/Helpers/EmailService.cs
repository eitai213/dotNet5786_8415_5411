using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using DalApi;

namespace Helpers
{
    internal static class EmailService
    {
        // =========================
        // Defaults (no PowerShell)
        // =========================
        // ✳️ שים פה את המיילים כמו שביקשת.
        // ✳️ את הסיסמה אל תשמור ב-Git. עדיף Environment Variables / קובץ שלא נכנס לריפו.
        private const string DefaultManagerEmail = "manger21333@gmail.com";
        private const string DefaultCouriersInbox = "courier2133@gmail.com";

        // SMTP for Gmail (default)
        private const string DefaultSmtpHost = "smtp.gmail.com";
        private const int DefaultSmtpPort = 587;
        private const bool DefaultEnableSsl = true;

        // אם תרצה להחליף לסיסמת App Password של Gmail – שים כאן (מקומית) או ב-ENV.
        private const string DefaultSmtpUser = DefaultManagerEmail;
        private const string DefaultSmtpPass = ""; // <-- מומלץ להשאיר ריק ולהגדיר ב-ENV / קובץ מקומי

        private const string LogFileName = "email-log.txt";
        private static string LogPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LogFileName);

        private static string? Env(string key) => Environment.GetEnvironmentVariable(key);

        // Optional: רדיוס במיילים להזמנה חדשה (ק"מ)
        internal static double GetNotifyRadiusKm()
        {
            var raw = Env("TALBAZ_NOTIFY_RADIUS_KM");
            if (double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var km) && km > 0)
                return km;
            return 6.0;
        }

        // =========================
        // Public send helpers
        // =========================

        internal static void SendEmailToCourierInbox(string courierName, int courierId, string subject, string body)
        {
            // "To" אחד לכל השליחים
            string to = Env("TALBAZ_COURIER_INBOX") ?? DefaultCouriersInbox;

            // נכניס זיהוי לנושא ובגוף כדי שבאינבוקס יהיה ברור למי זה “מיועד”
            string decoratedSubject = $"[{courierName} / ID {courierId}] {subject}";
            string decoratedBody =
                $"Hello {courierName} (ID {courierId}),\n\n" +
                body;

            SendEmail(to, decoratedSubject, decoratedBody);
        }

        internal static void SendEmail(string to, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(to))
                return;

            if (!TryGetSmtpConfig(out var cfg, out var reason))
            {
                LogEmail(to, subject, body, reason);
                return;
            }

            try
            {
                using var msg = new MailMessage
                {
                    From = new MailAddress(cfg.From, "TalBazBurger Manager"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = false
                };

                msg.To.Add(new MailAddress(to));

                using var client = new SmtpClient(cfg.Host, cfg.Port)
                {
                    EnableSsl = cfg.EnableSsl,
                    Credentials = new NetworkCredential(cfg.User, cfg.Pass)
                };

                client.Send(msg);
            }
            catch (Exception ex)
            {
                LogEmail(to, subject, body, "SMTP send failed: " + ex.Message);
            }
        }

        // =========================
        // Business notifications
        // =========================

        // 1) New order -> mail to nearby couriers
        internal static void NotifyNewOrderToNearbyCouriers(IDal dal, DO.Order order)
        {
            double radiusKm = GetNotifyRadiusKm();
            double airKm = GetAirDistanceFromRestaurant(dal, order);

            // לפי הדרישה שלך: לשלוח רק אם ההזמנה "קרובה" (רדיוס מסוים)
            if (airKm > radiusKm)
                return;

            var couriers = dal.Courier.ReadAll(c => c.IsActive).ToList();

            // אתה יכול גם לכבד maxDistance של השליח:
            var selected = couriers.Where(c =>
                string.IsNullOrWhiteSpace(c.Email) == false &&
                (c.MaximumDistanceToDelivery == null || airKm <= c.MaximumDistanceToDelivery.Value));

            foreach (var c in selected)
            {
                string subject = $"New order #{order.Id} is available";
                string body = BuildNewOrderBody(order, airKm, radiusKm);
                SendEmailToCourierInbox(c.Name, c.Id, subject, body);
            }
        }

        internal static void NotifyCourierAssignedToOrder(IDal dal, int courierId, DO.Order order, double? distanceKm)
        {
            var courier = dal.Courier.Read(courierId);
            if (courier == null)
                return;

            if (string.IsNullOrWhiteSpace(courier.Email))
                return; // no email to send to

            string subject = $"Order #{order.Id} details";
            string body =
                $"Hello {courier.Name} (ID {courier.Id}),\n\n" +
                BuildAssignedBody(order, distanceKm);

            SendEmail(courier.Email, subject, body);
        }


        // 3) Cancel in progress -> mail to courier
        internal static void NotifyCourierOrderCancelled(IDal dal, int courierId, DO.Order order)
        {
            var courier = dal.Courier.Read(courierId);
            if (courier == null)
                return;

            string subject = $"Order #{order.Id} was cancelled";
            string body = BuildCancelledBody(order);
            SendEmailToCourierInbox(courier.Name, courier.Id, subject, body);
        }

        // =========================
        // Internals
        // =========================

        private static double GetAirDistanceFromRestaurant(IDal dal, DO.Order order)
        {
            if (dal.Config.Latitude == null || dal.Config.Longtitude == null)
                return 0;

            return AirDistanceKm(
                dal.Config.Latitude.Value, dal.Config.Longtitude.Value,
                order.Latitude, order.Longitude);
        }

        private static double AirDistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double ToRadians(double angle) => angle * Math.PI / 180.0;

        private static string BuildNewOrderBody(DO.Order order, double airKm, double radiusKm)
        {
            var sb = new StringBuilder();
            sb.AppendLine("A new order is available near the restaurant.");
            sb.AppendLine();
            sb.AppendLine($"Order ID: {order.Id}");
            sb.AppendLine($"Type: {order.OrderType}");
            sb.AppendLine($"Customer: {order.OrdererFullName}");
            sb.AppendLine($"Phone: {order.OrdererPhoneNumber}");
            sb.AppendLine($"Address: {order.address}");
            sb.AppendLine($"Created: {order.OrderTimeStart}");
            sb.AppendLine($"Air distance (restaurant -> customer): {airKm:0.00} km (notify radius: {radiusKm:0.00} km)");
            sb.AppendLine();
            sb.AppendLine("Log in to the system to take the order.");
            return sb.ToString();
        }

        private static string BuildAssignedBody(DO.Order order, double? distanceKm)
        {
            var sb = new StringBuilder();
            sb.AppendLine("You have chosen to handle this order. Here are the details:");
            sb.AppendLine();
            sb.AppendLine($"Order ID: {order.Id}");
            sb.AppendLine($"Type: {order.OrderType}");
            sb.AppendLine($"Customer: {order.OrdererFullName}");
            sb.AppendLine($"Phone: {order.OrdererPhoneNumber}");
            sb.AppendLine($"Address: {order.address}");
            sb.AppendLine($"Created: {order.OrderTimeStart}");
            if (distanceKm != null)
                sb.AppendLine($"Distance: {distanceKm:0.00} km");
            sb.AppendLine();
            sb.AppendLine("Good luck and drive safely.");
            return sb.ToString();
        }

        private static string BuildCancelledBody(DO.Order order)
        {
            var sb = new StringBuilder();
            sb.AppendLine("This order was cancelled by the manager.");
            sb.AppendLine();
            sb.AppendLine($"Order ID: {order.Id}");
            sb.AppendLine($"Customer: {order.OrdererFullName}");
            sb.AppendLine($"Address: {order.address}");
            sb.AppendLine($"Created: {order.OrderTimeStart}");
            sb.AppendLine();
            sb.AppendLine("You do not need to continue this delivery.");
            return sb.ToString();
        }

        private static bool TryGetSmtpConfig(out SmtpConfig cfg, out string reason)
        {
            string host = Env("TALBAZ_SMTP_HOST") ?? DefaultSmtpHost;
            int port = int.TryParse(Env("TALBAZ_SMTP_PORT"), out var p) ? p : DefaultSmtpPort;
            bool enableSsl = bool.TryParse(Env("TALBAZ_SMTP_SSL"), out var ssl) ? ssl : DefaultEnableSsl;

            string from = Env("TALBAZ_SMTP_FROM") ?? DefaultManagerEmail;

            // חשוב: משתמש/סיסמה חייבים להיות של המנהל אם רוצים שהמיילים יצאו "מהמנהל"
            string user = Env("TALBAZ_SMTP_USER") ?? DefaultSmtpUser;
            string pass = Env("TALBAZ_SMTP_PASS") ?? DefaultSmtpPass;

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                cfg = default;
                reason =
                    "SMTP password/user not configured. " +
                    "Set TALBAZ_SMTP_USER and TALBAZ_SMTP_PASS (recommended: Gmail App Password).";
                return false;
            }

            cfg = new SmtpConfig(host, port, from, user, pass, enableSsl);
            reason = string.Empty;
            return true;
        }

        private static void LogEmail(string to, string subject, string body, string reason)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("===== EMAIL (LOGGED) =====");
                sb.AppendLine($"Time: {DateTime.Now}");
                sb.AppendLine($"Reason: {reason}");
                sb.AppendLine($"To: {to}");
                sb.AppendLine($"Subject: {subject}");
                sb.AppendLine("Body:");
                sb.AppendLine(body);
                sb.AppendLine();

                File.AppendAllText(LogPath, sb.ToString());
            }
            catch { }
        }

        private readonly record struct SmtpConfig(string Host, int Port, string From, string User, string Pass, bool EnableSsl);
    }
}
