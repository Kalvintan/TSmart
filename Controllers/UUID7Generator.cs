using System;

namespace TSmart.Controllers
{
    public static class UUID7Generator
    {
        public static Guid NewUuid7()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            var timestampBytes = BitConverter.GetBytes(now);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(timestampBytes);

            var randomBytes = new byte[10];
            var rng = new Random();
            rng.NextBytes(randomBytes);

            var uuidBytes = new byte[16];

            // Copy timestamp (6 bytes)
            Array.Copy(timestampBytes, 2, uuidBytes, 0, 6);
            // Copy random bytes (10 bytes)
            Array.Copy(randomBytes, 0, uuidBytes, 6, 10);

            // Set version (4 bits)
            uuidBytes[6] = (byte)((uuidBytes[6] & 0x0F) | 0x70);

            // Set variant (2-3 bits)
            uuidBytes[8] = (byte)((uuidBytes[8] & 0x3F) | 0x80);

            return new Guid(uuidBytes);
        }
    }
}
