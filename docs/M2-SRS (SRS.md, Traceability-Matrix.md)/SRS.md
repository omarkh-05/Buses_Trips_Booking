# وثيقة متطلبات البرمجيات (SRS)
## نظام حجز رحلات الباصات – Buses Trips Booking

| البند | التفاصيل |
|---|---|
| المساق | توثيق البرمجيات – مشروع (PBL) |
| مدرس المساق | الدكتور علي خلف خريسات |
| المرحلة | M2 – وثيقة متطلبات البرمجيات |
| المعيار المرجعي | ISO/IEC/IEEE 29148 (هندسة المتطلبات) |
| رقم الإصدار | 1.0 |
| تاريخ التسليم | 08/12/2026 |
| المستودع | https://github.com/omarkh-05/Buses_Trips_Booking |
| الفريق | عمر خالد حامد (قائد الفريق) – أيسر المواجدة – إبراهيم حسن |

> **منهجية الوثيقة:** كل متطلب في هذه الوثيقة مستخرج من الشيفرة الفعلية في المستودع، ومرتبط بملف ودالة محددة في [مصفوفة التتبع](Traceability-Matrix.md). لم تُدرج أي وظيفة غير موجودة. وحيث يختلف سلوك تطبيق الزبون عن سلوك الـ API الحالي سُجّل الفرق صراحةً في القسم 7 (فروقات موثقة) ولم يُخفَ.

<div style="page-break-after:always"></div>

## جدول المحتويات

1. المقدمة
2. الوصف العام للنظام
3. الواجهات الخارجية
4. المتطلبات الوظيفية (FR)
5. المتطلبات غير الوظيفية (NFR)
6. نموذج البيانات والقيود
7. فروقات موثقة بين المكونات (Known Discrepancies)
8. افتراضات وقيود وتبعيات
9. معايير القبول والتحقق
10. الملحقات

---

## 1. المقدمة

### 1.1 الغرض
تحدد هذه الوثيقة ما يفعله نظام **Buses Trips Booking** وما يجب أن يتصف به، وتوثق متطلباته الوظيفية وغير الوظيفية بصورة مرقمة وقابلة للتتبع إلى الشيفرة، وفق هيكل المعيار ISO/IEC/IEEE 29148. الجمهور المستهدف: مدرس المساق، وأعضاء الفريق (لمراحل M3–M5)، وأي مطور جديد.

### 1.2 النطاق
النظام لإدارة وحجز رحلات الباصات (محلية ودولية) ويتكون من:

| المكون | الوصف | ضمن نطاق هذه الوثيقة |
|---|---|---|
| `BusBookingRestApi` | واجهة REST على ASP.NET Core (.NET 9) بـ JWT وأدوار | نعم (أساسي) |
| `BussinessLayer` / `DataLayer` / `ModelsLayer` | طبقات المنطق والبيانات والنماذج (EF Core + SQL Server) | نعم |
| `ClientBusesBooking` | تطبيق WinForms للزبون | نعم |
| `BusesBooking` (Admin) | تطبيق WinForms للإدارة | خارج النطاق (سياق فقط، حسب M1) |
| `BusBookingBackupService` | خدمة Windows للنسخ الاحتياطي | خارج النطاق (تُذكر في القيود فقط) |

### 1.3 التعاريف والمختصرات

| المصطلح | المعنى |
|---|---|
| FR / NFR | متطلب وظيفي / غير وظيفي |
| JWT | JSON Web Token لتوثيق المستخدم |
| BLL / DLL | طبقة المنطق (BussinessLayer) / طبقة البيانات (DataLayer) |
| DTO | كائن نقل البيانات بين الواجهة والتطبيق |
| Client | مستخدم بدور `Client` (الزبون) |
| Admin | مستخدم بدور `Admin` |

### 1.4 المراجع
- ISO/IEC/IEEE 29148:2018 – Requirements engineering.
- شيفرة المستودع (الفرع الرئيسي، وقت إعداد الوثيقة).
- وثائق M1: خطة التوثيق وتحليل الفجوة.

### 1.5 نظرة عامة على الوثيقة
القسم 2 يصف النظام عموماً، والقسم 3 الواجهات، والأقسام 4 و5 المتطلبات، والقسم 6 البيانات، والقسم 7 الفروقات الموثقة، والقسم 9 معايير القبول.

---

## 2. الوصف العام للنظام

### 2.1 منظور المنتج
النظام مبني بثلاث طبقات (Models / Data / Business) مشتركة بين الواجهة البرمجية (REST) وتطبيقات سطح المكتب. يتصل تطبيق الزبون بالـ API عبر HTTPS (العنوان الأساسي المعرّف في الشيفرة: `https://localhost:7018/`) عن طريق `HttpClientHelper`، ويصل الـ API إلى قاعدة بيانات SQL Server (`Buses_BookingSystem`) عبر Entity Framework Core (`AppDbContext`).

```
ClientBusesBooking (WinForms)  --HTTPS/JSON-->  BusBookingRestApi
                                                   |
                                      BussinessLayer -> DataLayer -> SQL Server
```

### 2.2 وظائف النظام (ملخص)
1. إنشاء حساب زبون وتسجيل الدخول وتجديد الجلسة وتسجيل الخروج.
2. إدارة الملف الشخصي للزبون (بما فيه الصورة).
3. استعراض الرحلات (الكل، المحلية، الدولية) وأوقاتها وتفاصيلها.
4. حساب كلفة الحجز حسب فئات الركاب.
5. إنشاء حجز مع تذاكر ودفعة في عملية واحدة، وحجز المقاعد.
6. استعراض حجوزات الزبون وتذاكرها والمقاعد المحجوزة في رحلة.
7. تحديث إحصاءات الزبون (المبلغ المنفق، المسافة، الدول المزارة).

