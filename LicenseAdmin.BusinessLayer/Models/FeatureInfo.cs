namespace LicenseAdmin.BusinessLayer.Models
{
    /// <summary>
    /// اطلاعات یک افزونه (مثل BARCODE یا SMS) برای نمایش در فرم‌ها (لیست و افزودن/ویرایش).
    ///
    /// فقط داده نگه می‌دارد و توسط FeatureService از روی جدول Features پر می‌شود.
    ///   Code       -> کد انگلیسی یکتا؛ حسابداری با همین کد افزونه را می‌شناسد.
    ///   StatusText -> «فعال» یا «غیرفعال».
    /// </summary>
    public class FeatureInfo
    {
        public int FeatureId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public string StatusText { get; set; }

    }// A.End Class
}