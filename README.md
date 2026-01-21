# README – מימוש תוספות (כולל Enter ב-Login)

הקישורים הם בסגנון `path#Lx-Ly` ומתאימים להצגה ב-GitHub/IDE שמזהה לינקים כאלה.

## תוספות לפי הטבלה

### 1) סיסמה ראשונית למנהל + שינוי סיסמה

- מימוש: [BL/Helpers/SecurityAndSalary.cs#L23-L29](BL/Helpers/SecurityAndSalary.cs#L23-L29) (קבוע)

- מימוש: [BL/Helpers/SecurityAndSalary.cs#L116-L122](BL/Helpers/SecurityAndSalary.cs#L116-L122) (יצירה/מיגרציה של סיסמה ראשונית)

- שימושים: [BL/Helpers/AdminManager.cs#L303-L309](BL/Helpers/AdminManager.cs#L303-L309), [BL/Helpers/AdminManager.cs#L343-L349](BL/Helpers/AdminManager.cs#L343-L349)


### 2) בדיקת חוזק סיסמה

- מימוש: [BL/Helpers/SecurityAndSalary.cs#L35-L66](BL/Helpers/SecurityAndSalary.cs#L35-L66)

- שימושים: [BL/Helpers/SecurityAndSalary.cs#L58-L64](BL/Helpers/SecurityAndSalary.cs#L58-L64) (נכנס כחלק מההאשטה), [BL/Helpers/CourierManager.cs#L485-L491](BL/Helpers/CourierManager.cs#L485-L491) (דרך HashPassword), [BL/Helpers/AdminManager.cs#L343-L349](BL/Helpers/AdminManager.cs#L343-L349)


### 3) האשטת סיסמה (PBKDF2 + salt) + אימות

- מימוש: [BL/Helpers/SecurityAndSalary.cs#L58-L64](BL/Helpers/SecurityAndSalary.cs#L58-L64), [BL/Helpers/SecurityAndSalary.cs#L69-L75](BL/Helpers/SecurityAndSalary.cs#L69-L75)

- שימושים: [BL/Helpers/CourierManager.cs#L318-L324](BL/Helpers/CourierManager.cs#L318-L324), [BL/Helpers/CourierManager.cs#L485-L491](BL/Helpers/CourierManager.cs#L485-L491), [BL/Helpers/AdminManager.cs#L343-L349](BL/Helpers/AdminManager.cs#L343-L349)


### 4) חישוב שכר שליח

- מימוש: [BL/Helpers/SecurityAndSalary.cs#L174-L180](BL/Helpers/SecurityAndSalary.cs#L174-L180)

- שימושים: [BL/Helpers/CourierManager.cs#L14-L65](BL/Helpers/CourierManager.cs#L14-L65) (ממלא Salary)


### 5) שליחת אימייל

- מימוש (שירות): [BL/Helpers/EmailService.cs#L102-L108](BL/Helpers/EmailService.cs#L102-L108), [BL/Helpers/EmailService.cs#L126-L132](BL/Helpers/EmailService.cs#L126-L132), [BL/Helpers/EmailService.cs#L145-L151](BL/Helpers/EmailService.cs#L145-L151)

- שימושים (נקודות קריאה): [BL/Helpers/OrderManager.cs#L151-L157](BL/Helpers/OrderManager.cs#L151-L157), [BL/Helpers/OrderManager.cs#L271-L390](BL/Helpers/OrderManager.cs#L271-L390), [BL/Helpers/OrderManager.cs#L195-L201](BL/Helpers/OrderManager.cs#L195-L201)


### 6) תבניות סיסמה (PasswordBox + Binding)

- מימוש (Attached DP): [PL/PasswordBoxHelper.cs#L5-L33](PL/PasswordBoxHelper.cs#L5-L33)

- שימושים ב-XAML: `LoginWindow.xaml`, `MainWindow.xaml`, `CourierAreaWindow.xaml`, `CourierWindow.xaml`


### 7) Data Binding מלא (רשימת הזמנות)

- מימוש Binding ב-XAML: [PL/Order/OrderListWindow.xaml#L37-L71](PL/Order/OrderListWindow.xaml#L37-L71)

- מימוש לוגיקה/DPs: [PL/Order/OrderListWindow.xaml.cs#L130-L264](PL/Order/OrderListWindow.xaml.cs#L130-L264)


### 8) לא לחשוף סיסמא (רק כוכביות / מחרוזת ריקה)

- מימוש: [BL/Helpers/AdminManager.cs#L303-L309](BL/Helpers/AdminManager.cs#L303-L309) (מחזיר BossPassword="")

- מימוש: [BL/Helpers/CourierManager.cs#L14-L65](BL/Helpers/CourierManager.cs#L14-L65) (מחזיר Password="")


### 9) Enter ב-Login

- מימוש: [PL/LoginWindow.xaml#L8-L14](PL/LoginWindow.xaml#L8-L14) + [PL/LoginWindow.xaml.cs#L68-L74](PL/LoginWindow.xaml.cs#L68-L74)

- מה זה עושה: לחיצה על Enter מכל מקום בחלון מפעילה את `Login_Click`.