### 2.3 فئات المستخدمين

| الفئة | الوصف | الصلاحيات |
|---|---|---|
| زائر (غير موثق) | مستخدم دون توكن | التسجيل، الدخول، استعراض الرحلات والدول والمقاعد المحجوزة وحساب الكلفة |
| Client | زبون موثق (الدور المخزن عند التسجيل: `Client`) | الملف الشخصي، الحجز، حجوزاته وتذاكره |
| Admin | مدير | كل ما سبق، إضافة إلى تفاصيل الرحلة بالاسم (`GetTripDTOByName`) والوصول إلى أي ملف شخصي حسب سياسة `ClientOwnerOrAdmin` |

### 2.4 بيئة التشغيل
- .NET 9، ASP.NET Core، Entity Framework Core، SQL Server.
- تطبيق الزبون: Windows Forms (نظام Windows).
- مفتاح توقيع JWT يُقرأ من الإعداد `BusBooking_JWT_Key` وليس مضمناً في الشيفرة.
- Swagger UI مفعّل في بيئة التطوير فقط.

### 2.5 القيود العامة
- ربط التطبيق بالـ API عبر عنوان ثابت في `HttpClientHelper` (انظر NFR-14).
- الأنظمة المطلوبة للتشغيل: SQL Server وملف `appsettings.json` وسر JWT.

### 2.6 حالات الاستخدام الرئيسية (Use Cases)

> مستخرجة من تسلسل الاستدعاءات الفعلي في تطبيق الزبون والـ API، وكل حالة مرتبطة بالمتطلبات المذكورة.

**UC-01 – إنشاء حساب وتسجيل الدخول** (FR-01..FR-07، FR-28)
- *الفاعل:* زائر. *الشرط المسبق:* رقم هاتف غير مسجل سابقاً.
- *المسار الأساسي:* (1) يملأ الزائر نموذج التسجيل ويختار الدولة. (2) يتحقق النظام من الحقول ويجزئ كلمة المرور بـ BCrypt وينشئ الحساب بدور `Client`. (3) يدخل الزبون برقم الهاتف وكلمة المرور. (4) يُصدر النظام Access Token وكوكي Refresh Token.
- *المسارات البديلة:* حقل ناقص ← "Invalid data"؛ هاتف مكرر ← رفض؛ بيانات دخول خاطئة ← 404 "Invalid credentials"؛ أكثر من 5 محاولات خلال دقيقتين ← 429.
- *الشرط اللاحق:* جلسة صالحة 30 دقيقة قابلة للتجديد 7 أيام.

**UC-02 – استعراض الرحلات** (FR-12..FR-16، FR-30)
- *الفاعل:* زائر أو زبون. *المسار:* (1) يطلب قائمة الرحلات (الكل / المحلية / الدولية). (2) يعرض النظام الرحلات بالسعر والمقاعد المتاحة والأوقات. *بديل:* لا رحلات ← 404 ورسالة للمستخدم.

**UC-03 – حجز رحلة** (FR-18..FR-22، FR-31..FR-33)
- *الفاعل:* زبون موثق. *الشرط المسبق:* توكن صالح وتوفر مقاعد.
- *المسار الأساسي:* (1) يختار الزبون الرحلة وعدد البالغين والأطفال وذوي الإعاقة وطريقة الدفع. (2) يحسب النظام الكلفة (الطفل بنصف السعر). (3) يحمّل التطبيق المقاعد المحجوزة ويعطلها في الخريطة، ويختار الزبون مقاعد بعدد الركاب تماماً. (4) يدخل بيانات كل راكب ويؤكد الحجز بعد رؤية الكلفة. (5) يُنشئ النظام الحجز والتذاكر (مع QR فريد) ويخصم المقاعد ويسجل الدفعة في معاملة واحدة ويعيد 201.
- *بدائل:* مقاعد غير كافية ← فشل وإلغاء كامل؛ مقاعد مختارة لا تطابق عدد الركاب ← رسالة "Please select all seats"؛ بيانات ناقصة ← 400.

**UC-04 – استعراض الحجوزات والتذاكر** (FR-23، FR-24، FR-34)
- *الفاعل:* زبون موثق. *المسار:* يطلب حجوزاته ثم تذاكر حجز معين. *بديل:* حجز لا يخصه ← 403.

**UC-05 – إدارة الملف الشخصي** (FR-08..FR-11، FR-26)
- *الفاعل:* زبون موثق. *المسار:* يعرض ملفه (فيحدَّث المبلغ المنفق والمسافة والدول المزارة من الحجوزات المكتملة)، ثم يعدّل بياناته ويرفع صورة (حتى 5MB وبامتدادات صور معتمدة).

**UC-06 – تجديد الجلسة وتسجيل الخروج** (FR-06، FR-07)
- *الفاعل:* زبون. *المسار:* يطلب تجديداً قبل انتهاء الوصول فيستلم توكنين جديدين؛ عند الخروج يُلغى الـ Refresh Token ويُحذف الكوكي.

#### تسلسل الحجز (UC-03)

