# QuickBite — Layihə Müdafiəsi Bələdçisi (Azərbaycan dilində)

Bu bələdçi **QuickBite Fast Food Ordering Web API** layihəsini müəllim qarşısında sadə, aydın və texniki cəhətdən dəqiq təqdim etmək üçün hazırlanıb.

---

## 1. Əsas Anlayışların Sadə İzahı

### QuickBite nədir?
**QuickBite** fast-food restoranları üçün hazırlanmış **.NET 10 / ASP.NET Core REST Web API** backend sistemidir. Müştərilər menyuya baxa, burger kimi məhsulların tərkibini fərdiləşdirə (soğanı çıxarıb əlavə pendir artıra), qiyməti əvvəlcədən hesablaya (`preview`), sifariş verə və öz sifarişlərini izləyə/ləğv edə bilirlər. Adminlər isə menyunu (kateqoriya, inqrediyent, məhsul), sifariş statuslarını və satış hesabatlarını idarə edirlər.

### Niyə Web API istifadə olunub?
Web API yalnız data (JSON) təqdim edən backend qatıdır. Eyni API-yə həm veb sayt (React/Angular), həm mobil tətbiq (iOS/Android), həm də kiosk terminalları qoşula bilər — biznes məntiqi bir yerdə (serverdə) yazılır və təhlükəsizlik/qiymət hesablamaları tam serverin nəzarətində qalır.

### Layihə arxitekturası necə işləyir?
Layihə tək layihəli (`Api/Api.csproj`), lakin aydın qatlara bölünmüş struktura malikdir:
- **`Domain/`**: Əsas verilənlər modelləri (`User`, `Category`, `Ingredient`, `Product`, `ProductIngredient`, `Order`, `OrderItem`, `OrderItemIngredient`), enum-lar (`OrderStatus`, `OrderType`, `UserRole`, `IngredientAction`) və `BaseEntity`.
- **`Persistence/`**: `AppDbContext`, EF Core miqrasiyaları və Repository-lər (`GenericRepository<T>`, `OrderRepository`, `ReportRepository` və s.).
- **`Application/`**: Controller-lər (HTTP sorğularını qəbul edir), Service-lər (bütün biznes qaydaları və hesablamalar), Interface-lər və `record` DTO-lar.
- **`Infrastructure/`**: JWT token generasiyası (`JwtTokenService`), BCrypt şifrələmə (`BCryptPasswordHasher`), qlobal xəta idarəetməsi (`GlobalExceptionHandler`), Rate Limiting, `AdminSeeder`, `DemoDataSeeder` və OpenAPI/Scalar konfiqurasiyası.

### Controller, Service və Repository nə edir?
- **Controller** (`OrderController`, `AdminOrdersController` və s.): HTTP sorğusunu qəbul edir, rol/JWT yoxlamasından keçirir, DTO-nu Service-ə ötürür və uyğun HTTP status kodu (`200`, `201`, `204`, `400`, `404`, `409`) qaytarır. Controller heç vaxt `AppDbContext`-ə birbaşa toxunmur.
- **Service** (`OrderService`, `OrderPricingService`, `OrderStatusService`, `ReportService` və s.): Bütün biznes məntiqini (endirim, çatdırılma, inqrediyent qaydaları, status keçidləri, sahiblik yoxlaması) icra edir.
- **Repository** (`OrderRepository`, `ProductRepository`, `ReportRepository` və s.): Verilənlər bazası (SQL Server) sorğularını kapsullayır.

### Niyə Generic Repository Pattern istifadə olunub?
`IGenericRepository<T>` / `GenericRepository<T>` (`Api/Persistence/Repositories/`) bütün entity-lər üçün ortaq CRUD əməliyyatlarını (`GetByIdAsync`, `AddAsync`, `Update`, `ExistsAsync`, `SaveChangesAsync`) bir dəfə yazmağa imkan verir, kod təkrarını aradan qaldırır. Xüsusi sorğular (məsələn, `OrderRepository.GetPagedOrdersAsync` və ya `ReportRepository.GetSalesSummaryAsync`) isə ixtisaslaşmış repository-lərdə yazılır.

