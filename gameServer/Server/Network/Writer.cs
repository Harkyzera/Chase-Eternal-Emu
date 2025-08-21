using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using libcomservice;

namespace Common
{
    public class WriteBuffer
    {
        public int Position { get; set; }
        private List<byte> ByteList;

        private byte[] ConcatBytes
        {
            get
            {
                return ByteList.ToArray();
            }
            set
            {
                ByteList = new List<byte>(value);
            }
        }

        public WriteBuffer()
        {
            ByteList = new List<byte>();
            Position = 0;
        }

        public byte[] GetBuffer()
        {
            return ConcatBytes;
        }

        public void SetByte(int _index, byte _byte)
        {
            ConcatBytes[_index] = _byte;
        }

        private void Incremente_From_The_List(byte[] data)
        {
            ByteList.AddRange(data);
            Position += data.Length;
        }

        public void Byte(byte valuebyte = 0)
        {
            ByteList.Add(valuebyte);
            Position += 1;
        }

        public void Boolean(bool boolean = false)
        {
            Byte(Convert.ToByte(boolean));
        }

        public void Short(short int16 = 0)
        {
            Incremente_From_The_List(BigEndian.GetBytes(int16));
        }

        public void UShort(ushort Uint16 = 0)
        {
            Incremente_From_The_List(BigEndian.GetBytes(Uint16));
        }

        public void Int(int int32 = 0)
        {
            Incremente_From_The_List(BigEndian.GetBytes(int32));
        }

        public void UInt(uint uint32 = 0)
        {
            Incremente_From_The_List(BigEndian.GetBytes(uint32));
        }

        public void Long(long Long = 0)
        {
            Incremente_From_The_List(BigEndian.GetBytes(Long));
        }

        public void UNIString(string ustr = "")
        {
            Int(ustr.Length * 2);
            Incremente_From_The_List(Encoding.Unicode.GetBytes(ustr));
        }

        public void String(string str = "")
        {
            Int(str.Length);
            Incremente_From_The_List(Encoding.ASCII.GetBytes(str));
        }

        public void ArrayBytes(byte[] BYTES)
        {
            Incremente_From_The_List(BYTES);
        }

        public void HexArray(string BYTES)
        {
            BYTES = BYTES.Replace(" ", "");
            for (int i = 0; i < BYTES.Length / 2; i++)
            {
                Byte(Convert.ToByte(BYTES.Substring(i * 2, 2), 16));
            }
        }

        public void WriteIP(string ServerIP)
        {
            byte[] _serverIP = System.Net.IPAddress.Parse(ServerIP).GetAddressBytes();
            Array.Reverse(_serverIP);
            ArrayBytes(_serverIP);
        }
    }
}
