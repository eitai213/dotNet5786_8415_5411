# README – תוספות לפי הטבלה (מעודכן)

> פורמט:  
> **קובץ** = רק שם קובץ (ללא נתיב) • **פונקציה** = שם הפונקציה שמממשת את התוספת • **(שימושים)** = באילו קבצים/פונקציות משתמשים בתוספת.

---

## 1) סיסמא ראשונית על ידי המנהל לשליח
- **SecurityAndSalary.cs** – `HashPassword(string plain)`  
  (משתמשים בזה ב־**CourierManager.cs** → `AddCourier(int requesterId, Courier courier)` כדי לשמור את הסיסמה הראשונית של השליח כ־Hash)
- **CourierManager.cs** – `AddCourier(int requesterId, Courier courier)`  
  (הסיסמה הראשונית נדרשת שם: אם `courier.Password` ריק → נזרקת שגיאה)

---

## 2) בדיקה שהסיסמא חזקה (שליח וגם מנהל)
- **SecurityAndSalary.cs** – `EnsureStrongPasswordOrThrow(string? password)`  
  (משתמשים בזה בתוך **SecurityAndSalary.cs** → `HashPassword(string plain)`)
- **SecurityAndSalary.cs** – `HashPassword(string plain)`  
  (משתמשים בזה ב־**AdminManager.cs** → `SetConfig(BO.Config configuration)` וגם ב־**CourierManager.cs** → `AddCourier(...)` / `ChangePassword(...)`)

---

## 3) הצפנה/האשטת הסיסמא (שליח וגם מנהל)
- **SecurityAndSalary.cs** – `HashPassword(string plain)`  
  (משתמשים בזה ב־**AdminManager.cs** → `SetConfig(...)` וגם ב־**CourierManager.cs** → `AddCourier(...)` / `ChangePassword(...)`)
- **SecurityAndSalary.cs** – `VerifyPassword(string plain, string stored)`  
  (משתמשים בזה ב־**CourierManager.cs** → `Login(int id, string password, bool isManager)` וגם ב־`ChangePassword(...)`)

---

## 4) חישוב שכר של שליח
- **SecurityAndSalary.cs** – `CalculateCourierSalary(IDal dal, int courierId)`  
  (משתמשים בזה ב־**CourierManager.cs** → `GetCourier(int requesterId, int courierId)` וגם בתוך `GetCourierList(...)`)

---

## 5) שליחת אימייל (מהמנהל לשליחים)
- **EmailService.cs** – `NotifyNewOrderToNearbyCouriers(BO.Order order)`  
  (משתמשים בזה ב־**OrderManager.cs** → `AddOrder(int requesterId, BO.Order order)`)
- **EmailService.cs** – `NotifyCourierAssignedToOrder(BO.Order order, BO.Courier courier)`  
  (משתמשים בזה ב־**OrderManager.cs** → `AssignOrderToCourier(...)` / `AssignOrderToCourierAsync(...)`)
- **EmailService.cs** – `NotifyCourierOrderCancelled(BO.Order order, BO.Courier courier)`  
  (משתמשים בזה ב־**OrderManager.cs** → `CancelOrder(int requesterId, int orderId)`)

---

## 6) עיצובים (צד שלישי)
לא נמצאה ספריית UI צד-שלישי (NuGet) בפרויקט. העיצוב נעשה באמצעות Styles/Resources ב-XAML.
- **LoginWindow.xaml** – *(אין פונקציה; Style Keys לדוגמה: `ModernTextBoxStyle`, `ModernPasswordBoxStyle`, `PrimaryButtonStyle`)*
- **App.xaml** – *(אם קיים אצלך Styles גלובלי; בפרויקט הזה רוב העיצוב מרוכז ב־LoginWindow.xaml)*

---

## 7) תכנות סיסמא (גם מנהל וגם שליחים)
- **CourierManager.cs** – `ChangePassword(int courierId, string oldPassword, string newPassword)`  
  (נקרא דרך **CourierImplementation.cs** → `ChangePassword(...)`; בצד UI יש מסך/פעולה שמפעילה את זה לפי הממשק)
- **AdminManager.cs** – `SetConfig(BO.Config configuration)`  
  (משתמשים בזה ב־**MainWindow.xaml.cs** → `Update_Click(...)` לאחר שמכניסים `NewBossPassword`)

---

## 8) מלא Data Binding
- **OrderListWindow.xaml.cs** – `OnFiltersChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)`  
  (משתמשים בזה דרך DependencyProperties של פילטרים: `SelectedStatus`, `SelectedOrderType`, `SelectedOrderSortField`)
- **OrderListWindow.xaml.cs** – `RefreshList()`  
  (משתמשים בזה מתוך `OnFiltersChanged(...)` וגם מתוך `listObserver()`)
- **OrderListWindow.xaml** – *(אין פונקציה; Binding ב-XAML ל־`Orders`, `SelectedOrder`, `OrderStatuses` וכו׳)*

---

## 9) הזנת סיסמא מופיע כוכביות ולא הסיסמא עצמה
- **LoginWindow.xaml** – *(אין פונקציה; שימוש ב־`PasswordBox` שברירת המחדל שלו מציגה כוכביות)*
- **AdminManager.cs** – `GetConfig()`  
  (מחזיר `BossPassword = ""` כדי לא לחשוף את הסיסמה)
- **CourierManager.cs** – `GetCourier(int requesterId, int courierId)`  
  (מחזיר `Password = ""` כדי לא לחשוף את הסיסמה)

---

## 10) מקש ENTER ב-Log In
ב־WPF הדרך הכי פשוטה היא להגדיר **כפתור ברירת מחדל**:
- **LoginWindow.xaml** – על כפתור ההתחברות:
  - *(אין פונקציה; Property)* `IsDefault="True"`

בפרויקט שלך זה כבר מופיע על כפתור ה־Log in, ולכן **ENTER אמור לעבוד** כל עוד הפוקוס בתוך החלון (למשל TextBox/PasswordBox).

אם בכל זאת תרצה פתרון “חד-משמעי” גם במקרים חריגים:
- להוסיף ב־**LoginWindow.xaml**: `PreviewKeyDown="LoginWindow_PreviewKeyDown"`
- ולהוסיף ב־**LoginWindow.xaml.cs** פונקציה `LoginWindow_PreviewKeyDown(...)` שמפעילה `Login_Click(...)` כשמזהים `Key.Enter`.