### Dependency Injection (DI) nədir?
DI obyektlərin bir-birini `new` açar sözü ilə yaratması əvəzinə, ASP.NET Core konteynerinin (`ServiceCollectionExtensions.cs`) onları interfeyslər vasitəsilə (məsələn, `IOrderService` -> `OrderService`) konstruktora ötürməsidir. Bu, kodu sınaqdan keçirməyi (unit test), dəyişdirməyi və SOLID prinsiplərini qorumağı asanlaşdırır.

### `BaseEntity` və niyə `Guid` istifadə olunur?
`BaseEntity` (`Api/Domain/BaseEntity.cs`) bütün cədvəllər üçün ortaq olan `Id`, `CreatedAt` və `UpdatedAt` sahələrini təmin edir.
- `Id` üçün **`Guid.CreateVersion7()`** istifadə olunur:
  1. Ardıcıl tam ədədlər (`1, 2, 3`) kimi istifadəçilərə sistemdə neçə sifariş/müştəri olduğunu sızdırmır və ID təxmin etməyi (enumeration) çətinləşdirir.
  2. Version 7 UUID zaman əsaslı sıralandığı üçün SQL Server clustered index parçalanmasını (fragmentation) azaldır.
  3. ID tətbiq səviyyəsində bazaya getməzdən əvvəl yaradıla bilir.

### DTO `record`-lar nədir?
DTO (*Data Transfer Object*) API-yə gələn sorğular (`CreateOrderRequest`) və qayıdan cavablar (`OrderDetailResponse`) üçün xüsusi obyektlərdir. C# `record` tipi dəyişməzdir (immutable), qısadır və bazadakı `User.PasswordHash` kimi məxfi entity sahələrinin təsadüfən çölə çıxmasının qarşısını alır.

### EF Core, Code First və Miqrasiyalar nədir?
- **EF Core**: C# sinifləri ilə SQL Server cədvəlləri arasında körpü rolunu oynayan ORM-dir.
- **Code First**: Əvvəlcə C# entity siniflərini və `IEntityTypeConfiguration<T>` qaydalarını yazırıq, sonra EF Core bu koda əsasən SQL cədvəllərini generasiya edir.
- **Miqrasiyalar (`Api/Persistence/Migrations/`)**: Verilənlər bazası sxemindəki dəyişikliklərin (6 miqrasiya: `InitialCreate`-dən `OptimizeOrderQueries`-ə qədər) versiyalanmış tarixçəsidir — mövcud məlumatları silmədən sxemi yeniləməyə imkan verir.

### JWT və BCrypt necə işləyir?
- **BCrypt (`BCryptPasswordHasher.cs`)**: Parolları tək istiqamətli, duzlanmış (salted) və yavaşladılmış (`WorkFactor = 12`, konfiqurasiya edilə bilən) hash şəklində saxlayır. Parol heç vaxt açıq mətn kimi bazada saxlanmır və 72 UTF-8 bayt limiti açıq şəkildə yoxlanır ki, səssiz kəsilmə baş verməsin.
- **JWT (`JwtTokenService.cs`)**: İstifadəçi login olduqda server HMAC-SHA256 gizli açarı ilə imzalanmış token verir (`sub` = UserId, `email`, `role`, `jti`, `exp`). Hər sorğuda `Authorization: Bearer <token>` başlığı yoxlanır — imza, `Issuer`, `Audience`, `HS256` alqoritmi və müddət (`ClockSkew = 0`) təsdiqlənir.

### Admin və Customer rolları necə fərqlənir?
- **Public (Anonim)**: Qeydiyyat, giriş, aktiv kateqoriyalar və aktiv menyu.
- **Customer**: Məhsul fərdiləşdirmə preview, sifariş preview, sifariş yaratma, **yalnız öz** sifarişlərini görmə və yalnız öz `Pending` sifarişini ləğv etmə (`[Authorize(Roles = "Customer")]`).
- **Admin**: Kateqoriya, inqrediyent və məhsul CRUD + aktiv/deaktiv, bütün sifarişləri filtrləmə/görmə, status dəyişmə, `Pending`/`Confirmed` ləğvi və satış hesabatları (`[Authorize(Roles = "Admin")]`).

