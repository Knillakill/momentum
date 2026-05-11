using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Momentum.Utils
{
    /// <summary>
    /// Chiffrement AES-256-CBC pour les données sensibles stockées localement.
    /// La clé est dérivée de l'identifiant unique du device (PBKDF2, 10 000 itérations).
    /// </summary>
    public static class AESEncryption
    {
        private const int KeySize = 256;
        private const int BlockSize = 128;
        private const int Iterations = 10_000;
        private static readonly byte[] Salt = Encoding.UTF8.GetBytes("MomentumSalt2026");

        private static byte[] _derivedKey;

        public static void Initialize(string deviceId)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(
                Encoding.UTF8.GetBytes(deviceId),
                Salt,
                Iterations,
                HashAlgorithmName.SHA256);
            _derivedKey = pbkdf2.GetBytes(KeySize / 8);
        }

        public static string Encrypt(string plainText)
        {
            EnsureInitialized();
            using var aes = Aes.Create();
            aes.KeySize = KeySize;
            aes.BlockSize = BlockSize;
            aes.Key = _derivedKey;
            aes.GenerateIV();
            aes.Mode = CipherMode.CBC;

            using var encryptor = aes.CreateEncryptor();
            using var ms = new MemoryStream();

            // Préfixe l'IV dans le stream chiffré
            ms.Write(aes.IV, 0, aes.IV.Length);

            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs))
                sw.Write(plainText);

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string cipherText)
        {
            EnsureInitialized();
            var fullCipher = Convert.FromBase64String(cipherText);

            using var aes = Aes.Create();
            aes.KeySize = KeySize;
            aes.BlockSize = BlockSize;
            aes.Key = _derivedKey;
            aes.Mode = CipherMode.CBC;

            var iv = new byte[aes.BlockSize / 8];
            Array.Copy(fullCipher, 0, iv, 0, iv.Length);
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor();
            using var ms = new MemoryStream(fullCipher, iv.Length, fullCipher.Length - iv.Length);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }

        private static void EnsureInitialized()
        {
            if (_derivedKey == null)
                throw new InvalidOperationException(
                    "AESEncryption non initialisé. Appeler Initialize(deviceId) au démarrage.");
        }
    }
}
