using System;

namespace BusinessTeir.BTO.Utility
{
    public class SystemUtils
    {
        public static Int32 SCROLL_AMOUNT = 20;

        public static String GetCurrentMillis()
        {
            DateTime Jan1St1970 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return ((long)((DateTime.UtcNow - Jan1St1970).TotalMilliseconds)).ToString();
        }
    }
}