```mermaid
sequenceDiagram
    participant C as ClientBusesBooking
    participant A as BusBookingRestApi
    participant B as BookingsBLL / BookingsDLL
    participant D as SQL Server
    C->>A: GET GetBookedSeats/{tripId}
    A-->>C: أرقام المقاعد المحجوزة
    C->>A: POST BookFromClient (Booking+Tickets+Payment)
    A->>B: SaveCompleteAsync
    B->>D: BEGIN TRANSACTION
    B->>D: INSERT Booking, Tickets
    B->>D: UPDATE Trips.AvailableSeats
    B->>D: INSERT Payment, UPDATE PaymentStatus
    B->>D: COMMIT
    A-->>C: 201 Created
```

---

## 3. الواجهات الخارجية

### 3.1 واجهات المستخدم (تطبيق الزبون)
| النموذج (Form) | الوظيفة |
|---|---|
| `frmLoginPage` + `LoginUC` / `SignupUC` | تسجيل الدخول وإنشاء حساب |
| `MainPage` / `MainPageUC` | الصفحة الرئيسية |
| `frmAllTrips` / `AlLTrips` | عرض الرحلات |
| `frmBookATrip` | اختيار الرحلة وعدد الركاب وطريقة الدفع |
| `frmChairs` + `BigBusSeatsUC` | خريطة المقاعد واختيارها |
| `frmTicketsInfo` + `TicketInfoUC` | إدخال بيانات الركاب وتأكيد الحجز |
| `frmCustomerInfo` | الحجوزات والملف الشخصي |

### 3.2 واجهة برمجية (REST) – نقاط النهاية الفعلية
المسار الأساسي: `api/BusBookingRest` للمتحكم `BusBookingRestController`، و`api/Auth` للمتحكم `AuthController`.

| # | الطريقة | المسار | الصلاحية |
|---|---|---|---|
| 1 | POST | `api/Auth/Login` | عامة + `AuthLimiter` |
| 2 | POST | `api/Auth/Register` | عامة + `AuthLimiter` |
| 3 | POST | `api/Auth/Refresh` | عامة + `AuthLimiter` |
| 4 | POST | `api/Auth/Logout` | عامة (يتطلب كوكي) |
| 5 | GET | `api/BusBookingRest/MyProfile` | `[Authorize]` |
| 6 | PUT | `api/BusBookingRest/UpdateProfile` | `[Authorize]` |
| 7 | GET | `api/BusBookingRest/GetCustomerImage/{fileName}` | عامة |
| 8 | GET | `api/BusBookingRest/GetAllTrips` | عامة |
| 9 | GET | `api/BusBookingRest/GetNationalTrips` | عامة |
| 10 | GET | `api/BusBookingRest/GetInternationalTrips` | عامة |
| 11 | GET | `api/BusBookingRest/GetAllTripTimes/{tripTimeId}` | عامة |
| 12 | GET | `api/BusBookingRest/GetTripName/{TripName}` | عامة |
| 13 | POST | `api/BusBookingRest/GetMoneyAmount` | عامة |
| 14 | GET | `api/BusBookingRest/GetTripDTOByName/{TripName}` | `Admin` |
| 15 | POST | `api/BusBookingRest/BookFromClient` | `[Authorize]` |
| 16 | GET | `api/BusBookingRest/GetAllBooksForCustomer` | `[Authorize]` |
| 17 | GET | `api/BusBookingRest/GetTicketsForBooking/{bookingId}` | `[Authorize]` + ملكية |
| 18 | GET | `api/BusBookingRest/GetBookedSeats/{tripId}` | عامة |
| 19 | GET | `api/BusBookingRest/GetCountries` | عامة |
| 20 | GET | `api/BusBookingRest/GetCountrNameById/{countryId}` | عامة |

(العدد 20 يطابق ما ورد في M1.)

### 3.3 واجهة البيانات
قاعدة SQL Server عبر `AppDbContext` (15 `DbSet`)، وسلسلة الاتصال باسم `Buses_BookingSystem` في `DataLayer/appsettings.json`.

### 3.4 واجهات النظام
- سجل أحداث Windows (`EventLog`) لتسجيل الأخطاء في طبقتي البيانات والمنطق وتطبيق الزبون.
- نظام الملفات: حفظ صور الزبائن في `wwwroot/images/customers`.

---

## 4. المتطلبات الوظيفية (Functional Requirements)

> صيغة كل متطلب: **المعرّف – الوصف – الأولوية** (H عالية / M متوسطة / L منخفضة). المصدر الدقيق لكل متطلب في مصفوفة التتبع.

### 4.1 المصادقة وإدارة الحساب

**FR-01 – تسجيل زبون جديد (H).**
يجب أن يتيح النظام تسجيل زبون جديد عبر `POST api/Auth/Register` بالحقول: الاسم الكامل، رقم الهاتف، البريد (اختياري)، رقم الدولة، تاريخ الميلاد، كلمة المرور. يرفض النظام الطلب (رسالة "Invalid data") إذا كان الاسم أو الهاتف أو كلمة المرور فارغاً أو تاريخ الميلاد غير محدد أو رقم الدولة أقل من 1، أو إذا كان رقم الهاتف مسجلاً مسبقاً. يُخزَّن الحساب بدور `Client` وحالة `IsActive = true`.

**FR-02 – تخزين كلمة المرور بتجزئة آمنة (H).**
يجب أن تُخزَّن كلمة المرور مجزأة بخوارزمية BCrypt ولا تُخزَّن نصاً صريحاً.

**FR-03 – تسجيل الدخول (H).**
يجب أن يقبل النظام رقم الهاتف وكلمة المرور عبر `POST api/Auth/Login`، ويتحقق من كلمة المرور بمقارنة BCrypt. عند النجاح يُصدر **Access Token** (JWT) و**Refresh Token**. عند الفشل يُرجع 404 مع الرسالة "Invalid credentials". إذا كان أي من الحقلين فارغاً يُرجع 400.