### Burger fərdiləşdirməsi, qiymət, endirim və çatdırılma necə hesablanır?
- **Fərdiləşdirmə (`ProductCustomizationService.cs`)**: Məcburi (`IsRequired`) inqrediyent silinə bilməz; yalnız `CanRemove = true` olan default inqrediyentlər çıxarılır, yalnız `CanAdd = true` olan aktiv inqrediyentlər əlavə edilir. Nümunə: Cheeseburger (`7.50`) - Soğan (`0.20`) + Əlavə Pendir (`1.00`) = **`8.30 AZN`**, 2 ədəd = **`16.60 AZN`**.
- **Endirim və Çatdırılma (`OrderPricingService.cs`)**:
  - `Subtotal < 30.00 AZN` -> `0%`; `30.00–49.99 AZN` -> `10%`; `>= 50.00 AZN` -> `15%`.
  - `DineIn` və `Takeaway` -> çatdırılma `0.00 AZN`; `Delivery` -> endirimdən əvvəlki `Subtotal < 50.00 AZN` isə `2.50 AZN`, `>= 50.00 AZN` isə **pulsuz (`0.00 AZN`)**.
  - Tam nümunə: `Subtotal = 34.10` → 10% endirim `-3.41` (`30.69`) + `2.50` çatdırılma = **`33.19 AZN`**.

### Sifariş statusları, satış hesabatları və tarixi qiymətlər necə işləyir?
- **Status axını (`OrderStatusService.cs`)**: `Pending -> Confirmed -> Preparing -> Ready -> Completed`. Mərhələ atlamaq, geri qayıtmaq və ya terminal statusları (`Completed`, `Cancelled`) dəyişmək `409 Conflict` qaytarır. Paralel sorğulardan qorunmaq üçün SQL-də atomik `WHERE Id = @id AND Status = @expected` yeniləməsi işləyir.
- **Satış hesabatları (`ReportRepository.cs`, `ReportService.cs`)**: Birbaşa SQL Server-də aqreqasiya aparılır (`COUNT_BIG`, `SUM`, `GROUP BY ProductId`, `TOP 5`). Gəlir və orta məbləğ **yalnız `Completed`** sifarişlərdən hesablanır; `CompletedOrders == 0` olduqda `AverageOrderAmount = 0.00` qaytarılır.
- **Tarixi qiymətlərin qorunması**: Sifariş anında `ProductNameSnapshot`, `BasePriceSnapshot`, `UnitPrice`, `LineTotal`, `IngredientNameSnapshot`, `PriceDifferenceSnapshot` və sifarişin yekun məbləğləri bazaya yazılır. Sonradan menyuda qiymət və ya ad dəyişdikdə köhnə sifarişlər və hesabatlar dəyişmir.

### Scalar necə istifadə olunur?
API-ni `dotnet run --project Api/Api.csproj --launch-profile http` əmri ilə işə salıb brauzerdə `http://localhost:5180/scalar/v1` ünvanını açırıq. Orada bütün endpoint-lər, DTO sxemləri və status kodları görünür; `POST /api/auth/login` ilə token alıb Bearer bölməsinə yapışdırmaqla bütün qorunan endpoint-ləri test etmək olur.

---

## 2. Müəllimin Verə Biləcəyi 30 Sual və Qısa Cavablar

1. **Niyə `double` və ya `float` yox, `decimal` istifadə etmisiniz?**
   Çünki `double`/`float` ikilik üzən nöqtəli yuvarlaqlaşdırma xətaları (`0.1 + 0.2 = 0.30000000000000004`) yaradır; maliyyə hesablamalarında dəqiqlik üçün `decimal(18,2)` və `MidpointRounding.AwayFromZero` istifadə olunur (`OrderPricingService.cs`).
2. **Niyə bütün controller-lərdə `AppDbContext` istifadə etmirsiniz?**
   Məsuliyyətlərin ayrılması (SRP) üçün: Controller yalnız HTTP qatını idarə edir, biznes məntiqi Service-lərdə, DB sorğuları isə Repository-lərdə toplanır.
3. **İstifadəçi `POST /api/auth/register` sorğusunda `"role": "Admin"` göndərsə nə baş verir?**
   `RegisterRequest` DTO-sunda `Role` sahəsi yoxdur və `AuthService.RegisterAsync` həmişə sabit olaraq `Role = UserRole.Customer` təyin edir — heç kim ictimai qeydiyyatla Admin ola bilməz.
