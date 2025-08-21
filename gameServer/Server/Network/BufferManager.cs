using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.Network
{
    internal static class MountPacket
    {
        internal static byte[] Mount(byte[] packet, Cryptography Cryptography)
        {
            ReadBuffer r0 = new ReadBuffer(packet, 0);
            r0.Jump(2);
            r0.Jump(4);
            byte[] iv = r0.ArrayBytes(8);
            byte[] content = r0.ArrayBytes(packet.Length - 14 - 10);
            return Cryptography.Decrypt(content, iv);
        }
    }
}
