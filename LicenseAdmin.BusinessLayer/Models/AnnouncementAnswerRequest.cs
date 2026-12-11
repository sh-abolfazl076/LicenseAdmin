namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// درخواست ثبت «دیده شد» یا جواب یک پیام (POST /api/announcement/answer).
    ///
    /// برای پیام ساده Answer خالی است؛ برای نظرسنجی باید یکی از گزینه‌ها باشد.
    /// لایسنس و دستگاه مثل validate شناسایی می‌شوند.
    /// </summary>
    public class AnnouncementAnswerRequest
    {
        public string LicenseKey { get; set; }

        public string DeviceFingerprint { get; set; }

        public int AnnouncementId { get; set; }

        public string Answer { get; set; }

    }// A.End Class
}