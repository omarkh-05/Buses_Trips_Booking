# M4 — توثيق الشيفرة والواجهات البرمجية

| المخرج | الملف / المسار |
|---|---|
| تعليقات XML Doc على 54 عنصرًا (≥25 مطلوب) | ملفات `.cs` في المشاريع الأربعة؛ القائمة في [`Documented-Members.md`](Documented-Members.md) |
| توثيق آلي (Doxygen) | `doxygen/html/index.html` (يُولَّد بالأمر أدناه) |
| مواصفة OpenAPI | [`openapi.yaml`](openapi.yaml) |
| Swagger UI | [`swagger-ui/index.html`](swagger-ui/index.html) (يقرأ `../openapi.yaml`) أو [`swagger-ui/standalone.html`](swagger-ui/standalone.html) (المواصفة مضمّنة) |
| رموز الأخطاء + النماذج | [`API-Reference.md`](API-Reference.md) |

## توليد توثيق الشيفرة
```bash
# من جذر المستودع (يتطلب doxygen و graphviz)
doxygen docs/M4-Code-Documentation/Doxyfile
# النتيجة: docs/M4-Code-Documentation/doxygen/html/index.html
```
`GenerateDocumentationFile=true` أُضيف إلى `BusBookingRestApi.csproj` و`BussinessLayer.csproj` و`DataLayer.csproj` مع `NoWarn 1591`، فيُنتَج ملف XML عند `dotnet build`.

## نشر Swagger UI و Doxygen (رابط عام)
1. ارفع المجلد `docs/` إلى GitHub.
2. Settings ← Pages ← Source: `main` / مجلد `/docs`.
3. الروابط: `https://<user>.github.io/<repo>/M4-Code-Documentation/swagger-ui/` و`.../doxygen/html/`.

## اقتراح (غير مطبّق)
لعرض تعليقات XML داخل Swagger الحي للمشروع: `options.IncludeXmlComments(xmlPath)` في `AddSwaggerGen`.
