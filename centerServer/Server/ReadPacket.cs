using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;
using libcomservice;
using Zlib;

namespace Common
{
    public class READ_BUFFER
    {        
        private byte[] BUFFER { get; set; }
        public int POSITION = 7;

        public READ_BUFFER(byte[] GET_BUFFER,int NEW_POSITION = 7,bool Check = false)
        {
            POSITION = NEW_POSITION;
            BUFFER = GET_BUFFER;
            if (Check == true)
            {
                if (GET_BUFFER.Length > 7)
                {
                    if (GET_BUFFER[6] == 1)
                    {
                        POSITION = 0;

                        JUMP(11);
                        ushort ZLIB_SIZE = (ushort)((BUFFER[4] << 8) | (BUFFER[5]));

                        byte[] CONTENT_COMPRESS = BUFFER_READ_ARRAY_BYTES(ZLIB_SIZE - 4);

                        POSITION = 0;
                        BUFFER = null;                        
                        BUFFER = ZlibStream.UncompressBuffer(CONTENT_COMPRESS);
                    }
                    else
                    {
                        POSITION = 7;
                        BUFFER = GET_BUFFER;
                    }
                }
            }            
        }

        public byte[] GetBUFFER()
        {
            return BUFFER;
        }

        public int GET_POSITION()
        {
            return POSITION;
        }

        public byte[] BUFFER_READ_ARRAY_BYTES(int SIZE)
        {
            var CurrentBUFFER = new byte[SIZE];
            Buffer.BlockCopy(BUFFER, POSITION, CurrentBUFFER, 0, SIZE);
            POSITION += SIZE;
            return CurrentBUFFER;
        }

        public void JUMP(int SIZE)
        {
            POSITION += SIZE;
        }

        public short GetPacketID()
        {
            return (short)((BUFFER[0] << 8) | (BUFFER[1]));
        }

        public byte Byte()
        {
            POSITION += 1;
            return BUFFER[POSITION - 1];
        }

        public bool Bool()
        {
            POSITION += 1;
            if (BUFFER[POSITION - 1] == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public Int32 BUFFER_READ_INTEGER()
        {
            return BigEndian.GetInt32(BUFFER_READ_ARRAY_BYTES(sizeof(int)), 0);
        }

        public short BUFFER_READ_SHORT()
        {
            return BigEndian.GetInt16(BUFFER_READ_ARRAY_BYTES(sizeof(Int16)), 0);
        }

        public ushort BUFFER_READ_USHORT()
        {
            return (ushort)BigEndian.GetInt16(BUFFER_READ_ARRAY_BYTES(sizeof(UInt16)), 0);
        }

        public long BUFFER_READ_LONG()
        {
            return BigEndian.GetInt64(BUFFER_READ_ARRAY_BYTES(sizeof(long)), 0);
        }

        public string BUFFER_READ_UNICODE_STRING()
        {
            int SizeUString = BUFFER_READ_INTEGER();
            return Encoding.Unicode.GetString(BUFFER_READ_ARRAY_BYTES(SizeUString));
        }

        public string String()
        {
            int SizeString = BUFFER_READ_INTEGER();
            return Encoding.ASCII.GetString(BUFFER_READ_ARRAY_BYTES(SizeString));
        }
    }
}
