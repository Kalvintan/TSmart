using System;

namespace TSmart.Controllers
{
    public static class UUID7Generator
    {
        public static Guid NewUuid7()
        {
            var ticks = DateTime.UtcNow.Ticks;

            var randomBytes = new byte[10];
            var rng = new Random();
            rng.NextBytes(randomBytes);

            var timestampBytes = BitConverter.GetBytes(ticks);

            if (BitConverter.IsLittleEndian)
                Array.Reverse(timestampBytes);

            var uuidBytes = new byte[16];

            Array.Copy(timestampBytes, 2, uuidBytes, 0, 6);
            Array.Copy(randomBytes, 0, uuidBytes, 6, 10);

            uuidBytes[6] = (byte)((uuidBytes[6] & 0x0F) | 0x70); // version 7
            uuidBytes[8] = (byte)((uuidBytes[8] & 0x3F) | 0x80); // variant

            return new Guid(uuidBytes);
        }
    }
}
