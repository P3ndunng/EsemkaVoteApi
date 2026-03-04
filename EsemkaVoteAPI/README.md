# EsemkaVote API - Panduan Setup

## Langkah 1: Jalankan Database
1. Buka SSMS
2. Buka file `Database.sql`
3. Klik Execute
4. Pastikan ada 3 employees, 2 events, 7 kandidat

## Langkah 2: Setup Project
1. Install .NET 8 SDK dari https://dotnet.microsoft.com/download/dotnet/8.0
2. Ekstrak folder ini ke lokasi yang mudah, contoh: `C:\Projects\EsemkaVoteAPI`
3. Edit `appsettings.json` — sesuaikan connection string:
   ```
   "Server=NAMASERVER\\INSTANCE;Database=EsemkaVote;..."
   ```
   Ganti `LAPTOP-8NDNTV58\\MSSQLSERVER01` dengan nama server kamu
   (cek di SSMS bagian kiri atas "Object Explorer")

## Langkah 3: Jalankan API

### Cara A - Via Visual Studio 2022 (Recommended)
1. Buka Visual Studio 2022
2. File → Open → Project/Solution
3. Pilih file `EsemkaVote.API.csproj`
4. Klik tombol **Run (▶)** atau tekan F5

### Cara B - Via PowerShell
```powershell
cd C:\Projects\EsemkaVoteAPI
dotnet restore
dotnet run
```
API berjalan di: http://localhost:5000
Swagger UI: http://localhost:5000/swagger

## Langkah 4: Copy Foto Kandidat
Copy semua file .jpg dari folder API lama:
```
C:\Users\METAVERSE3\Downloads\D2 - Mobile 1\D2 - Mobile 1\API\API\wwwroot\images\
```
Ke folder baru:
```
C:\Projects\EsemkaVoteAPI\wwwroot\images\
```

## Akun Login (semua password: password123)
- admin@esemka.com
- guru@esemka.com  
- siswa@esemka.com

## Endpoint API
| Method | URL | Auth | Keterangan |
|--------|-----|------|------------|
| POST | /api/auth | ❌ | Login |
| GET | /api/voting-events?empID=1 | ❌ | List voting |
| GET | /api/voting-candidates/{id} | ✅ Bearer | List kandidat |
| POST | /api/vote/{eventID} | ✅ Bearer | Kirim suara |

## Troubleshooting
- **"Cannot open database"**: Cek connection string di appsettings.json
- **401 Unauthorized**: Pastikan Bearer token dikirim di header
- **Port 5000 sudah dipakai**: Jalankan `Stop-Process -Id (Get-NetTCPConnection -LocalPort 5000).OwningProcess -Force`
