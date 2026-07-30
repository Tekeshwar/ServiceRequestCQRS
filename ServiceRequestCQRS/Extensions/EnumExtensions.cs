namespace ServiceRequestCQRS.Extensions
{
    public static class EnumExtensions
    {
        public static string Value(this Enum value)
        {
            return value.ToString();
        }
    }
}
