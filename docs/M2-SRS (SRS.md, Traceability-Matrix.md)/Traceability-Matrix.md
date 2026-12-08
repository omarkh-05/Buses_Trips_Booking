# مصفوفة تتبع المتطلبات (Requirements Traceability Matrix)
## نظام حجز رحلات الباصات – المرحلة M2

ربط كل متطلب في [SRS.md](SRS.md) بملف ودالة فعلية في المستودع. المسارات نسبية إلى جذر المستودع.
الاختصارات: **BRC** = `BusBookingRestApi/Controllers/BusBookingRestController.cs`، **AUTH** = `BusBookingRestApi/Controllers/AuthController.cs`، **ASB** = `BussinessLayer/AuthServiceBLL.cs`، **BDL** = `DataLayer/BookingsDLL.cs`.
طريقة التحقق: **I** فحص شيفرة، **T** اختبار يدوي عبر Swagger/التطبيق.

## 1. المتطلبات الوظيفية

| المتطلب | الوصف المختصر | الملف | الدالة / العنصر | التحقق |
|---|---|---|---|---|
| FR-01 | تسجيل زبون جديد والتحقق من الحقول وتكرار الهاتف | AUTH؛ ASB | `Register`؛ `RegisterAsync` | I, T |
| FR-02 | تجزئة كلمة المرور بـ BCrypt | ASB | `RegisterAsync` (`BCrypt.HashPassword`) | I |
| FR-03 | تسجيل الدخول والتحقق من كلمة المرور | AUTH؛ ASB | `Login`؛ `LoginAsync` | I, T |
| FR-04 | مطالبات JWT (المعرّف، الهاتف، الدور) والمُصدر والجمهور | ASB | `GenerateAccessToken` | I |
| FR-05 | Refresh Token في كوكي HttpOnly لمدة 7 أيام | AUTH؛ ASB | `Login` (`Response.Cookies.Append`)؛ `GenerateRefreshToken` | I, T |
| FR-06 | تجديد الجلسة وتدوير التوكن | AUTH؛ ASB | `Refresh`؛ `RefreshAsync(string, string)` | I, T |
| FR-07 | تسجيل الخروج وإلغاء التوكن | AUTH؛ ASB | `Logout`؛ `LogoutAsync` | I, T |
| FR-08 | عرض الملف الشخصي مع سياسة المالك/المدير | BRC؛ `BusBookingRestApi/Authorization/ClientOwnerOrAdminHandler.cs` | `GetProfile`؛ `HandleRequirementAsync` | I, T |
| FR-09 | تعديل الملف الشخصي | BRC؛ `BussinessLayer/CustomersBLL.cs` | `UpdateProfile`؛ `UpdateProfileWithImage` | I, T |
| FR-10 | التحقق من امتداد الصورة وحجمها (5MB) وحفظها | `BussinessLayer/Helper/ClsHelper.cs` | `ImageHelper.SaveImageAsync` | I |
| FR-11 | عرض صورة الزبون | BRC | `GetCustomerImage` | I, T |
| FR-12 | عرض جميع الرحلات | BRC؛ `BussinessLayer/TripBLL.cs`؛ `DataLayer/TripDLL.cs` | `GetTrips`؛ `GetTripDTOs`؛ `GetAllDTOTrips` | I, T |
| FR-13 | عرض الرحلات المحلية | BRC؛ `TripBLL.cs`؛ `TripDLL.cs` | `GetNationaTrips`؛ `GetNationalTripsName` | I, T |
| FR-14 | عرض الرحلات الدولية | BRC؛ `TripBLL.cs`؛ `TripDLL.cs` | `GetInternationalTrips`؛ `GetInterNationalTripsName` | I, T |
| FR-15 | أوقات الرحلة بصيغة HH:mm | BRC؛ `BussinessLayer/TripTimesBLL.cs`؛ `DataLayer/TripTimesDLL.cs` | `GetAllTripTimes`؛ `GetTripTimesByTripIdAsync` | I, T |
| FR-16 | معرّف الرحلة من اسمها | BRC؛ `TripBLL.cs` | `GetTripIdByName` | I, T |
| FR-17 | تفاصيل الرحلة بالاسم (Admin) | BRC؛ `TripDLL.cs` | `GetTripDTOByName` | I, T |
| FR-18 | حساب الكلفة الإجمالية (الطفل 50%) | BRC؛ `BussinessLayer/BookingsBLL.cs` | `GetTotalTripAmount`؛ `CalculateTotalAmount` | I, T |
| FR-19 | إنشاء حجز مع تذاكر ودفعة | BRC؛ `BookingsBLL.cs` | `BookFromClient`؛ `SaveCompleteAsync` | I, T |
| FR-20 | ذرّية الحجز (Transaction) | BDL | `SaveBookingWithTicketsAndPaymentAsync` (`BeginTransactionAsync`/`CommitAsync`) | I |
| FR-21 | خصم المقاعد ورفض الزيادة | BDL | `SaveBookingWithTicketsAndPaymentAsync` (`AvailableSeats`) | I, T |
| FR-22 | تسجيل الدفعة وضبط `PaymentStatus` | BDL | `SaveBookingWithTicketsAndPaymentAsync` | I |
| FR-23 | عرض حجوزات الزبون | BRC؛ `BookingsBLL.cs`؛ BDL | `GetAllBooksForCustomer`؛ `GetAllBooksDTOForCustomer` | I, T |
| FR-24 | عرض تذاكر حجز مع التحقق من الملكية | BRC؛ `BussinessLayer/TicketsBLL.cs`؛ `DataLayer/TicketsDLL.cs`؛ BDL | `GetTicketsForBooking`؛ `GetTicketByBookingId`؛ `IsBookingOwnedByCustomer` | I, T |
| FR-25 | المقاعد المحجوزة في رحلة | BRC؛ `TicketsBLL.cs`؛ `TicketsDLL.cs` | `GetBookedSeats`؛ `AllBookedSeats` | I, T |
| FR-26 | تحديث إحصاءات الزبون | `BookingsBLL.cs` | `UpdateCustomerStats` | I |
| FR-27 | الدول واسم الدولة | BRC؛ `BussinessLayer/CustomerCountriesBLL.cs`؛ `DataLayer/CustomerCountriesDLL.cs` | `GetCountries`؛ `GetCountrNameById`؛ `GetCountryNameById` | I, T |
| FR-28 | تسجيل الدخول والتسجيل من التطبيق مع التحقق | `ClientBusesBooking/Forms/Customer/UserControlls/LoginUC.cs`؛ `SignupUC.cs` | `btnLogin_Click`؛ `Validation`؛ `PassStrength` | I, T |
| FR-29 | تذكّر بيانات الدخول | `ClientBusesBooking/Forms/Customer/Classes/CustomerSession.cs` | `RememberFullameAndPassword`؛ `GetStoredCredential` | I |
| FR-30 | استعراض الرحلات | `ClientBusesBooking/Forms/Trip/frmAllTrips.cs` | `LoadTripsAsync`؛ `SetupDataGridAsync` | I, T |
| FR-31 | اختيار الرحلة وعدد الركاب والدفع | `ClientBusesBooking/Forms/Booking/frmBookATrip.cs` | `LoadTripsInComboBox`؛ `Validation`؛ `PassengerCount`؛ `btnSearch_Click` | I, T |
| FR-32 | اختيار المقاعد وتعطيل المحجوز | `ClientBusesBooking/Forms/Booking/frmChairs.cs`؛ `UserControlls/BigBusSeatsUC.cs` | `btnContinue_Click`؛ `GetBookedSeatsOnTrip` | I, T |
| FR-33 | بيانات الركاب وتأكيد الحجز وإنشاء QR | `ClientBusesBooking/Forms/Booking/frmTicketsInfo.cs`؛ `UserControlls/TicketInfoUC.cs` | `btnConfirmTheBook_Click`؛ `ConfirmBooking`؛ `CollectTickets`؛ `GetTicketObject` | I, T |
| FR-34 | عرض الحجوزات في الملف الشخصي | `ClientBusesBooking/Forms/Customer/frmCustomerInfo.cs` | `LoadBooksAsync`؛ `SetupDataGridAsync` | I, T |
| FR-35 | (سياق) النسخ الاحتياطي | `BusBookingBackupService/Worker.cs` | `DataBaseWorkerService.BackupDatabase` | I |

