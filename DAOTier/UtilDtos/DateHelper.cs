namespace DAOTier.UtilDtos
{
    public class DateHelper
    {
        public static DateTime GetCurrentDateTime()
        {
            return DateTime.Now;
        }

        public static DateTime RoundUp(DateTime dateTime)
        {
            var minute = dateTime.Minute;

            var retDateTime = (minute / 15) switch
            {
                0 => new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0),
                1 => new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 30, 0),
                2 => new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 30, 0),
                3 => new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0).AddHours(1),
                _ => dateTime
            };

            return retDateTime;
        }
    }
}