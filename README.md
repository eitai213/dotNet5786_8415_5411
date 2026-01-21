# README – תוספות בקוד (עם קישורים)

המסמך הזה מרכז את כל **התוספות** שביקשת, עם קישורים ישירים לקבצים (ולשורות) שבהם הן ממומשות.

> הערה: הקישורים הם בפורמט שמתאים ל‑GitHub (`#Lx-Ly`). אם אתה פותח את הקבצים בסביבה אחרת, פשוט השתמש בנתיב הקובץ.

---

## תוכן עניינים
1. [סיסמה ראשונית ע"י המנהל לשליח](#1-סיסמה-ראשונית-עי-המנהל-לשליח)
2. [בדיקת חוזק סיסמה (שליח + מנהל)](#2-בדיקת-חוזק-סיסמה-שליח--מנהל)
3. [הצפנת/Hash לסיסמה (שליח + מנהל)](#3-הצפנתhash-לסיסמה-שליח--מנהל)
4. [חישוב שכר של שליח](#4-חישוב-שכר-של-שליח)
5. [שליחת אימייל (מהמנהל לשליחים)](#5-שליחת-אימייל-מהמנהל-לשליחים)
6. [תכונת סיסמה בשכבת DAL (מנהל + שליח)](#6-תכונת-סיסמה-בשכבת-dal-מנהל--שליח)
7. [Data Binding מלא במסכי התצוגה (PL)](#7-data-binding-מלא-במסכי-התצוגה-pl)
8. [בהזנת סיסמה מופיעות כוכביות](#8-בהזנת-סיסמה-מופיעות-כוכביות)
9. [מקש ENTER ב‑Log In](#9-מקש-enter-ב-log-in)

---

## 1) סיסמה ראשונית ע"י המנהל לשליח

בשלב הוספת שליח, המנהל חייב לספק סיסמה ראשונית – והיא נשמרת כשהיא כבר **מגובה ב‑Hash**:

- **AddCourier (בדיקת חובה + שמירה כ‑Hash)**  
  [`BL/Helpers/CourierManager.cs#L180-L218`](BL/Helpers/CourierManager.cs#L180-L218)

- **HashPassword (כולל בדיקת חוזק לפני יצירת ה‑Hash)**  
  [`BL/Helpers/SecurityAndSalary.cs#L61-L70`](BL/Helpers/SecurityAndSalary.cs#L61-L70)

---

## 2) בדיקת חוזק סיסמה (שליח + מנהל)

מדיניות חוזק סיסמה מרוכזת בפונקציה אחת, וכל פעם שמבצעים `HashPassword(...)` היא **נאכפת אוטומטית**:

- **חוקי חוזק (אורך מינימלי + אות גדולה/קטנה + ספרה + תו מיוחד)**  
  [`BL/Helpers/SecurityAndSalary.cs#L38-L59`](BL/Helpers/SecurityAndSalary.cs#L38-L59)

דוגמאות לשימוש בפועל:
- **שליח – בהוספה**: [`BL/Helpers/CourierManager.cs#L180-L218`](BL/Helpers/CourierManager.cs#L180-L218)  
- **שליח – החלפת סיסמה**: [`BL/Helpers/CourierManager.cs#L488-L513`](BL/Helpers/CourierManager.cs#L488-L513)  
- **מנהל – עדכון סיסמת מנהל דרך Config**: [`BL/Helpers/AdminManager.cs#L362-L454`](BL/Helpers/AdminManager.cs#L362-L454)

---

## 3) הצפנת/Hash לסיסמה (שליח + מנהל)

בפרויקט שלך ההצפנה היא למעשה **Hash חד-כיווני** (PBKDF2 + Salt), עם יכולת אימות:

- **יצירת Hash (PBKDF2 + salt + פורמט שמור ב‑DB/XML)**  
  [`BL/Helpers/SecurityAndSalary.cs#L61-L70`](BL/Helpers/SecurityAndSalary.cs#L61-L70)

- **אימות סיסמה מול Hash**  
  [`BL/Helpers/SecurityAndSalary.cs#L72-L99`](BL/Helpers/SecurityAndSalary.cs#L72-L99)

- **הבטחת סיסמת מנהל התחלתית / מיגרציה ל‑Hash אם צריך**  
  [`BL/Helpers/SecurityAndSalary.cs#L119-L141`](BL/Helpers/SecurityAndSalary.cs#L119-L141)  
  (נקרא בפועל מתוך `GetConfig`): ראה `BL/Helpers/AdminManager.cs` – חיפוש `EnsureManagerInitialPassword(...)`.

---

## 4) חישוב שכר של שליח

השכר מחושב לפי נתוני ההזמנות של השליח ומוחזר כערך מספרי:

- **לוגיקת חישוב השכר**  
  [`BL/Helpers/SecurityAndSalary.cs#L177-L223`](BL/Helpers/SecurityAndSalary.cs#L177-L223)

- **שימוש: הצגה ברשימת שליחים (`CourierInList.Salary`)**  
  [`BL/Helpers/CourierManager.cs#L35-L55`](BL/Helpers/CourierManager.cs#L35-L55)

---

## 5) שליחת אימייל (מהמנהל לשליחים)

בעת יצירת הזמנה חדשה, יש טריגר שמבצע Notify לשליחים קרובים באמצעות Email:

- **הטריגר בעת יצירת הזמנה**  
  [`BL/Helpers/OrderManager.cs#L154-L192`](BL/Helpers/OrderManager.cs#L154-L192)  
  (חפש את הקריאה: `EmailService.NotifyNewOrderToNearbyCouriers(...)`)

- **מימוש: בחירת שליחים קרובים + שליחת המייל**  
  [`BL/Helpers/EmailService.cs#L105-L127`](BL/Helpers/EmailService.cs#L105-L127)

- **מימוש: שליחה בפועל (`SmtpClient`)**  
  [`BL/Helpers/EmailService.cs#L63-L98`](BL/Helpers/EmailService.cs#L63-L98)

- **הגדרות SMTP דרך Environment Variables**  
  [`BL/Helpers/EmailService.cs#L238-L262`](BL/Helpers/EmailService.cs#L238-L262)  
  משתנים בשימוש: `TALBAZ_SMTP_HOST`, `TALBAZ_SMTP_PORT`, `TALBAZ_SMTP_SSL`, `TALBAZ_SMTP_USER`, `TALBAZ_SMTP_PASS`, `TALBAZ_SMTP_FROM`, וגם `TALBAZ_COURIER_INBOX`, `TALBAZ_NOTIFY_RADIUS_KM`.

---

## 6) תכונת סיסמה בשכבת DAL (מנהל + שליח)

### מנהל (Config)
- **ה‑DAL חושף `bossPassword` דרך IConfig**  
  [`DalFacade/DalApi/IConfig.cs#L7-L14`](DalFacade/DalApi/IConfig.cs#L7-L14)

- **מימוש ב‑DAL XML: קריאה/כתיבה ל‑`data-config.xml`**  
  [`DalXml/Config.cs#L52-L62`](DalXml/Config.cs#L52-L62)

- **אחסון בפועל בקובץ XML (כבר Hash בפורמט PBKDF2$...)**  
  [`xml/data-config.xml#L8-L12`](xml/data-config.xml#L8-L12)

### שליח (DO.Courier)
- **Property של Password ב‑Entity**  
  [`DalFacade/DO/Courier.cs#L40-L47`](DalFacade/DO/Courier.cs#L40-L47)

- **שמירה/טעינה ל‑XML (DAL XML implementation)**  
  [`DalXml/CourierImplementation.cs#L17-L39`](DalXml/CourierImplementation.cs#L17-L39)

---

## 7) Data Binding מלא במסכי התצוגה (PL)

ב‑PL יש שימוש ב‑Binding כמעט בכל מסכי התצוגה (רשימות/פרטים), כולל `ItemsSource`, `SelectedItem`, ו‑TwoWay לעדכון טפסים.

קבצים מרכזיים (דוגמאות):
- רשימת שליחים: [`PL/Courier/CourierListWindow.xaml`](PL/Courier/CourierListWindow.xaml)
- חלון שליח (פרטים/עריכה): [`PL/Courier/CourierWindow.xaml`](PL/Courier/CourierWindow.xaml)
- אזור שליח / דשבורד: [`PL/CourierDashboard/CourierAreaWindow.xaml`](PL/CourierDashboard/CourierAreaWindow.xaml)
- היסטוריית שליח: [`PL/CourierDashboard/CourierHistoryWindow.xaml`](PL/CourierDashboard/CourierHistoryWindow.xaml)
- בחירת הזמנה לשליח: [`PL/CourierDashboard/SelectOrderWindow.xaml`](PL/CourierDashboard/SelectOrderWindow.xaml)
- רשימת הזמנות: [`PL/Order/OrderListWindow.xaml`](PL/Order/OrderListWindow.xaml)
- חלון הזמנה (פרטים/עריכה): [`PL/Order/OrderWindow.xaml`](PL/Order/OrderWindow.xaml)

---

## 8) בהזנת סיסמה מופיעות כוכביות

במסך Log In נעשה שימוש ב‑`PasswordBox` (ולא TextBox) – ולכן המשתמש רואה כוכביות/נקודות במקום הטקסט:

- **PasswordBox + Binding לסיסמה (באמצעות Attached Property)**  
  [`PL/LoginWindow.xaml#L225-L233`](PL/LoginWindow.xaml#L225-L233)

- **Helper שמאפשר Binding ל‑PasswordBox (WPF)**  
  [`PL/PasswordBoxHelper.cs#L1-L68`](PL/PasswordBoxHelper.cs#L1-L68)

---

## 9) מקש ENTER ב‑Log In

הוגדר כפתור ההתחברות כ‑Default Button (`IsDefault="True"`), ולכן לחיצה על ENTER מפעילה את הפעולה:

- **הגדרת כפתור ברירת מחדל**  
  [`PL/LoginWindow.xaml#L240-L243`](PL/LoginWindow.xaml#L240-L243)

