KOKO
# dotNet5786_8415_5411
Mini Project
BULL world from laww..



## Stage 6 – Additions Index (Part 1)

### Security + Passwords + Salary
- `BL/Helpers/SecurityAndSalary.cs`
  - `EnsureStrongPasswordOrThrow(password)` – password strength validation
  - `HashPassword(plain)` – PBKDF2 hashing (salt + iterations)
  - `VerifyPassword(plain, stored)` – verify hashed/legacy passwords
  - `EnsureManagerInitialPassword(dal)` – initial manager password + migration
  - `GenerateInitialCourierPassword()` – optional initial password generator
  - `CalculateCourierSalary(dal, courierId)` – courier salary calculation

### Integration points
- `BL/Helpers/AdminManager.cs`
  - `GetConfig()` – calls `EnsureManagerInitialPassword`, does not expose boss hash
  - `SetConfig()` – hashes new boss password (if provided)

- `BL/Helpers/CourierManager.cs`
  - `Login()` – verifies hashed passwords + migrates legacy plain passwords
  - `AddCourier()` – requires strong password, stores hashed password
  - `UpdateCourier()` – keeps existing hash if empty, hashes if updated
  - `ChangePassword()` – courier can change password with strength validation

- `BL/BlApi/ICourier.cs`
  - `ChangePassword(...)` – new API function

- `BL/BlImplementation/CourierImplementation.cs`
  - implements `ChangePassword(...)`

- `BL/BO/Courier.cs`, `BL/BO/CourierInList.cs`
  - added `Salary` property (for full databinding in PL)
