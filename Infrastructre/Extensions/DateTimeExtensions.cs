namespace Infrastructre.Extensions
{
    public static class DateTimeExtensions
    {
        private static readonly TimeZoneInfo PalestineTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Gaza");

        public static DateTime ToPalestineTime(this DateTime utcDateTime)
        {
            // تأكد من أن نوع التاريخ هو UTC قبل التحويل
            var utc = DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
            return TimeZoneInfo.ConvertTimeFromUtc(utc, PalestineTimeZone);
        }        
    }

}