**FR-04 – محتوى توكن الوصول (H).**
يحتوي الـ JWT على ثلاث مطالبات: معرّف الزبون (`NameIdentifier`) ورقم الهاتف (`MobilePhone`) والدور (`Role`)، ومُصدره `BusBookingSystem` وجمهوره `BusBookingUsers`.

**FR-05 – تسليم Refresh Token في كوكي محمي (H).**
يُرسل الـ Refresh Token في كوكي باسم `refreshToken` بخاصية `HttpOnly` وصلاحية 7 أيام، ويخزَّن في قاعدة البيانات مجزأً (BCrypt) مع تاريخ الانتهاء.

**FR-06 – تجديد الجلسة (H).**
عبر `POST api/Auth/Refresh` يستقبل رقم الهاتف ويقرأ الـ Refresh Token من الكوكي، ثم يتحقق من: وجود الزبون، وعدم إلغاء التوكن، وعدم انتهائه، ومطابقة التجزئة. عند النجاح يُصدر توكنَي وصول وتجديد جديدين (تدوير التوكن) ويُرجع `AccessToken`. عند الفشل يُرجع 401.

**FR-07 – تسجيل الخروج (M).**
عبر `POST api/Auth/Logout` يتحقق النظام من الـ Refresh Token ثم يسجّل وقت الإلغاء (`RefreshTokenRevokedAt`) ويحذف الكوكي. عند الفشل يُرجع 400 مع "Logout Error Try Again".

**FR-08 – عرض الملف الشخصي (H).**
`GET api/BusBookingRest/MyProfile` يعيد بيانات الزبون المستخرج معرّفه من التوكن، بعد فحص سياسة `ClientOwnerOrAdmin` (المالك أو Admin). يُرجع 400 للتوكن غير الصالح، و403 عند رفض السياسة، و404 إن لم يوجد الزبون.

**FR-09 – تعديل الملف الشخصي (M).**
`PUT api/BusBookingRest/UpdateProfile` (نموذج `multipart/form-data`) يحدّث الاسم الكامل والهاتف والبريد والوصف وصورة الملف الشخصي.

**FR-10 – رفع صورة الملف الشخصي والتحقق منها (M).**
تقبل الصورة بالامتدادات `.jpg .jpeg .png .gif .webp` فقط وبحجم لا يتجاوز 5 ميغابايت، وتُحفظ باسم فريد (GUID) داخل `wwwroot/images/customers`. عند الرفض يُرجع التحديث 400 "Update failed or invalid image".

**FR-11 – عرض صورة الزبون (L).**
`GET api/BusBookingRest/GetCustomerImage/{fileName}` يعيد ملف الصورة بنوع `image/jpeg` أو 404 إن لم يوجد.

### 4.2 استعراض الرحلات

**FR-12 – عرض جميع الرحلات (H).**
`GET GetAllTrips` يعيد قائمة `TripDTO` (معرّف الرحلة، دولية أم لا، التاريخ، وقت المغادرة والوصول، السعر، المقاعد المتاحة، الحالة، المسار، الباص، الاسم، الدرجة). يعيد 404 "No trips found" إن كانت القائمة فارغة.

**FR-13 – عرض الرحلات المحلية (M).**
`GET GetNationalTrips` يعيد معرّفات وأسماء الرحلات المحلية، أو 404 إن لم توجد.

**FR-14 – عرض الرحلات الدولية (M).**
`GET GetInternationalTrips` يعيد معرّفات وأسماء الرحلات الدولية، أو 404 إن لم توجد.

**FR-15 – أوقات الرحلة (M).**
`GET GetAllTripTimes/{tripTimeId}` يدمج الأعمدة `Time1`..`Time7` غير الفارغة ويعيدها بصيغة `HH:mm`، أو 404 "No Trip Times Found".

**FR-16 – معرّف الرحلة من اسمها (M).**
`GET GetTripName/{TripName}` يعيد معرّف الرحلة؛ ويرفض الاسم الفارغ بـ 400.

**FR-17 – تفاصيل الرحلة بالاسم للمدير (L).**
`GET GetTripDTOByName/{TripName}` متاح لدور `Admin` فقط ويعيد `TripDTO`، أو 404 "No trip found".

### 4.3 الحجز والدفع

**FR-18 – حساب الكلفة الإجمالية (H).**
`POST GetMoneyAmount` يحسب: (عدد البالغين × السعر) + (عدد الأطفال × 50% من السعر) + (عدد ذوي الإعاقة × السعر الكامل). إذا لم تُوجد الرحلة يُطلق استثناء "Trip with name ... not found".

**FR-19 – إنشاء حجز متكامل (H).**
`POST BookFromClient` (للموثق فقط) يستقبل `CompleteBookingDTO` (الحجز + التذاكر + الدفعة). يُسند النظام معرّف الزبون من التوكن (وليس من جسم الطلب)، ويرفض البيانات الناقصة (Booking أو Tickets فارغة) بـ 400، وعند النجاح يُرجع 201.

**FR-20 – ذرّية عملية الحجز (H).**
يُنفَّذ حفظ الحجز والتذاكر وخصم المقاعد والدفعة داخل **معاملة قاعدة بيانات واحدة** (Transaction)، فإذا فشلت أي خطوة تُلغى العملية كاملةً ويُرجع النظام الخطأ.

**FR-21 – خصم المقاعد المتاحة (H).**
يخصم النظام عدد التذاكر من `AvailableSeats` للرحلة، ويرفض العملية ("Not enough available seats.") إذا كان المتاح أقل من عدد التذاكر.

