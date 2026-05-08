# Perspektif — Seyahat Deneyim Paylaşım Uygulaması

## Proje Özeti
Kültürel filtreleme özellikli seyahat sosyal ağı. "Almanya'ya gitmiş Türklerin gözünden Berlin" gibi spesifik deneyimlere ulaşmayı sağlar.

## Teknik Yığın
- **Backend:** ASP.NET Core 9 Web API — `backend/Perspektif.API/`
- **Mobil:** React Native (Expo) — `mobile/perspektif/`
- **Veritabanı:** PostgreSQL + EF Core 9
- **Auth:** JWT Bearer Token (30 gün)
- **Fotoğraf:** Cloudinary (Sprint 2'de entegre edilecek)

## Proje Yapısı
```
Perspektif/
├── backend/Perspektif.API/
│   ├── Models/         User, Nationality, Country, Category, Experience, ExperiencePhoto
│   ├── Data/           AppDbContext (seed data dahil)
│   ├── Controllers/    AuthController, ExperiencesController, LookupsController
│   ├── Services/       TokenService
│   └── DTOs/           AuthDtos (request/response)
└── mobile/perspektif/
    └── src/
        ├── screens/    WelcomeScreen, LoginScreen, RegisterScreen, HomeScreen,
        │               ShareScreen, DiscoverScreen, ExperienceDetailScreen, ProfileScreen
        ├── navigation/ AppNavigator (Stack Navigator, auth-aware)
        ├── context/    AuthContext (JWT + user state)
        └── services/   api.ts (Axios wrapper)
```

## API Endpoint'leri
| Method | Endpoint | Auth | Açıklama |
|--------|----------|------|----------|
| POST | `/api/auth/register` | ❌ | Kayıt |
| POST | `/api/auth/login` | ❌ | Giriş |
| GET | `/api/lookups/nationalities` | ❌ | Milliyet listesi |
| GET | `/api/lookups/countries` | ❌ | Ülke listesi |
| GET | `/api/lookups/categories` | ❌ | Kategori listesi |
| GET | `/api/experiences?countryId=&nationalityId=` | ❌ | Filtrelenmiş deneyimler |
| GET | `/api/experiences/{id}` | ❌ | Deneyim detayı |
| POST | `/api/experiences` | ✅ | Deneyim oluştur |
| POST | `/api/experiences/{id}/photos` | ✅ | Fotoğraf ekle |
| GET | `/api/experiences/user/{userId}` | ❌ | Kullanıcı deneyimleri |

## Veritabanı Bağlantısı
`appsettings.json` → `ConnectionStrings:DefaultConnection`
Varsayılan: `Host=localhost;Port=5432;Database=perspektif;Username=postgres;Password=postgres`

## Çalıştırma
```bash
# Backend (PostgreSQL kurulu olmalı)
cd backend/Perspektif.API
dotnet run

# Mobil
cd mobile/perspektif
npx expo start
```

---

## Agent Ekibi

### 👑 Lider Agent
`"Sen Lider Agent olarak çalış."`
Görev dağılımı, sprint planlaması, mimari kararlar.

### 🗄️ Backend Agent
`"Sen Backend Agent olarak çalış."`
`backend/Perspektif.API/` — Controllers, Services, Models, Data, DTOs

### 📱 Frontend Agent
`"Sen Frontend Agent olarak çalış."`
`mobile/perspektif/src/` — screens, navigation, context, services

### 🗃️ Veritabanı Agent
`"Sen Veritabanı Agent olarak çalış."`
Entity'ler, DbContext, Migration'lar, sorgu optimizasyonu

---

## Kritik Notlar
- `API_URL` → `mobile/perspektif/src/services/api.ts` → Android emülatör: `10.0.2.2`, iOS: `localhost`, gerçek cihaz: kendi IP
- Migration komutu: `dotnet ef migrations add X --project Perspektif.API`
- JWT süresi: 30 gün
- Seed data: 10 milliyet, 12 ülke, 8 kategori (AppDbContext.OnModelCreating)
