using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

namespace StudentPortal.SecurityLib
{
    public static class EncryptionManager
    {
        private static string _currentAlgorithm = "AES-128"; // default

        // ✅ Start app with AES-128 encryption
        public static void Configure128(IServiceCollection services)
        {
            services.AddDataProtection()
                .UseCryptographicAlgorithms(new AuthenticatedEncryptorConfiguration
                {
                    EncryptionAlgorithm = EncryptionAlgorithm.AES_128_CBC,
                    ValidationAlgorithm = ValidationAlgorithm.HMACSHA256
                });

            _currentAlgorithm = "AES-128";
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("🔒 Encryption configured: AES-128 (initial)");
            Console.ResetColor();
        }

        // ✅ Upgrade to AES-256 after new user
        public static void UpgradeTo256(IServiceProvider serviceProvider)
        {
            var services = new ServiceCollection();
            services.AddDataProtection()
                .UseCryptographicAlgorithms(new AuthenticatedEncryptorConfiguration
                {
                    EncryptionAlgorithm = EncryptionAlgorithm.AES_256_CBC,
                    ValidationAlgorithm = ValidationAlgorithm.HMACSHA512
                });

            _currentAlgorithm = "AES-256";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("🚀 Encryption upgraded to AES-256 after new registration!");
            Console.ResetColor();
        }

        // ✅ Get current encryption algorithm (for verification/logging)
        public static string GetCurrentEncryption()
        {
            return _currentAlgorithm;
        }
    }
}