**FR-22 – تسجيل الدفعة وحالة الدفع (M).**
عند وجود دفعة تُربط بالحجز ويُسجَّل تاريخ المعاملة (الوقت الحالي إن لم يُحدد)، وتُضبط `PaymentStatus` بقيمة صحيحة إذا كان مبلغ الدفعة ≥ إجمالي الحجز.

**FR-23 – عرض حجوزات الزبون (H).**
`GET GetAllBooksForCustomer` يعيد حجوزات الزبون الحالي (من التوكن)، أو 404 "No trips found" إن لم توجد.

**FR-24 – عرض تذاكر حجز (H).**
`GET GetTicketsForBooking/{bookingId}` يعيد تذاكر الحجز بعد التأكد أن الحجز يخص الزبون الحالي؛ يُرجع 403 إذا لم يكن مالكاً، و404 إذا لا توجد تذاكر.

**FR-25 – المقاعد المحجوزة في رحلة (H).**
`GET GetBookedSeats/{tripId}` يعيد أرقام المقاعد المحجوزة لرحلة معينة أو 404 إن لم يوجد أي مقعد محجوز.

**FR-26 – تحديث إحصاءات الزبون (L).**
عند طلب `MyProfile` يمر النظام على حجوزات الزبون ذات الحالة `Done` وغير المحتسبة (`IsCounted = false`) فيضيف إجمالي المبلغ إلى `MoneySpent` ومسافة المسار إلى `DistanceKm` ويزيد `NumberOfCountryVisited` للرحلات غير المحلية، ثم يضع `IsCounted = true`.

**FR-27 – قائمة الدول (M).**
`GET GetCountries` و`GET GetCountrNameById/{countryId}` يعيدان قائمة الدول واسم دولة بمعرّفها لاستخدامها في التسجيل.

### 4.4 تطبيق الزبون (WinForms)

**FR-28 – تسجيل الدخول والتسجيل من التطبيق (H).**
توفر `LoginUC` و`SignupUC` شاشتي دخول وتسجيل. في التسجيل يتحقق النموذج من: الاسم غير فارغ، الهاتف غير فارغ، الجنسية مختارة، تطابق كلمة المرور وتأكيدها، وقاعدة قوة كلمة المرور (انظر D-05).

**FR-29 – تذكّر بيانات الدخول (L).**
عند تفعيل "RememberMe" يحفظ التطبيق رقم الهاتف وكلمة المرور في سجل ويندوز تحت `HKEY_CURRENT_USER\SOFTWARE\Buses_Booking_System` ويقرؤها عند فتح شاشة الدخول (انظر NFR-07).

**FR-30 – استعراض الرحلات (H).**
`frmAllTrips` يحمّل الرحلات من `GetAllTrips` ويعرضها في جدول، مع رسالة عند عدم وجود رحلات.

**FR-31 – اختيار الرحلة وعدد الركاب (H).**
`frmBookATrip` يحمّل الرحلات المحلية والدولية، ويتيح اختيار الرحلة وعدد البالغين والأطفال وذوي الإعاقة وطريقة الدفع والحالة. لا يسمح بالمتابعة إذا كانت الرحلة أو طريقة الدفع أو الحالة غير مختارة.

**FR-32 – اختيار المقاعد (H).**
تعرض `BigBusSeatsUC` خريطة المقاعد وتعطّل المقاعد المحجوزة (من `GetBookedSeats`). يمنع `frmChairs` المتابعة ما لم يطابق عدد المقاعد المختارة عدد الركاب ("Please select all seats").

**FR-33 – إدخال بيانات الركاب وتأكيد الحجز (H).**
`frmTicketsInfo` يجمع تذكرة لكل راكب (الاسم، الجنس، الهوية، نوع الراكب، رقم المقعد، ورمز QR فريد بصيغة GUID) ويطلب تأكيد المستخدم مع إظهار الكلفة قبل الإرسال إلى `BookFromClient`.

**FR-34 – عرض الحجوزات والملف الشخصي (M).**
`frmCustomerInfo` يعرض حجوزات الزبون في جدول (الأعمدة: BookingID, TripID, TravelDate, AdultCount, ChildCount, DisabledCount, TotalAmount).

**FR-35 – (سياق) النسخ الاحتياطي لقاعدة البيانات (L – خارج النطاق).**
تنشئ خدمة `BusBookingBackupService` ملف `.bak` بختم زمني للقاعدة `Buses_BookingSystem` وتكتب سجلاً نصياً. وردت للسياق ولا تُستكمل في M2 (انظر D-09).

---

## 5. المتطلبات غير الوظيفية (Non-Functional Requirements)

### 5.1 الأمان

**NFR-01 – توثيق JWT (H).** يتحقق الـ API من المُصدر والجمهور والصلاحية الزمنية وتوقيع المفتاح لكل توكن (`ValidateIssuer/Audience/Lifetime/IssuerSigningKey = true`).

**NFR-02 – سر التوقيع خارج الشيفرة (H).** يُقرأ مفتاح JWT من الإعداد `BusBooking_JWT_Key`، ويفشل تشغيل الـ API برسالة "JWT secret key is not configured." إذا لم يُعيَّن.

**NFR-03 – مدة التوكن (M).** صلاحية Access Token هي 30 دقيقة وصلاحية Refresh Token هي 7 أيام.

**NFR-04 – الحد من محاولات الدخول (H).** تُطبَّق سياسة `AuthLimiter` (نافذة ثابتة): 5 طلبات كل دقيقتين لكل عنوان IP على Login وRegister وRefresh، وتُرجع الزيادة 429 بالرسالة "Too many login attempts. Please try again later."

