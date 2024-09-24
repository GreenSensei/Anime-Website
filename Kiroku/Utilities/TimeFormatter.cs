namespace Utilities
{
    public class TimeFormatter
    {
        public static string ToTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.Now - dateTime;

            if (timeSpan < TimeSpan.FromSeconds(60))
                return "a few seconds ago";
            else if (timeSpan < TimeSpan.FromMinutes(60))
                return $"{(int)timeSpan.TotalMinutes} minute{(timeSpan.TotalMinutes > 1 ? "s" : "")} ago";
            else if (timeSpan < TimeSpan.FromHours(24))
                return $"{(int)timeSpan.TotalHours} hour{(timeSpan.TotalHours > 1 ? "s" : "")} ago";
            else if (timeSpan < TimeSpan.FromDays(30))
                return $"{(int)timeSpan.TotalDays} day{(timeSpan.TotalDays > 1 ? "s" : "")} ago";
            else
                return $"{(int)timeSpan.TotalDays / 30} month{(timeSpan.TotalDays / 30 > 1 ? "s" : "")} ago";
        }
    }
}
