namespace ChatApp.Common;

/// <summary>
/// Tek satırlık protokol mesajı: TYPE|SENDER|TEXT
/// </summary>
public sealed class ChatMessage
{
    public MessageType Type { get; set; }
    public string Sender { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public string ToProtocolLine()
    {
        return $"{Type}{ChatProtocol.Delimiter}{Sender}{ChatProtocol.Delimiter}{Text}";
    }

    /// <summary>
    /// Gelen satırı ayrıştırır. TEXT içinde '|' olabileceği için en fazla 3 parçaya bölünür.
    /// </summary>
    public static bool TryParse(string? line, out ChatMessage? msg)
    {
        msg = null;
        if (string.IsNullOrWhiteSpace(line))
        {
            return false;
        }

        string[] parts = line.Split(ChatProtocol.Delimiter, 3);
        if (parts.Length < 2)
        {
            return false;
        }

        if (!Enum.TryParse(parts[0], ignoreCase: true, out MessageType type))
        {
            return false;
        }

        if (!Enum.IsDefined(typeof(MessageType), type))
        {
            return false;
        }

        msg = new ChatMessage
        {
            Type = type,
            Sender = parts[1],
            Text = parts.Length > 2 ? parts[2] : string.Empty,
            Timestamp = DateTime.Now
        };
        return true;
    }
}
