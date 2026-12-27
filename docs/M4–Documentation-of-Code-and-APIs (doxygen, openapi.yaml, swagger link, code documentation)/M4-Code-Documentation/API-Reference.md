# مرجع واجهة REST API — Buses Trips Booking (M4)

> المصدر: الـ Controllers الفعلية في `BusBookingRestApi/Controllers`. المواصفة الآلية: [`openapi.yaml`](openapi.yaml) (OpenAPI 3.0.3، 20 مسارًا، تم التحقق منها بـ `openapi-spec-validator`). العرض التفاعلي: [`swagger-ui/index.html`](swagger-ui/index.html).

## 1. معلومات عامة

| البند | القيمة |
|---|---|
| الإطار | ASP.NET Core (.NET 9) |
| الصيغة | JSON (camelCase)؛ رسائل الأخطاء نصوص عادية ما لم يُذكر خلاف ذلك |
| المصادقة | `Authorization: Bearer <accessToken>` (JWT، HS256، صلاحية 30 دقيقة، Issuer `BusBookingSystem`، Audience `BusBookingUsers`) |
| Refresh Token | 64 bytes عشوائية في Cookie باسم `refreshToken` (HttpOnly، 7 أيام)، يُخزَّن BCrypt hash ويُدوَّر عند كل Refresh |
| الصلاحيات | سياسة `ClientOwnerOrAdmin` + دور `Admin` لمسار واحد |
| Rate Limit | سياسة `AuthLimiter` على `api/Auth`: 5 طلبات / دقيقتين لكل IP، التجاوز → 429 |

### تدفق المصادقة
1. `POST /api/Auth/Login` → يعيد `accessToken` ويضع Cookie `refreshToken`.
2. إرسال `accessToken` في ترويسة `Authorization` لكل مسار محمي.
3. عند انتهاء الـ Token (401) → `POST /api/Auth/Refresh` (يرسل المتصفح/العميل الـ Cookie تلقائيًا) → `accessToken` جديد + Cookie جديد.
4. `POST /api/Auth/Logout` → إلغاء الـ Refresh Token وحذف الـ Cookie.

## 2. جدول المسارات (20)

| # | الطريقة | المسار | المصادقة | النجاح | الأخطاء |
|---|---|---|---|---|---|
| 1 | POST | `/api/Auth/Login` | — | 200 `TokenResponse` | 400, 404, 429 |
| 2 | POST | `/api/Auth/Register` | — | 200 `MessageResponse` | 400, 429 |
| 3 | POST | `/api/Auth/Refresh` | Cookie | 200 `AccessTokenResponse` | 400, 401, 429 |
| 4 | POST | `/api/Auth/Logout` | Cookie | 200 نص | 400, 500 |
| 5 | GET | `/api/BusBookingRest/MyProfile` | Bearer | 200 `Customer` | 400, 401, 403, 404 |
| 6 | PUT | `/api/BusBookingRest/UpdateProfile` | Bearer | 200 `Customer` | 400, 401, 403, 404 |
| 7 | GET | `/api/BusBookingRest/GetCustomerImage/{fileName}` | — | 200 `image/jpeg` | 404 |
| 8 | GET | `/api/BusBookingRest/GetAllTrips` | — | 200 `TripDTO[]` | 404 |
| 9 | GET | `/api/BusBookingRest/GetNationalTrips` | — | 200 `TripIdName[]` | 404 |
| 10 | GET | `/api/BusBookingRest/GetInternationalTrips` | — | 200 `TripIdName[]` | 404 |
| 11 | GET | `/api/BusBookingRest/GetAllTripTimes/{tripTimeId}` | — | 200 `string[]` | 404 |
| 12 | GET | `/api/BusBookingRest/GetTripName/{TripName}` | — | 200 `int` | 400 |
| 13 | POST | `/api/BusBookingRest/GetMoneyAmount` | — | 200 `decimal` | 400, 500 |
| 14 | GET | `/api/BusBookingRest/GetTripDTOByName/{TripName}` | Bearer (Admin) | 200 `TripDTO` | 401, 403, 404 |
| 15 | POST | `/api/BusBookingRest/BookFromClient` | Bearer | **201** `BookingResponseDTO` | 400, 401 |
| 16 | GET | `/api/BusBookingRest/GetAllBooksForCustomer` | Bearer | 200 `BooksDTO[]` | 400, 401, 404 |
| 17 | GET | `/api/BusBookingRest/GetTicketsForBooking/{bookingId}` | Bearer (مالك الحجز) | 200 `TicketsDTO[]` | 400, 401, 403, 404 |
| 18 | GET | `/api/BusBookingRest/GetBookedSeats/{tripId}` | — | 200 `byte[]` | 404 |
| 19 | GET | `/api/BusBookingRest/GetCountries` | — | 200 `Country[]` | — |
| 20 | GET | `/api/BusBookingRest/GetCountrNameById/{countryId}` | — | 200 `string` | — |

