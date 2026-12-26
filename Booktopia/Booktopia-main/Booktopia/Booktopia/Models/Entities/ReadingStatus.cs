namespace Booktopia.Models.Entities
{
    public enum ReadingStatus
    {
        WantToRead,
        Reading,
        Read
    }

    public static class ReadingStatusExtensions
    {
        public static string GetDisplayName(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "Want to read",
                ReadingStatus.Reading => "Reading",
                ReadingStatus.Read => "Read",
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
            };
        }
    }
}
