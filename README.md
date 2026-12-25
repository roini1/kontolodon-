# Madura Street Racing (Unity Android)

Proyek game balap jalanan malam bergaya *NFS: Underground* berlatar Pulau Madura (Jembatan Suramadu, Bangkalan, Sampang, Pamekasan, Sumenep).

## Struktur Folder
- `.github/workflows/build-android.yml` — Workflow GitHub Actions untuk build APK Android otomatis via GameCI.
- `Assets/Scripts/` — Seluruh script C# inti (`ArcadeCarController.cs`, `CarCustomization.cs`, `RaceManager.cs`, `MaduraTrackWaypoints.cs`, `GameHUD.cs`, `MaduraSuramaduGenerator.cs`).
- `ProjectSettings/ProjectVersion.txt` — Versi Unity (`6000.0.28f1`).

## Cara Build APK via GitHub Actions
1. Ekstrak ZIP ini lalu push seluruh isinya ke repository GitHub kamu.
2. Tambahkan **3 GitHub Secrets** di **Settings → Secrets and variables → Actions**:
   - `UNITY_EMAIL`
   - `UNITY_PASSWORD`
   - `UNITY_LICENSE` (isi file lisensi `.ulf` Unity)
3. Masuk ke tab **Actions** → jalankan **Build Madura Street Racing APK**.
4. Setelah selesai, unduh artifact **MaduraStreetRacing-APK**, ekstrak, lalu install file `.apk` di HP Android-mu.

## Cara Pasang Scene di Unity
Buat scene `Assets/Scenes/MainTrack.unity`, tambahkan **Empty GameObject** bernama `GameManager`, lalu attach script **`MaduraSuramaduGenerator.cs`** agar lintasan Jembatan Suramadu dan mobil pemain langsung muncul otomatis saat game dijalankan.