## 3. رموز الأخطاء (Error Codes)

| الرمز | المعنى | أين يظهر | الرسالة / الجسم |
|---|---|---|---|
| 200 | نجاح | معظم المسارات | حسب المسار |
| 201 | تم الإنشاء | `BookFromClient` | `BookingResponseDTO` |
| 400 | طلب غير صالح | Login (حقول فارغة) | `Phone number and password are required` |
| | | Register | ProblemDetails من `[ApiController]` أو `Invalid registration data` |
| | | Refresh | `Phone number is required` |
| | | Logout | `Logout Error Try Again` |
| | | MyProfile / GetAllBooks / GetTickets | `invalid token` / `Invalid token.` |
| | | UpdateProfile | `Update failed or invalid image` |
| | | GetTripName | `Trip Equal 0` (الاسم فارغ أو غير موجود) |
| | | GetMoneyAmount | `No Content` |
| | | BookFromClient | `Booking data is invalid` / `Error while saving booking` |
| 401 | غير مصادَق | كل مسار محمي | جسم فارغ (JWT غير موجود/منتهي/غير صالح)؛ Refresh: `Refresh token expired` |
| 403 | ممنوع | سياسة `ClientOwnerOrAdmin` / دور Admin / حجز لعميل آخر | جسم فارغ |
| 404 | غير موجود | Login | `Invalid credentials` |
| | | قوائم فارغة | `No trips found`, `No National Trips found`, `No International Trips found`, `No Trip Times Found`, `No Booked Seats found`, `No tickets found for this booking.` |
| | | الملف/العميل | `Customer not found`، أو جسم فارغ لصورة غير موجودة |
| 429 | تجاوز الحد | `api/Auth/*` | `Too many login attempts. Please try again later.` |
| 500 | خطأ داخلي غير معالج | Logout بدون Cookie؛ GetMoneyAmount لاسم رحلة غير موجود؛ GetBookedSeats عند خطأ قاعدة بيانات | — |

## 4. نماذج الطلب والاستجابة (Models)

### 4.1 Auth
| النموذج | الحقول |
|---|---|
| `LoginRequest` | `phoneNumber` (string)، `password` (string) |
| `RegisterRequest` | `fullName` (≤100)، `phoneNumber` (≤20)، `email?` (بريد صالح، ≤100)، `countryId` (short)، `dateOfBirth` (datetime)، `password` (**MinLength 6**) |
| `RefreshRequest` / `LogoutRequest` | `phoneNumber` |
| `TokenResponse` | `accessToken`، `refreshToken` |

### 4.2 الحجز
| النموذج | الحقول |
|---|---|
| `CompleteBookingDTO` | `booking`، `tickets[]`، `payments` |
| Booking (داخل الطلب) | `travelDate`، `class` (≤50)، `adultCount`، `childCount`، `disabledCount`، `phoneNumber`، `status` (≤20)، `travelType`، `paymentStatus`، `totalAmount` (decimal 8,2)، `tripID` (`customerID` يُتجاهل ويؤخذ من JWT) |
| Ticket | `passengerName` (≤100)، `passengerGender` (≤10)، `nationalID` (≤20)، `issueDate`، `seatNumber` (byte)، `qrCode` (≤100، مطلوب)، `personType` (≤20) |
| Payment | `amount`، `paymentMethod` (≤50، مطلوب)، `transactionDate`، `isRefunded` |
| `BookingResponseDTO` | `bookingID` |
| `BooksDTO` | `bookingID`، `tripName`، `travelDate`، `class`، `passengerCount`، `phoneNumber`، `status`، `travelType`، `paymentStatus`، `totalAmount` |
| `TicketsDTO` | `ticketID`، `passengerName`، `passengerGender`، `nationalID`، `issueDate`، `seatNumber`، `qrCode`، `personType`، `bookingID` |

