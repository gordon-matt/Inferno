using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Indonesian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Tambahkan kunci akun layanan." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Tambah blok skrip" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analitik" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Kunci sudah disimpan. Biarkan ini kosong untuk menyimpannya." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analytics tidak dapat dihubungi." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 hari" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 hari" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 hari" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Perangkat" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Komputer meja, ponsel, dan tablet selama 28 hari terakhir." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics mengembalikan respons kosong." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "Kunci akun layanan bukan JSON yang valid." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Tempelkan kunci JSON akun layanan yang memiliki akses Penampil ke properti. Kunci ini hanya dipakai untuk membaca laporan." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "Kunci memerlukan email klien dan kunci privat." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google tidak menerima kunci akun layanan." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "Kunci akun layanan tidak dapat dibaca." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Kelola Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Simpan ID pengukuran, properti Analytics, dan akun layanan yang digunakan dasbor." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Dari tag Google, misalnya G-AB12CD34. Blok konten dapat menimpanya." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID pengukuran" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "ID pengukuran harus terlihat seperti G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Biarkan kosong untuk menggunakan ID pengukuran dari pengaturan Google Analytics. Tambahkan blok ke zona Scripts agar berjalan di setiap halaman." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Tidak ada tampilan halaman dalam 28 hari terakhir." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Tidak ada sesi dalam 28 hari terakhir." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Tidak ada pengunjung dalam 28 hari terakhir." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Tidak ada kunjungan dalam rentang ini." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Tambahkan ID properti GA4 dan kunci akun layanan untuk menampilkan jumlah pengunjung." },
        { GoogleAnalyticsLocalizableStrings.Page, "Halaman" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "ID numerik properti GA4. Administrasi, Pengaturan properti." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "ID properti" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "ID properti harus berupa nomor dari properti GA4, atau properties/ diikuti nomor tersebut." },
        { GoogleAnalyticsLocalizableStrings.Range, "Rentang" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics menolak permintaan." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Pengaturan Google Analytics disimpan." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "ID pengukuran dikirim bersama setiap halaman." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Kunci akun layanan" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Pengaturan Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "ID pengukuran dikirim bersama setiap halaman. Properti dan akun layanan memasok widget dasbor." },
        { GoogleAnalyticsLocalizableStrings.Show, "Tampilkan" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Hari ini" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Halaman teratas" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "Halaman yang paling banyak dilihat dalam 28 hari terakhir." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Lalu lintas" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Pengunjung dan tayangan halaman selama 7, 28, atau 90 hari terakhir." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Sumber lalu lintas" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Asal kunjungan dalam 28 hari terakhir." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics mengembalikan respons yang tidak dapat dibaca." },
        { GoogleAnalyticsLocalizableStrings.Views, "Tayangan" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} tayangan" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Pengunjung" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Pengguna aktif dan tampilan halaman untuk hari ini, 7 hari terakhir, dan 28 hari terakhir." },
    };
}
