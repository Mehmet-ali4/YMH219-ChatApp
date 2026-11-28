namespace ChatApp.Common;

/// <summary>
/// Satır tabanlı sohbet protokolündeki mesaj türleri.
/// </summary>
public enum MessageType
{
    Join,
    Ok,
    Error,
    Message,
    System,
    Leave
}