**NFR-05 – تجزئة كلمات المرور والتوكنات (H).** كلمة المرور والـ Refresh Token يُجزَّآن بـ BCrypt قبل التخزين.

**NFR-06 – التحكم بالوصول حسب الدور والملكية (H).** تُطبَّق الأدوار (`Admin`) وسياسة `ClientOwnerOrAdmin` (Admin أو صاحب المورد)، ويتحقق `GetTicketsForBooking` من ملكية الحجز.

**NFR-07 – حماية بيانات الاعتماد المحلية (M).** *المتطلب المطلوب:* لا تُخزَّن كلمة المرور بنص صريح على جهاز المستخدم. (الوضع الحالي مذكور في D-06.)

**NFR-08 – سياسة CORS (M).** يسمح الـ API بأصول محددة فقط (`127.0.0.1:5500` و`localhost:5281` ونطاق ngrok) مع `AllowCredentials`.

**NFR-09 – كوكي التجديد (M).** كوكي `refreshToken` بخاصية `HttpOnly`. في الشيفرة الحالية `Secure=false` و`SameSite=None` وهي إعدادات تطوير موثقة بتعليق في الشيفرة وتحتاج `Secure=true` و`SameSite=Strict` في الإنتاج.

### 5.2 الأداء

**NFR-10 – الاستجابة (M).** يُستهدف أن تُكمل نقاط القراءة البسيطة (الرحلات، الدول، المقاعد) استجابتها خلال **ثانيتين** تحت حمل عادي لمستخدمين قلائل. *(هدف معتمد من الفريق؛ يُقاس في M4/M5.)*

**NFR-11 – عدم حجب الواجهة (M).** تُنفَّذ استدعاءات الشبكة في تطبيق الزبون بأسلوب `async/await` ويُعطَّل زر التأكيد ويتغير المؤشر أثناء الحجز لمنع الضغط المتكرر.

### 5.3 قابلية الاستخدام

**NFR-12 – رسائل واضحة (M).** يعرض التطبيق رسائل نجاح وخطأ للمستخدم (`MessageBox2`) وأيقونات خطأ على الحقول (`ErrorProvider`) عند فشل التحقق.

**NFR-13 – دعم اللغتين (L).** تحتوي واجهة الزبون على نصوص عربية وإنجليزية، ويُراعى اتساق اللغة في الإصدارات القادمة.

### 5.4 قابلية الصيانة

**NFR-14 – البنية الطبقية (H).** يُفصل المنطق والبيانات والنماذج في ثلاثة مشاريع (`BussinessLayer`, `DataLayer`, `ModelsLayer`) ويُستخدم حقن الاعتماديات (`ICustomersBLL`, `IAuthService`, `IBookingsBLL`) في الـ API. *(العنوان الأساسي للـ API مضمّن في `HttpClientHelper` ويُفضَّل نقله إلى إعدادات.)*

**NFR-15 – التوثيق الآلي للـ API (M).** يُفعَّل Swagger UI مع تعريف مخطط `Bearer` في بيئة التطوير.

**NFR-16 – إدارة تغييرات قاعدة البيانات (M).** تُدار بنية القاعدة عبر EF Core Migrations.

### 5.5 الموثوقية والتسجيل

**NFR-17 – تسجيل الأخطاء (M).** تُسجَّل أخطاء طبقة البيانات (مثل حفظ الحجز) وتطبيق الزبون في سجل أحداث Windows بالمصدر `Application`.

**NFR-18 – سلامة الحجز (H).** عند فشل الحجز لا تبقى بيانات جزئية (راجع FR-20).

### 5.6 قابلية النقل
**NFR-19 – منصة التشغيل (L).** الـ API مبني على .NET 9 (قابل للتشغيل متعدد المنصات)، بينما تطبيق الزبون وسجل الأحداث والخدمة يتطلبون Windows.

---

## 6. نموذج البيانات والقيود

### 6.1 الكيانات الرئيسية (`ModelsLayer` و`AppDbContext`)

| الكيان | أهم الحقول |
|---|---|
| Customers | CustomerID, FullName(≤100), PhoneNumber(≤20), Email, CountryId, DateOfBirth, Password(hash), IsActive, Role, MoneySpent, DistanceKm, NumberOfCountryVisited, RefreshToken* |
| Bookings | BookingID, TravelDate, Class, AdultCount, ChildCount, DisabledCount, Status, TravelType, PaymentStatus, TotalAmount, IsCounted, CustomerID, TripID |
| Tickets | TicketID, PassengerName, PassengerGender, NationalID, SeatNumber, QRCode(≤100), PersonType, BookingID |
| Payments | PaymentID, Amount, PaymentMethod, TransactionDate, IsRefunded, BookingID |
| Trips | TripID, السعر، AvailableSeats، Class، Status، المسار، الباص |
| Routes / RoutePrices / Buses / Drivers / Cities / Countries / CustomersCountries / TripTimes / Users | بيانات التشغيل والإدارة |

### 6.2 قواعد العمل المستخرجة
- **BR-01:** سعر الطفل = 50% من سعر الرحلة؛ سعر البالغ وذوي الإعاقة = السعر الكامل (`BookingsBLL.CalculateTotalAmount`).
- **BR-02:** لا يتجاوز عدد التذاكر المقاعد المتاحة.
- **BR-03:** رقم المقعد من نوع `byte`، وعدد الركاب لكل فئة من نوع `byte`.
- **BR-04:** تُحتسب الحجوزات ذات الحالة `Done` مرة واحدة فقط في إحصاءات الزبون.

