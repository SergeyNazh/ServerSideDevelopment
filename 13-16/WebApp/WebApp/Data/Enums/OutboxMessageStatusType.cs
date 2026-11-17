namespace WebApp.Data.Enums
{
    public enum OutboxMessageStatusType : byte
    {
        Wait = 0,
        Processed = 1,
        Failed = 2
    }
}