4. **Admin hesabı sistemə necə əlavə olunur?**
   Tətbiq işə düşəndə `AdminSeederHostedService` vasitəsilə `AdminSeeder.SeedAsync` işləyir və konfiqurasiyadakı (`AdminSeedSettings`, User Secrets) məlumatlarla idempotent şəkildə ilkin Admin yaradır.
5. **Parol niyə 72 UTF-8 baytdan uzun ola bilməz?**
   BCrypt alqoritmi 72 baytdan sonrasını səssiz kəsir. Səssiz kəsilmənin qarşısını almaq üçün `BCryptPasswordHasher.ExceedsMaxByteLength` 72 baytdan uzun parolları `400 Bad Request` ilə rədd edir.
6. **BCrypt `WorkFactor` artırılarsa köhnə istifadəçilərin parolları sıradan çıxırmı?**
   Xeyr. Hər BCrypt hash-i öz work factor-unu daxilində saxlayır (`$2a$12$...`), ona görə `BCrypt.Verify` həm köhnə, həm yeni hash-ləri problemsiz doğrulayır (`PasswordHashingSettings.cs`).
7. **Səhv e-poçtla və səhv parolla login olduqda niyə eyni mesaj qayıdır?**
   Hesab aşkarlama (account enumeration) hücumunun qarşısını almaq üçün `AuthService.LoginAsync` hər iki halda eyni `401` (`"Invalid email or password."`) mesajını qaytarır.
8. **JWT imzası saxtalaşdırılsa və ya `alg: none` göndərilsə nə olur?**
   `ServiceCollectionExtensions.cs`-də `RequireSignedTokens = true`, `ValidAlgorithms = [HS256]`, `ValidateIssuer`, `ValidateAudience` və `ClockSkew = TimeSpan.Zero` aktivdir — belə token-lər `401` ilə rədd edilir.
9. **Müştəri başqa müştərinin sifariş ID-sini `GET /api/orders/{id}` ünvanına göndərsə nə baş verir?**
   `OrderService.GetCustomerOrderByIdAsync` sorğunu JWT-dən alınan `UserId` ilə birlikdə filtr edir (`GetByIdForUserWithDetailsAsync`) və başqasının sifarişi üçün `404 Not Found` qaytarır (IDOR qoruması).
10. **Müştəri `GET /api/orders?customerId=...` yazıb başqasının sifarişlərini görə bilərmi?**
    Xeyr. `OrderController.GetMyOrders` `customerId` və `userId` parametrlərini dərhal `400 Bad Request` ilə rədd edir, həmçinin `TotalCount` yalnız öz sifarişlərini sayır.
11. **Müştəri sifariş göndərəndə JSON-a `"totalAmount": 0.01` əlavə etsə nə olur?**
    `CreateOrderRequest` üzərində `[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]` atributu var — tanınmayan və qorunan sahələr dərhal `400 Bad Request` qaytarır.
12. **Niyə `OrderPreview` (`POST /api/orders/preview`) bazaya heç nə yazmır?**
    Preview sadəcə qiyməti göstərmək üçündür; səbət və ya qiymət rezervasiyası yaratmır. Real `POST /api/orders` həmişə cari DB qiymətləri ilə yenidən hesablama aparır.
13. **Məhsulun qiyməti dəyişdiriləndə köhnə sifarişlərin məbləği niyə dəyişmir?**
    Çünki `Order`, `OrderItem` və `OrderItemIngredient` cədvəllərində sifariş anının tam tarixi snapshot-ları (`ProductNameSnapshot`, `BasePriceSnapshot`, `UnitPrice`, `LineTotal`, `TotalAmount`) saxlanır.
14. **Eyni sifarişdə iki fərqli fərdiləşdirilmiş Cheeseburger ola bilərmi?**
    Bəli. `OrderItems` cədvəlində `(OrderId, ProductId)` üzərində unikal məhdudiyyət bilərəkdən qoyulmayıb — bir sətir soğansız+pendirli (`8.30`), digər sətir standart (`7.50`) ola bilər.
15. **Sifarişin 3-cü məhsulunda xəta olarsa ilk 2 məhsul bazaya düşürmü?**
    Xeyr. `OrderService.CreateOrderAsync` bütün sifariş yaratmanı `IsolationLevel.RepeatableRead` tranzaksiyası daxilində atomik icra edir; xəta baş verdikdə heç bir sətir yazılmır.
