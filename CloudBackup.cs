using System;
using System.IO;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using System.Threading;
using Newtonsoft.Json.Linq;

namespace EnterprisePOS
{
    public static class CloudBackup
    {
        private static Timer timer;
        private static DriveService driveService;
        private static int scheduleHour = 22;

        public static void Initialize()
        {
            try
            {
                var config = JObject.Parse(File.ReadAllText("appsettings.json"));
                var credsFile = config["GoogleDrive"]?["CredentialsFile"]?.ToString() ?? "credentials.json";
                if (!File.Exists(credsFile))
                {
                    Console.WriteLine("Google credentials not present - cloud backup disabled.");
                    return;
                }

                GoogleCredential credential;
                using (var stream = new FileStream(credsFile, FileMode.Open, FileAccess.Read))
                {
                    credential = GoogleCredential.FromStream(stream).CreateScoped(DriveService.Scope.DriveFile);
                }

                driveService = new DriveService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "EnterprisePOS"
                });

                scheduleHour = config["BackupScheduleHour"]?.Value<int>() ?? 22;
                var now = DateTime.Now;
                var next = new DateTime(now.Year, now.Month, now.Day, scheduleHour, 0, 0);
                if (next < now) next = next.AddDays(1);
                var delay = next - now;
                timer = new Timer(async _ => await BackupNow(), null, delay, TimeSpan.FromHours(24));
            }
            catch { }
        }

        public static async Task BackupNow()
        {
            try
            {
                string src = Database.DbFile;
                string backupFile = $"backup_{DateTime.Now:yyyyMMdd_HHmm}.db";
                File.Copy(src, backupFile, true);

                var fileMetadata = new Google.Apis.Drive.v3.Data.File()
                {
                    Name = backupFile
                };

                using (var stream = new FileStream(backupFile, FileMode.Open))
                {
                    var request = driveService.Files.Create(fileMetadata, stream, "application/octet-stream");
                    request.Fields = "id";
                    await request.UploadAsync();
                }

                File.Delete(backupFile);
            }
            catch { }
        }
    }
}