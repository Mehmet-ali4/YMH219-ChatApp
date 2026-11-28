namespace ChatApp.Common;

/// <summary>
/// Protokol sabitleri ve kullanıcı adı doğrulama kuralları.
/// Sihirli sayı/metin kullanılmaması için tüm sınırlar buradadır.
/// </summary>
public static class ChatProtocol
{
    public const char Delimiter = '|';
    public const int DefaultPort = 5000;
    public const int MaxUsernameLength = 20;
    public const int MaxMessageLength = 500;
    public const int ConnectTimeoutSeconds = 5;

    public const string ServerSender = "Server";
    public const string ServerClosedText = "Sunucu kapatıldı";
    public const string UsernameInUseText = "Kullanıcı adı kullanımda";
    public const string UsernameEmptyText = "Kullanıcı adı boş olamaz";
    public static readonly string UsernameTooLongText =
        $"Kullanıcı adı en fazla {MaxUsernameLength} karakter olabilir";
    public const string UsernameDelimiterText = "Kullanıcı adı '|' karakteri içeremez";
    public const string JoinRequiredText = "İlk mesaj Join olmalıdır";

    /// <summary>
    /// Kullanıcı adı kurallarını kontrol eder. Geçerliyse null, aksi halde hata metni döner.
    /// </summary>
    public static string? ValidateUsername(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return UsernameEmptyText;
        }

        string trimmed = username.Trim();
        if (trimmed.Length > MaxUsernameLength)
        {
            return UsernameTooLongText;
        }

        if (trimmed.Contains(Delimiter))
        {
            return UsernameDelimiterText;
        }

        return null;
    }
}