16. **Pulsuz çatdırılma (`>= 50 AZN`) endirimdən əvvəlki yoxsa sonrakı məbləğə görə hesablanır?**
    Endirimdən əvvəlki `Subtotal`-a görə (`OrderPricingService.CalculateDeliveryFee`). Məsələn, `Subtotal = 50.00 AZN` olduqda 15% endirimdən sonra `42.50 AZN` qalsa da, çatdırılma pulsuzdur (`0.00 AZN`).
17. **Məhsulu niyə fiziki `DELETE` etmirsiniz, deaktiv edirsiniz?**
    Tarixi sifarişlərin xarici açar bütövlüyünü (`DeleteBehavior.Restrict`) və satış hesabatlarının düzgünlüyünü qorumaq üçün soft-deactivation (`IsActive = false`) istifadə olunur.
18. **Kateqoriya deaktiv edildikdə içindəki məhsullar menyuda görünürmü?**
    Xeyr. `ProductAvailabilityRules.IsAvailable` həm məhsulun, həm kateqoriyasının, həm də məcburi/default inqrediyentlərinin aktiv olmasını yoxlayır.
19. **Müştəri `Confirmed` olmuş sifarişi ləğv edə bilərmi?**
    Xeyr. Müştəri yalnız öz `Pending` sifarişini ləğv edə bilər; `Confirmed` üçün `409 Conflict` qayıdır (`OrderStatusService.CanCustomerCancel`). Admin isə həm `Pending`, həm `Confirmed` sifarişi ləğv edə bilər.
20. **Eyni anda Admin sifarişi `Confirmed`, Müştəri isə `Cancelled` etməyə çalışsa nə baş verir?**
    `OrderRepository.TryUpdateStatusAsync` atomik SQL `UPDATE Orders SET Status = @new WHERE Id = @id AND Status = 'Pending'` icra edir. Yalnız biri uğurlu (`200`), ikincisi `0` sətir təsirləndiyinə görə `409 Conflict` alır.
21. **Niyə `Order` cədvəlində composite indekslər (`IX_Orders_Status_CreatedAt`, `IX_Orders_UserId_CreatedAt`) yaradılıb?**
    Filtrləmə və tarix üzrə sıralama/səhifələmə sorğularının SQL Server-də sürətli index seek ilə işləməsi və tək-sütunlu dublikat indekslərə ehtiyac qalmaması üçün (`OptimizeOrderQueries` miqrasiyası).
22. **Tarix filtrləməsi `toDate=2026-11-30` verildikdə `23:59:59`-u necə əhatə edir?**
    `UtcDateRangeValidator` növbəti günün başlanğıcı ilə exclusive sərhəd (`CreatedAt < 2026-12-01T00:00:00Z`) tətbiq edir — beləliklə bütün UTC günü dəqiq daxil olur.
23. **Satış hesabatlarında `Completed` sifariş sayı `0` olarsa sıfıra bölmə xətası olurmu?**
    Xeyr. `ReportService.CalculateAverageOrderAmount` `completedOrders <= 0` olduqda `0.00m` qaytarır.
24. **Top 5 məhsul hesabatı bütün sifarişləri yaddaşa (RAM) yükləyirmi?**
    Xeyr. `ReportRepository.GetTopSellingProductsAsync` `GROUP BY ProductId`, `SUM(CAST(Quantity AS bigint))`, `ORDER BY` və `TOP (5)` əməliyyatlarını birbaşa SQL Server-də icra edir.
25. **Məhsulun adı dəyişdirildikdə Top 5 hesabatında iki ayrı sətir kimi düşürmü?**
    Xeyr. Qruplaşdırma ada yox, `ProductId`-yə görə aparılır; ad isə uyğun tamamlanmış sifarişlərin ən son `ProductNameSnapshot` dəyərindən götürülür.
26. **Xəta baş verdikdə stack trace istifadəçiyə görünürmü?**
    Xeyr. `GlobalExceptionHandler` bütün xətaları RFC 7807 `ProblemDetails` formatına çevirir, `500` xətalarında yalnız ümumi mesaj və təhlükəsiz `traceId` qaytarır.
