using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using libcomservice;

namespace Common
{
    public class WRITE_BUFFER
    {
        public int POSITION { get; set; }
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

        public WRITE_BUFFER()
        {
            ByteList = new List<byte>();
            POSITION = 0;
        }

        public byte[] GET_BUFFER()
        {
            return ConcatBytes;
        }

        private void INCREMENT_FROM_THE_LIST(byte[] data)
        {
            ByteList.AddRange(data);
            POSITION += data.Length;
        }

        public void WRITE_BUFFER_BYTE(byte valuebyte)
        {
            INCREMENT_FROM_THE_LIST(new byte[] { valuebyte });
        }

        public void WRITE_BUFFER_BOOLEAN(bool boolean)
        {
            INCREMENT_FROM_THE_LIST(new byte[] { Convert.ToByte(boolean) });
        }

        public void WRITE_BUFFER_SHORT(short int16)
        {
            INCREMENT_FROM_THE_LIST(BigEndian.GetBytes(int16));
        }

        public void WRITE_BUFFER_INTEGER(int int32)
        {
            INCREMENT_FROM_THE_LIST(BigEndian.GetBytes(int32));
        }

        public void WRITE_BUFFER_UNICODE_STRING(string ustr)
        {
            WRITE_BUFFER_INTEGER(ustr.Length * 2);
            INCREMENT_FROM_THE_LIST(Encoding.Unicode.GetBytes(ustr));
        }

        public void WRITE_BUFFER_STRING(string str)
        {
            WRITE_BUFFER_INTEGER(str.Length);
            INCREMENT_FROM_THE_LIST(Encoding.ASCII.GetBytes(str));
        }

        public void WRITE_BUFFER_ARRAY_BYTES(byte[] BYTES)
        {
            INCREMENT_FROM_THE_LIST(BYTES);
        }

        public void WRITE_BUFFER_HEX_ARRAY(string BYTES)
        {
            BYTES = BYTES.Replace(" ", "");
            for (int i = 0; i < BYTES.Length / 2; i++)
            {
                WRITE_BUFFER_BYTE((byte)Convert.ToByte(BYTES.Substring(i * 2, 2), 16));
            }   
        }
    }
}