### 6.3 كائنات نقل البيانات (DTO) المستخدمة في الـ API

| الكائن | الغرض | أهم الحقول |
|---|---|---|
| `LoginRequest` | طلب الدخول | PhoneNumber, Password |
| `RegisterRequest` | طلب التسجيل | FullName, PhoneNumber, Email?, CountryId, DateOfBirth, Password (`MinLength(6)`) |
| `RefreshRequest` / `LogoutRequest` | تجديد / خروج | PhoneNumber |
| `TokenResponse` | نتيجة الدخول | AccessToken, RefreshToken |
| `UpdateProfileDTO` | تعديل الملف | FullName, PhoneNumber, Email, Description, Image |
| `TripDTO` | عرض الرحلة | TripID, IsInternational, TripDate, DepartureTime, ArrivalTime, Price, AvailableSeats, Status, Route, Bus, TripName, Class, CreatedByUser |
| `Trip_IDName` | معرّف واسم رحلة | TripID, TripName |
| `CalculateTotalTripAmount` | طلب حساب الكلفة | tripName, adultCount, childCount, disabledCount |
| `CompleteBookingDTO` | حجز كامل | Booking, Tickets, Payments |
| `BookingResponseDTO` | نتيجة الحجز | BookingID (انظر D-08) |
| `BooksDTO` / `TicketsDTO` | عرض الحجوزات والتذاكر | بيانات الحجز / التذكرة المقروءة |

---

## 7. فروقات موثقة بين المكونات (Known Discrepancies)

> نتيجة التحقق من الشيفرة (المهمة 6 في M2). هذه ليست متطلبات جديدة، بل **حالات يختلف فيها السلوك الفعلي عن المقصود أو بين مكونين**. يُوصى بمعالجتها خارج نطاق التوثيق (المشروع لا يعدّل الشيفرة بحسب M1).

| # | الفرق الملاحَظ | الأثر على المتطلبات | المرجع |
|---|---|---|---|
| D-01 | تطبيق الزبون يرسل التسجيل إلى `api/BusBookingRest/AddCustomer`، ولا توجد هذه النقطة في المتحكم الحالي؛ نقطة التسجيل الفعلية هي `api/Auth/Register` | FR-01 مُنفَّذ في الـ API، وFR-28 (تسجيل من التطبيق) لا يصل إليه بالمسار الحالي | `SignupUC.cs`, `AuthController.cs` |
| D-02 | تطبيق الزبون يرسل الدخول إلى `api/BusBookingRest/Customers/Login` مع كلمة مرور مجزأة بـ SHA-256 (`PassHash`)، بينما الـ API يتوقع كلمة المرور الصريحة ويتحقق بـ BCrypt عبر `api/Auth/Login` | FR-03 vs FR-28 | `LoginUC.cs`, `PassHash.cs` |
| D-03 | `frmCustomerInfo` يطلب `GetAllBooks/{customerId}` بينما النقطة الفعلية `GetAllBooksForCustomer` بلا معامل | FR-23 vs FR-34 | `frmCustomerInfo.cs` |
| D-04 | لم يُعثر في تطبيق الزبون على أي إضافة لترويسة `Authorization: Bearer`، رغم أن `BookFromClient` وغيرها تتطلب `[Authorize]`، كما يستدعي التطبيق `GetTripDTOByName` المقصورة على `Admin` | FR-19، FR-17 | `HttpClientHelper.cs`, بحث في `ClientBusesBooking` |
| D-05 | شرط قوة كلمة المرور في `SignupUC` مكتوب `Length < 10 && PassStrength(...)`؛ الرسالة تطلب 10 أحرف وتنوعاً لكن المنطق يرفض فقط حالة محددة (قصيرة وقوية معاً)، بينما الـ API يفرض فقط حداً أدنى 6 أحرف عبر `MinLength(6)` في `RegisterRequest` (تحقق تلقائي بسبب `[ApiController]`) دون أي شرط تعقيد | FR-28، NFR-05 | `SignupUC.cs`, `RegisterRequest.cs` |
| D-06 | `RememberFullameAndPassword` يخزن رقم الهاتف وكلمة المرور **كنص صريح** في سجل ويندوز | يخالف NFR-07 المطلوب | `CustomerSession.cs` |
| D-07 | `RegisterAsync` يلتقط الاستثناءات (مثل تكرار الهاتف) ويسجلها في EventLog دون إعادة رميها، فيُرجع `Register` الرسالة "User registered successfully" حتى عند الفشل | FR-01 | `AuthServiceBLL.cs`, `AuthController.cs` |
| D-08 | `BookFromClient` يُرجع `BookingResponseDTO` فارغاً (`BookingID = 0`) بينما العميل يتوقع المعرّف؛ ولا يوجد تحقق في الخادم من أن المقعد المطلوب لم يُحجز مسبقاً، ولا فهرس فريد على المقعد والرحلة | FR-19، FR-25، NFR-18 | `BusBookingRestController.cs`, `AppDbContext.cs` |
| D-09 | حلقة `ExecuteAsync` في خدمة النسخ الاحتياطي تنفذ `BackupDatabase()` ثم `Task.Delay(1000)`، أي محاولة نسخ كل ثانية بدل فاصل دوري معقول | FR-35 (خارج النطاق) | `Worker.cs` |
| D-10 | مسار حجز بديل `GetTotalTripAmount` يتحقق بشرط `tripName == ""` مع `&&` على الأعداد، فلا يرفض الطلب إذا كان الاسم فارغاً وأحد الأعداد موجباً؛ ويُرجع `GetTripIdByName` الخطأ 400 عند القيمة 0 (الفرع 404 لا يمكن بلوغه) | FR-16، FR-18 | `BusBookingRestController.cs` |