27. **Brute-force hücumlarının qarşısını necə alırsınız?**
    ASP.NET Core daxili Rate Limiting (`RateLimitingSettings`) `/api/auth/login` və `/api/auth/register` endpoint-lərini IP üzrə məhdudlaşdırır və limit aşımında `429 Too Many Requests` + `Retry-After` qaytarır.
28. **Hücumçu saxta `X-Forwarded-For` başlığı göndərərək rate limit-i keçə bilərmi?**
    Xeyr. Rate limiter yalnız `HttpContext.Connection.RemoteIpAddress` istifadə edir və yoxlanmamış client başlıqlarına etibar etmir.
29. **Gizli açarlar (`SecretKey`, Admin parolu) niyə `appsettings.json`-da yoxdur?**
    Git-də gizli məlumatların sızmaması üçün `appsettings.json`-da yalnız `REPLACE_*` placeholder-ları var; real dəyərlər `.NET User Secrets` və ya git-ignored `appsettings.Local.json`-da saxlanır.
30. **Avtomatlaşdırılmış testlər keçdisə layihə 100% təhlükəsizdir demək olar?**
    Xeyr. Testlər biznes və əsas təhlükəsizlik qaydalarını təsdiqləyir, lakin real Production mühiti üçün paylanmış (Redis) rate limiter, reverse proxy `ForwardedHeaders`, konkret `AllowedHosts`/CORS siyahısı və token ləğvi (revocation) kimi əlavə addımlar nəzərə alınmalıdır.


---

## 3. 5 Dəqiqəlik Layihə Təqdimat Ssenarisi (Azərbaycan dilində)

### 0:00 – 0:45 | Giriş və Layihənin Məqsədi
> "Salam hörmətli müəllim. Bu gün təqdim etdiyim layihə **QuickBite Fast Food Ordering Web API**-dir. Bu sistem fast-food restoranları üçün tam server-tərəfli REST API backend-idir. Layihə **.NET 10**, **C# 14**, **ASP.NET Core Web API**, **Entity Framework Core 10** və **MS SQL Server** üzərində qurulub. Sistemdə iki əsas rol var: **Admin** menyunu, sifariş statuslarını və satış hesabatlarını idarə edir; **Customer** isə menyuya baxır, burgerləri fərdiləşdirir, qiyməti əvvəlcədən hesablayır (`preview`), sifariş verir və öz sifarişlərini izləyir."

### 0:45 – 1:45 | Memarlıq və Verilənlər Bazası
> "Layihə tək layihəli, lakin qatlara ayrılmış arxitekturaya malikdir: `Domain`, `Persistence`, `Application` və `Infrastructure`. Controller-lər tam nazikdir və heç vaxt `AppDbContext`-ə birbaşa müraciət etmirlər; bütün biznes qaydaları Service-lərdə, SQL sorğuları isə Generic Repository və ixtisaslaşmış repository-lərdə yerləşir. Bütün entity-lər `BaseEntity`-dən miras alır, primary key kimi zaman sıralı `Guid.CreateVersion7()` istifadə olunur və bütün maliyyə sütunları `decimal(18,2)` kimi saxlanır. Bazada 8 cədvəl və 6 EF Core miqrasiyası var. Tarixi sifarişlər menyudakı sonrakı dəyişikliklərdən qorunmaq üçün tam **snapshot** sütunları (`ProductNameSnapshot`, `BasePriceSnapshot`, `UnitPrice`, `TotalAmount`) və `Restrict` xarici açarları ilə saxlanır."

### 1:45 – 3:00 | Əsas Biznes Məntiqi: Fərdiləşdirmə, Endirim və Status Axını
> "Sistemin ən maraqlı hissələrindən biri məhsul fərdiləşdirməsidir (`ProductCustomizationService`). Məsələn, bazası `7.50 AZN` olan Cheeseburger-də məcburi inqrediyentləri (`Burger Bun`, `Beef Patty`) silmək olmaz, lakin soğanı çıxarıb (`-0.20`) əlavə pendir artırdıqda (`+1.00`) vahid qiymət serverdə `8.30 AZN`, 2 ədəd üçün `16.60 AZN` hesablanır. `OrderPricingService` isə avtomatik endirim (`30 AZN`-dən `10%`, `50 AZN`-dən `15%`) və çatdırılma qaydalarını tətbiq edir (`Delivery < 50 AZN` olduqda `2.50 AZN`, endirimdən əvvəl `>= 50 AZN` olduqda pulsuz). Sifariş yaratma `RepeatableRead` tranzaksiyasında atomik işləyir, status keçidləri (`Pending -> Confirmed -> Preparing -> Ready -> Completed`) isə paralel sorğulardan atomik SQL şərti yeniləmə (`WHERE Status = @expected`) ilə qorunur."

