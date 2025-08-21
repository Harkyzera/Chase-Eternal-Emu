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
    public class ReadBuffer
    {        
        private byte[] BUFFER { get; set; }
        public int Position = 7;

        public ReadBuffer(byte[] Get_Buffer,int New_Position = 7,bool Check = false)
        {
            Position = New_Position;
            BUFFER = Get_Buffer;
            if (Check == true)
            {
                if (Get_Buffer.Length > 11)
                {
                    if (Get_Buffer[6] == 1)
                    {
                        Position = 0;

                        Jump(11);
                        ushort ZLIB_SIZE = (ushort)((BUFFER[4] << 8) | (BUFFER[5]));

                        byte[] Content_Compress = ArrayBytes(ZLIB_SIZE - 4);

                        Position = 0;
                        BUFFER = null;                        
                        BUFFER = ZlibStream.UncompressBuffer(Content_Compress);
                    }
                    else
                    {
                        Position = 7;
                        BUFFER = Get_Buffer;
                    }
                }
            }            
        }

        public byte[] GetBuffer()
        {
            return BUFFER;
        }

        public byte[] Get_Payload()
        {
            return BUFFER;
        }

        public int GetPosition()
        {
            return Position;
        }

        public byte[] ArrayBytes(int SIZE)
        {
            var CurrentBUFFER = new byte[SIZE];
            Buffer.BlockCopy(BUFFER, Position, CurrentBUFFER, 0, SIZE);
            Position += SIZE;
            return CurrentBUFFER;
        }

        public void Jump(int SIZE)
        {
            Position += SIZE;
        }

        public byte Byte()
        {
            Position += 1;
            return BUFFER[Position - 1];
        }

        public bool Boolean()
        {
            Position += 1;
            return Convert.ToBoolean(BUFFER[Position - 1]);
        }

        public Int32 Int()
        {
            Position += 4;
            return (int)(BUFFER[Position - 4] << 24) | (BUFFER[Position - 3] << 16) | (BUFFER[Position - 2] << 8) | (BUFFER[Position - 1]);
        }

        public UInt32 UInt()
        {
            Position += 4;
            int tmp = (int)(BUFFER[Position - 4] << 24) | (BUFFER[Position - 3] << 16) | (BUFFER[Position - 2] << 8) | (BUFFER[Position - 1]);
            return (uint)tmp;
        }

        public short Short()
        {
            Position +=2;
            return (short)((BUFFER[Position - 2] << 8) | (BUFFER[Position - 1]));
        }

        public ushort UShort()
        {
            Position += 2;
            return (ushort)((BUFFER[Position - 2] << 8) | (BUFFER[Position - 1]));
        }

        public ushort GetUShort()
        {
            return BigEndian.GetUInt16(ArrayBytes(sizeof(ushort)), 0);
        }

        public long Long()
        {
            return BigEndian.GetInt64(ArrayBytes(sizeof(long)), 0);
        }

        public string UNIString()
        {
            int SizeUString = Int();
            return Encoding.Unicode.GetString(ArrayBytes(SizeUString));
        }

        public string String()
        {
            int SizeString = Int();
            return Encoding.ASCII.GetString(ArrayBytes(SizeString));
        }
    }
}
