using System.Security.Cryptography;
using System.Text;

namespace WebHookDemo.Infrastructure.Signing;

public static class SigningService
{
    public static string ComputeSignature(string secret, DateTimeOffset ts, string body)
    {
        var toSign = $"{ts.ToUnixTimeSeconds()}.{body}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(toSign));
        return "v1=" + Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static bool Verify(string secret, DateTimeOffset ts, string body, string providedSignature, TimeSpan allowedSkew)
    {
        if (Math.Abs((DateTimeOffset.UtcNow - ts).TotalSeconds) > allowedSkew.TotalSeconds) return false;
        var expected = ComputeSignature(secret, ts, body);
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(providedSignature));
    }
}