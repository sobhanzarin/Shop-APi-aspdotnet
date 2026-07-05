using System.Text.RegularExpressions;

namespace Common.Domain.Utilities
{
    public static class SlugHelper
    {
        /// <summary>
        /// تبدیل متن به Slug مناسب برای URL
        /// </summary>
        /// <param name="text">متن ورودی (مثلاً عنوان محصول)</param>
        /// <returns>اسلاگ تولید شده</returns>
        public static string GenerateSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // 1. تبدیل به حروف کوچک و حذف فاصله‌های اضافی
            var slug = text.ToLower().Trim();

            // 2. جایگزینی فاصله‌ها با خط تیره
            slug = Regex.Replace(slug, @"\s+", "-");

            // 3. حذف کاراکترهای غیرمجاز (فقط حروف انگلیسی، اعداد و خط تیره)
            slug = Regex.Replace(slug, @"[^a-z0-9\-]", "");

            // 4. حذف خط تیره‌های تکراری
            slug = Regex.Replace(slug, @"-{2,}", "-");

            // 5. حذف خط تیره از ابتدا و انتهای رشته
            slug = slug.Trim('-');

            return slug;
        }
    }
}