### 3:00 – 4:15 | Filtrləmə, Satış Hesabatları və Təhlükəsizlik
> "Sifarişlərin siyahısı birbaşa SQL Server-də tarix (`CreatedAt` UTC), status, sifariş növü üzrə filtrlənir, allowlist ilə sıralanır və `PagedResponse<T>` ilə səhifələnir. Admin satış hesabatları (`sales-summary` və `top-selling-products`) yalnız `Completed` sifarişləri SQL Server-də aqreqasiya edir. Təhlükəsizlik tərəfdə parollar konfiqurasiya edilə bilən BCrypt ilə hash-lənir, JWT `HS256` + `iss`/`aud`/`exp` ilə yoxlanır, müştərilər başqasının sifarişini görə bilmir (`404`), login/qeydiyyat endpoint-ləri IP əsaslı Rate Limiting (`429`) ilə qorunur və bütün xətalar `ProblemDetails` (`traceId` ilə) formatında qayıdır."

### 4:15 – 5:00 | Yekun və Canlı Demo Keçidi
> "Layihə həm Debug, həm Release rejimində 0 xəta və 0 xəbərdarlıqla yığılır, NuGet paketlərində 0 zəiflik var və bütün avtomatlaşdırılmış unit, SQL, paralellik, təhlükəsizlik və end-to-end testlər uğurla keçib. İndi icazənizlə Scalar (`http://localhost:5180/scalar/v1`) üzərindən canlı nümayişi göstərim."

---

## 4. Praktik API Nümayiş Ardıcıllığı (Scalar / Postman Demo Planı)

1. **API-ni işə salın** (istəsəniz Demo Menyu ilə):
   ```powershell
   $env:DemoDataSeedSettings__Enabled="true"
   dotnet run --project Api/Api.csproj --launch-profile http
   ```
   Brauzerdə `http://localhost:5180/scalar/v1` açın.
2. **İctimai Menyu (`[AllowAnonymous]`)**: `GET /api/menu` çağırıb aktiv kateqoriyaları və 10 məhsulu göstərin.
3. **Müştəri Qeydiyyatı və Girişi**: `POST /api/auth/register` -> `POST /api/auth/login` -> alınan `Customer` JWT token-i Scalar Bearer bölməsinə yapışdırın.
4. **Cheeseburger Fərdiləşdirməsi (`8.30 AZN`)**: `POST /api/products/{cheeseburgerId}/customize` (Onion çıxar, Cheese əlavə et, `quantity: 2`) → `customizedUnitPrice: 8.30`, `totalPrice: 16.60`.
5. **Sifariş Preview və Yaratma (`33.19 AZN`)**: `POST /api/orders/preview` → `subtotal: 34.10`, `discountPercentage: 10`, `discountAmount: 3.41`, `deliveryFee: 2.50`, `totalAmount: 33.19` → sonra `POST /api/orders` (`201 Created`, `status: "Pending"`).
6. **Təhlükəsizlik Nümayişi**: `Customer` token-i ilə `GET /api/admin/reports/sales-summary` çağırın → **`403 Forbidden`**.
7. **Admin İdarəetməsi və Status Axını**: `POST /api/auth/login` (Admin) → `PATCH /api/admin/orders/{id}/status` ilə `Confirmed -> Preparing -> Ready -> Completed` addımlarını göstərin (və terminal `Completed` sifarişin ləğv cəhdinin **`409 Conflict`** qaytardığını göstərin).
8. **Satış Hesabatları**: `GET /api/admin/reports/sales-summary` (`totalRevenue: 33.19`, `averageOrderAmount: 33.19`) və `GET /api/admin/reports/top-selling-products` (`rank: 1`, `Cheeseburger`, `totalQuantitySold: 3`).