---

## 8. افتراضات وقيود وتبعيات

**افتراضات:**
- قاعدة SQL Server متاحة ومُهيَّأة بالـ Migrations.
- العنوان الأساسي للـ API (`https://localhost:7018/`) صحيح في بيئة التشغيل.
- أسماء الرحلات فريدة (يعتمد عليها البحث بالاسم).

**قيود:**
- التوثيق يقتصر على الشيفرة الحالية (M1)، ولا تُضاف وظائف جديدة ولا تُكتب اختبارات.
- لا يوجد مشروع اختبارات في الحل (فجوة مسجلة في M1)، لذلك معايير القبول في القسم 9 يدوية.

**تبعيات:** .NET 9، EF Core، SQL Server، BCrypt.Net، Swashbuckle (Swagger)، Microsoft.AspNetCore.Authentication.JwtBearer.

---

## 9. معايير القبول والتحقق

طريقة التحقق: **فحص الشيفرة (Inspection)** عبر مصفوفة التتبع، و**اختبار يدوي (Test)** عبر Swagger UI.

| المتطلب | سيناريو القبول |
|---|---|
| FR-01 | تسجيل بهاتف جديد ينجح؛ تكرار الهاتف أو حقل فارغ لا ينشئ حساباً |
| FR-03 | دخول صحيح يعيد AccessToken وكوكي `refreshToken`؛ كلمة خاطئة تعيد 404 |
| FR-06 | تجديد مع كوكي صالح يعيد توكن جديداً؛ بعد Logout يعيد 401 |
| FR-18 | بالغ=2، طفل=1، سعر 10 ← المجموع 25 |
| FR-19/20 | حجز صحيح يعيد 201 ويُنشئ حجزاً وتذاكر ودفعة؛ فشل أي جزء لا يترك سجلات |
| FR-21 | طلب تذاكر أكثر من `AvailableSeats` يفشل |
| FR-24 | طلب تذاكر حجز زبون آخر يعيد 403 |
| NFR-04 | السادس من محاولات الدخول خلال دقيقتين من نفس IP يعيد 429 |
| NFR-01 | توكن منتهي أو بتوقيع خاطئ يعيد 401 |

---

## 10. الملحقات

- **الملحق أ:** [مصفوفة تتبع المتطلبات](Traceability-Matrix.md).
- **الملحق ب:** جدول المساهمات (أدناه).

### جدول مساهمات أعضاء الفريق – M2

| العضو | الدور | المهام في M2 | الحالة |
|---|---|---|---|
| عمر خالد حامد (قائد الفريق) | مراجعة واعتماد | مراجعة SRS ومصفوفة التتبع واعتمادهما، رفع الملفات إلى المستودع | منجزة |
| أيسر المواجدة | موثّق المتطلبات | كتابة SRS (FR وNFR) ومصفوفة التتبع | منجزة |
| إبراهيم حسن | موثّق الأدلة والدعم | استخراج متطلبات تطبيق الزبون (تسجيل، حجز، تذاكر) وترقيمها (FR-28..FR-34) | منجزة |

> التوزيع أعلاه مأخوذ من جدول المهام في M1.

### سجل المراجعة والتحقق (المهمة 6 في M2)

| # | ما تم التحقق منه | الطريقة | النتيجة |
|---|---|---|---|
| 1 | أن كل متطلب FR-01..FR-34 له ملف ودالة في الشيفرة | قراءة الملفات والتحقق من وجود الدوال بالاسم | مؤكد (انظر المصفوفة) |
| 2 | عدد نقاط الـ API (20) ومطابقته لما ورد في M1 | عدّ سمات `[HttpGet/Post/Put]` في المتحكمين | مؤكد: 20 |
| 3 | قيم الأمان (30 دقيقة، 7 أيام، 5 طلبات/دقيقتين، 5MB) | مراجعة `Program.cs` و`AuthServiceBLL.cs` و`ClsHelper.cs` | مؤكد |
| 4 | أن الحجز يتم داخل معاملة واحدة | مراجعة `SaveBookingWithTicketsAndPaymentAsync` (BeginTransaction/Commit) | مؤكد |
| 5 | تطابق مسارات تطبيق الزبون مع الـ API | مقارنة مسارات `HttpClient` بنقاط المتحكم | **غير متطابق** (D-01..D-04) |
| 6 | عدم إدراج وظائف غير موجودة | استبعاد دالة `Refresh` القديمة المعلّقة في `AuthController`/`AuthServiceBLL` والدوال المعلّقة في `IBookingsBLL` | مؤكد: لم تُدرج |
| 7 | الوظائف المتوقعة عادةً (إصدار تقارير، بحث، إلغاء حجز) | البحث في المتحكمين وتطبيق الزبون | غير موجودة في الـ API ولا في تطبيق الزبون (التقارير والإدارة في تطبيق الإدارة خارج النطاق) فلم تُدرج |
| 8 | الأهداف غير المقاسة (NFR-10) | — | موسومة صراحةً كهدف مقترح |

**ملاحظة منهجية:** استُبعدت من المتطلبات الكود المعلّق (commented-out)، ولم تُحتسب دوال طبقة البيانات الإدارية (إضافة/حذف رحلات وباصات وسائقين) ضمن متطلبات الزبون لأنها تخدم تطبيق الإدارة الخارج عن النطاق.
