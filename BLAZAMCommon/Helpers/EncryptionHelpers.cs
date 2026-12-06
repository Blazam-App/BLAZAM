using BLAZAM.Common.Data;
using System.Security;

namespace BLAZAM.Helpers
{
    /// <summary>
    /// Provides extension methods to simplify encryption and decryption operations using the application's central <see cref="BLAZAM.Common.Data.Encryption"/> service.
    /// </summary>
    public static class EncryptionHelpers
    {
        /// <summary>
        /// Decrypts a ciphertext string into an object of the specified type.
        /// </summary>
        /// <remarks>
        /// Relies on <see cref="BLAZAM.Common.Data.Encryption.Instance"/>. If decryption fails (e.g., due to invalid format, incorrect key, or if the input is null), this method returns default(T).
        /// </remarks>
        /// <typeparam name="T">The type to decrypt the object to.</typeparam>
        /// <param name="input">The ciphertext string to decrypt. If null, default(T) is returned.</param>
        /// <returns>The decrypted object, or default(T) if decryption fails or input is null.</returns>
        public static T? Decrypt<T>(this string? input)
        {
            if (input == null)
            {
                return default(T);
            }
            return Encryption.Instance.DecryptObject<T>(input);
        }

        /// <summary>
        /// Decrypts a ciphertext string into a plain text string.
        /// </summary>
        /// <remarks>
        /// Relies on <see cref="BLAZAM.Common.Data.Encryption.Instance"/>. If decryption fails or the input is null, this method returns an empty string.
        /// </remarks>
        /// <param name="input">The ciphertext string to decrypt. If null, an empty string is returned.</param>
        /// <returns>The decrypted string, or an empty string if decryption fails or input is null.</returns>
        public static SecureString? Decrypt(this string? input)
        {
            if (input == null)
            {
                return null;
            }
            var str = Encryption.Instance.DecryptObject<string>(input);
            return str == null ? null : str.ToSecureString();
        }
        /// <summary>
        /// Asynchronously decrypts the specified string and converts the result to the requested type.
        /// </summary>
        /// <typeparam name="T">The type to convert the decrypted value to.</typeparam>
        /// <param name="input">The encrypted string to decrypt.</param>
        /// <returns>A task that represents the asynchronous operation and contains the decrypted value converted to the
        /// specified type.</returns>
        public static async Task<T?> DecryptAsync<T>(this string? input)
        {
            return await Task.Run(() => input.Decrypt<T>());
        }
        /// <summary>
        /// Asynchronously decrypts the specified string value and returns the decrypted text.
        /// </summary>
        /// <param name="input">The encrypted string value to decrypt.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the decrypted string, or <see
        /// langword="null"/> if decryption produces no value.</returns>
        public static async Task<SecureString?> DecryptAsync(this string? input)
        {
            if (input == null)
            {
                return null;
            }
            return await Task.Run(() => input.Decrypt());
        }
        /// <summary>
        /// Encrypts an object into a ciphertext string.
        /// </summary>
        /// <remarks>
        /// Relies on <see cref="Encryption.Instance"/>.
        /// </remarks>
        /// <param name="input">The object to encrypt. If null, null is returned.</param>
        /// <returns>The ciphertext string, or null if the input object is null or encryption fails.</returns>
        public static string? Encrypt(this object input)
        {
            if (input == null)
            {
                return null;
            }
            if(input is SecureString secureString)
            {
                return Encryption.Instance.EncryptObject(secureString.FromSecureString());
            }
            return Encryption.Instance.EncryptObject(input);
        }
        /// <summary>
        /// Encrypts an object into a ciphertext string.
        /// </summary>
        /// <remarks>
        /// Relies on <see cref="BLAZAM.Common.Data.Encryption.Instance"/>.
        /// </remarks>
        /// <param name="input">The object to encrypt. If null, null is returned.</param>
        /// <returns>The ciphertext string, or null if the input object is null or encryption fails.</returns>
        public static async Task<string?> EncryptAsync(this object input)
        {
            return await Task.Run(input.Encrypt);
        }
    }
}
