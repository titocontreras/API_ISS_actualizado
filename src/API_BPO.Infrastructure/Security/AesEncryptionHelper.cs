using System.Security.Cryptography;
using System.Text;

namespace API_BPO.Infrastructure.Security;

/// <summary>
/// Utilidad de cifrado AES-256-CBC que reemplaza al antiguo TripleDES.
/// La clave y el IV se deben almacenar en variables de entorno o secretos,
/// nunca hardcodeados en código fuente.
/// </summary>
public static class AesEncryptionHelper
{
    /// <summary>
    /// Cifra texto plano con AES-256-CBC.
    /// </summary>
    /// <param name="plainText">Texto a cifrar.</param>
    /// <param name="keyBase64">Clave de 32 bytes en Base64.</param>
    /// <param name="ivBase64">IV de 16 bytes en Base64.</param>
    public static string Encrypt(string plainText, string keyBase64, string ivBase64)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plainText);
        var key = Convert.FromBase64String(keyBase64);
        var iv = Convert.FromBase64String(ivBase64);

        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
        return Convert.ToBase64String(cipherBytes);
    }

    /// <summary>
    /// Descifra texto cifrado con AES-256-CBC.
    /// </summary>
    public static string Decrypt(string cipherTextBase64, string keyBase64, string ivBase64)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cipherTextBase64);
        var key = Convert.FromBase64String(keyBase64);
        var iv = Convert.FromBase64String(ivBase64);

        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        var cipherBytes = Convert.FromBase64String(cipherTextBase64);
        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
        return Encoding.UTF8.GetString(plainBytes);
    }

    /// <summary>
    /// Hash SHA-256 para contraseñas (para comparar con lo almacenado en DB).
    /// </summary>
    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
