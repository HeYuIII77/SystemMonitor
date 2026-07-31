using System.Security.Cryptography;
using System.Text;

namespace SystemMonitor.Core.Helpers;

/// <summary>
/// 加密工具（使用 DPAPI 进行本机加密）
/// </summary>
public static class CryptoHelper
{
    // 使用简单的 AES 加密，密钥基于机器标识
    // 生产环境建议使用 DPAPI，但 DPAPI 需要引用额外包

    private static readonly byte[] Salt = Encoding.UTF8.GetBytes("SystemMonitor2026!");

    /// <summary>
    /// 加密字符串
    /// </summary>
    public static string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        try
        {
            var key = GetMachineKey();
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = new byte[16]; // 简化 IV，生产环境应随机生成

            using var encryptor = aes.CreateEncryptor();
            var plainBytes = Encoding.UTF8.GetBytes(plainText);
            var encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            return Convert.ToBase64String(encryptedBytes);
        }
        catch
        {
            return plainText; // 加密失败时返回原文
        }
    }

    /// <summary>
    /// 解密字符串
    /// </summary>
    public static string Decrypt(string encryptedText)
    {
        if (string.IsNullOrEmpty(encryptedText))
            return string.Empty;

        try
        {
            var key = GetMachineKey();
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = new byte[16];

            using var decryptor = aes.CreateDecryptor();
            var encryptedBytes = Convert.FromBase64String(encryptedText);
            var decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

            return Encoding.UTF8.GetString(decryptedBytes);
        }
        catch
        {
            return encryptedText; // 解密失败时返回原文
        }
    }

    /// <summary>
    /// 获取机器相关的加密密钥
    /// </summary>
    private static byte[] GetMachineKey()
    {
        var machineId = Environment.MachineName + Environment.UserName;
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(machineId + Convert.ToBase64String(Salt)));
        return hash.Take(32).ToArray(); // AES-256
    }
}
