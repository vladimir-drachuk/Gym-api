namespace GymApi.Model
{
    /// <summary>
    /// Payload for SignalR ReceiveNotification (admin broadcast).
    /// </summary>
    public sealed record NotificationPayload
    {
        public string Message { get; init; } = string.Empty;

        public DateTime Timestamp { get; init; }
    }
}