## 2. المتطلبات غير الوظيفية

| المتطلب | الوصف المختصر | الملف | العنصر | التحقق |
|---|---|---|---|---|
| NFR-01 | تحقق JWT (المُصدر، الجمهور، العمر، التوقيع) | `BusBookingRestApi/Program.cs` | `AddJwtBearer` / `TokenValidationParameters` | I, T |
| NFR-02 | سر التوقيع من الإعدادات | `Program.cs`؛ ASB | `BusBooking_JWT_Key` | I |
| NFR-03 | مدة التوكنات (30 دقيقة / 7 أيام) | ASB | `GenerateAccessToken`؛ `LoginAsync` | I |
| NFR-04 | تحديد معدل الطلبات 5 لكل دقيقتين | `Program.cs`؛ AUTH | `AddRateLimiter` / `AuthLimiter`؛ `[EnableRateLimiting]` | I, T |
| NFR-05 | تجزئة كلمة المرور والتوكن | ASB | `BCrypt.HashPassword` / `Verify` | I |
| NFR-06 | أدوار وسياسة المالك/المدير | `Program.cs`؛ `Authorization/*.cs`؛ BRC | `AddAuthorization`؛ `ClientOwnerOrAdminHandler`؛ `[Authorize(Roles="Admin")]` | I, T |
| NFR-07 | عدم تخزين كلمة المرور صريحة محلياً (الوضع الحالي D-06) | `CustomerSession.cs` | `RememberFullameAndPassword` | I |
| NFR-08 | سياسة CORS | `Program.cs` | `AddCors` / `BusBookingApiCorsPolicy` | I |
| NFR-09 | إعدادات كوكي التجديد | AUTH | `CookieOptions` | I |
| NFR-10 | زمن استجابة ≤ 2 ثانية (هدف معتمد) | — | يُقاس في M4/M5 | T |
| NFR-11 | async وتعطيل الزر أثناء الحجز | `frmTicketsInfo.cs` | `btnConfirmTheBook_Click` | I |
| NFR-12 | رسائل وأيقونات خطأ | `ClientBusesBooking/Custom Controls/MessageBox2.cs`؛ `SignupUC.cs` | `MessageBox2.Show`؛ `errorProvider1` | I |
| NFR-13 | واجهة بنصوص عربية/إنجليزية | `LoginUC.cs`؛ `frmTicketsInfo.cs` | رسائل `MessageBox2` | I |
| NFR-14 | بنية طبقية وحقن اعتماديات | `Program.cs`؛ مشاريع الحل | `AddScoped<ICustomersBLL..>` | I |
| NFR-15 | Swagger مع مخطط Bearer | `Program.cs` | `AddSwaggerGen` / `UseSwaggerUI` | I, T |
| NFR-16 | Migrations | `DataLayer/Migrations/` | ملفات Migration | I |
| NFR-17 | تسجيل الأخطاء في EventLog | BDL؛ `TicketsDLL.cs` | `WriteEventLog` | I |
| NFR-18 | سلامة الحجز (لا بيانات جزئية) | BDL | `SaveBookingWithTicketsAndPaymentAsync` | I |
| NFR-19 | منصة التشغيل | `*.csproj` | `TargetFramework` | I |

## 3. ملخص التغطية

- المتطلبات الوظيفية: 35 (34 ضمن النطاق + FR-35 سياقي).
- المتطلبات غير الوظيفية: 19.
- **المجموع: 54 متطلباً مرتبطاً بشيفرة فعلية** (الحد الأدنى المطلوب: 20)، وجميعها معتمدة (NFR-10 هدف معتمد يُقاس في M4/M5).
- الفروقات الموثقة D-01..D-10 مفصّلة في القسم 7 من SRS.