### 4.3 الرحلات والعملاء
| النموذج | الحقول |
|---|---|
| `TripDTO` | `tripID`، `isInternational`، `tripDate`، `departureTime`، `arrivalTime`، `price`، `availableSeats`، `status`، `route`، `bus`، `tripName`، `class`، `createdByUser` |
| `TripIdName` | `tripId`، `tripName`، `availableSeats`، `tripTimesId` |
| `CalculateTotalTripAmount` | `tripName`، `adultCount`، `childCount`، `disabledCount` |
| `UpdateProfileDTO` (multipart) | `fullName`، `phoneNumber`، `email?`، `description?`، `image?` (jpg/jpeg/png/gif/webp، ≤5MB) |
| `Customer` | انظر `openapi.yaml` (يتضمن حقول الـ hash — راجع القسم 6) |

## 5. أمثلة

**Login**
```http
POST /api/Auth/Login
Content-Type: application/json

{ "phoneNumber": "0791234567", "password": "MyP@ssw0rd" }
```
```json
200 → { "accessToken": "eyJhbGciOi...", "refreshToken": "q1w2e3..." }
404 → Invalid credentials
429 → Too many login attempts. Please try again later.
```

**BookFromClient**
```http
POST /api/BusBookingRest/BookFromClient
Authorization: Bearer eyJhbGciOi...
Content-Type: application/json

{
  "booking": { "travelDate": "2027-01-10T00:00:00", "class": "VIP", "adultCount": 2, "childCount": 1,
               "disabledCount": 0, "phoneNumber": "0791234567", "status": "On Going",
               "travelType": "National", "paymentStatus": true, "totalAmount": 22.5, "tripID": 5 },
  "tickets": [ { "passengerName": "Ali", "passengerGender": "Male", "nationalID": "9981012345",
                 "issueDate": "2026-12-27T00:00:00", "seatNumber": 3, "qrCode": "b1f0…-GUID", "personType": "Adult" } ],
  "payments": { "amount": 22.5, "paymentMethod": "Cash", "transactionDate": "2026-12-27T00:00:00", "isRefunded": false }
}
```
```json
201 → { "bookingID": 0 }
```

**حساب السعر** (`GetMoneyAmount`): البالغ والإعاقة بالسعر الكامل، الطفل 50%.

## 6. ملاحظات وسلوكيات معروفة (من قراءة الشيفرة)

1. **`Register` يعيد 200 دائمًا** حتى لو فشلت الخدمة (الاستثناءات تُسجَّل في Event Log ولا تصل للـ Controller).
2. **`BookFromClient` يعيد `BookingResponseDTO` فارغًا** (`bookingID = 0`)؛ الحجز يُحفظ فعليًا في Transaction واحدة (حجز + تذاكر + دفعة) ويُلغى كاملًا عند الفشل.
3. **`GetTicketsForBooking`** مُعرَّف في الكود بنوع `ActionResult<IEnumerable<BooksDTO>>` لكنه يُرجع عناصر `TicketsDTO`؛ الـ OpenAPI يوثّق السلوك الفعلي.
4. **`MyProfile` / `UpdateProfile`** يُرجعان كيان `Customers` كاملًا بما فيه `password` (BCrypt hash) و`refreshTokenHash` — **تسريب بيانات محتمل**؛ يُنصح بإرجاع DTO مخصص.
5. **`GetBookedSeats`**: `TicketsDLL.AllBookedSeats` تُرجع `null` عند خطأ قاعدة بيانات فيحدث NullReference (500).
6. **`GetNationalTrips` / `GetInternationalTrips`** تُرجع فقط الرحلات ذات الحالة `On Going`.
7. **`GetAllBooksForCustomer`** يعيد احتساب حالة الحجز (Done / Soon / On Going) من تاريخ السفر ويحفظها.
8. **`GetTripName`**: فرع 404 غير قابل للوصول؛ الفشل يعيد 400.
9. **`Logout` بدون Cookie** يرمي استثناءً غير معالج (500).
10. فروقات العميل (WinForms) عن الـ API مسجّلة في `SRS.md` §7 (D-01..D-10).
