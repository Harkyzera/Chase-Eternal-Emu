using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.Serialization;
using Common;
using System.Security.Cryptography;
using libcomservice.REQUEST;
using libcomservice.Request;


namespace libcomservice
{
    public class Session
    {
        private TcpClient CLIENT;
        private TcpListener SERVER;        
        private int BUFFER_SIZE = 0;
        private byte[] BUFFER = new byte[4000];

        private Handlers HANDLERS = new Handlers();
        private CRYPTO_HANDLE GET_KEY_CRYPTO = new CRYPTO_HANDLE();
        public Cryptography CRYPTOGRAPHY = new Cryptography();
        private bool CLIENT_RUNNING = false;
                        
        public LOADING LOAD = new LOADING();
        public HEART_BEAT HEART = new HEART_BEAT();
        public ACCOUNT_INFO ACC_INFO = new ACCOUNT_INFO();
        public VERIFY_ACCOUNT LOGIN = new VERIFY_ACCOUNT();        
        public CheckRequests REQUEST = new CheckRequests();
        
        public void CONFIG_SESSION(TcpListener GET_SERVER,TcpClient GET_CLIENT)
        {            
            SERVER = GET_SERVER;
            CLIENT = GET_CLIENT;
        }

        public void INITIALIZE_SESSION()
        {
            CRYPTOGRAPHY.CRYPTOGRAPHY_KEY = new byte[8] { 0xC7, 0xD8, 0xC4, 0xBF, 0xB5, 0xE9, 0xC0, 0xFD };//new byte[8] { 0x48, 0x69, 0x72, 0x6F, 0x43, 0x61, 0x74, 0xB2 };
            CRYPTOGRAPHY.AUTHENTIC_KEY = new byte[8] { 0xC0, 0xD3, 0xBD, 0xC3, 0xB7, 0xCE, 0xB8, 0xB8 };//new byte[8] { 0x48, 0x69, 0x72, 0x6F, 0x47, 0x61, 0x74, 0x6F };
        }
       
        public void INITIALIZE_HANDLERS()
        {
            HANDLERS.RegisterHandler(0, HEART.GetType());
            HANDLERS.RegisterHandler(0, HEART.GetType().GetMethod("HearBeat"));

            HANDLERS.RegisterHandler(2, LOGIN.GetType());
            HANDLERS.RegisterHandler(2, LOGIN.GetType().GetMethod("Login"));

            HANDLERS.RegisterHandler(23, LOAD.GetType());
            HANDLERS.RegisterHandler(23, LOAD.GetType().GetMethod("Loading"));

            HANDLERS.RegisterHandler(27, REQUEST.GetType());
            HANDLERS.RegisterHandler(27, REQUEST.GetType().GetMethod("SHAFileList"));
        }

        public void CREATE_SESSION(Object stateInfo)
        {
            CLIENT_RUNNING = true;
            INITIALIZE_SESSION();
            INITIALIZE_HANDLERS();
            GET_KEY_CRYPTO.SEND_CRYPTOBUFFER(this);
            Log.Write("clog : KTRUser::KSkTRUser::OnClientConnected(), {0}-{1}-{2}.", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            while (CLIENT_RUNNING)
            {
                try
                {
                    BUFFER_SIZE = 0;
                    if (CLIENT_RUNNING)
                    {
                        if ((BUFFER_SIZE = CLIENT.Client.Receive(BUFFER, 0, 4000, 0)) > 32)
                            SESSION_RECEIVE(BUFFER, BUFFER_SIZE);
                        else
                            DESTROY_SESSION();

                    }
                    else
                        DESTROY_SESSION();
                }
                catch
                {
                    DESTROY_SESSION();
                }
            }            
        }

        public void SESSION_SEND(byte[] CONTENT, short PACKETID, bool FLAG = false, short PREFIX = -1)
        {
            try
            {
                Payload PAYLOAD = new Payload(CONTENT, PACKETID, FLAG);
                var PREFIX_GENERATOR = new Random();
                short NEW_PREFIX;
                if (PREFIX == -1)
                {
                    NEW_PREFIX = (short)PREFIX_GENERATOR.Next();
                }
                else
                {
                    NEW_PREFIX = 0;
                }

                int COUNT = 1;
                byte[] GENERATE_IV = new byte[8];
                byte BYTE_TEMP;

                Random random = new Random();
                BYTE_TEMP = (byte)random.Next(0x00, 0xFF);

                for (int i = 0; i < GENERATE_IV.Length; i++)
                {
                    GENERATE_IV[i] = BYTE_TEMP;
                }

                byte[] ENCRYPT_BUFFER = CRYPTOGRAPHY.ENCRYPT(PAYLOAD.Data, GENERATE_IV);

                ushort NEW_BUFFER_SIZE = (ushort)(16 + ENCRYPT_BUFFER.Length + 10);

                byte[] GENERATE_HMAC = new byte[10];

                HMACMD5 NEW_HMAC = new HMACMD5(CRYPTOGRAPHY.AUTHENTIC_KEY);

                byte[] CONCAT_BUFFER = Sequence.Concat(BitConverter.GetBytes(PREFIX), BitConverter.GetBytes(COUNT), GENERATE_IV, ENCRYPT_BUFFER);

                byte[] AUTH_CODE = Sequence.ReadBlock(NEW_HMAC.ComputeHash(Sequence.Concat(BitConverter.GetBytes(PREFIX), BitConverter.GetBytes(COUNT), GENERATE_IV, ENCRYPT_BUFFER)), 0, 10);

                byte[] BUFFER_RESULT = Sequence.Concat(BitConverter.GetBytes(NEW_BUFFER_SIZE), CONCAT_BUFFER, AUTH_CODE);

                CLIENT.Client.Send(BUFFER_RESULT, 0, BUFFER_RESULT.Length, 0);
                Log.Write("clog : KTRUser::KSkTRUser::OnSendCompleted({0}), {0}-{1}-{2}. {3}:{4}:{5}", PACKETID, DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Second, DateTime.Now.Minute, DateTime.Now.Hour);
            }
            catch (Exception ex)
            {
                Log.Write("\n{0}\n\n", ex.ToString());
            }
        }


        private void SESSION_RECEIVE(byte[] GET_BUFFER, int GET_SIZE_BUFFER)
        {
            int POSITION = 0;
            READ_BUFFER RB_BUFFER = new READ_BUFFER(GET_BUFFER, 0);
            ushort SIZE = RB_BUFFER.BUFFER_READ_USHORT();
            short opcode = 0;
            while (POSITION < GET_SIZE_BUFFER)
            {
                if (CLIENT_RUNNING == false)
                    return;
                if (POSITION >= GET_SIZE_BUFFER)
                    return;
                try
                {
                    byte[] NEW_BUFFER = new byte[SIZE];
                    Buffer.BlockCopy(GET_BUFFER, POSITION, NEW_BUFFER, 0, SIZE);

                    READ_BUFFER RB_BUFFER_0 = new READ_BUFFER(NEW_BUFFER, 0);

                    POSITION += (ushort)((GET_BUFFER[POSITION + 1] << 8) | (GET_BUFFER[POSITION]));
                    ushort NEW_SIZE = RB_BUFFER_0.BUFFER_READ_USHORT();
                    RB_BUFFER_0.BUFFER_READ_SHORT();
                    RB_BUFFER_0.BUFFER_READ_INTEGER();

                    byte[] IV = RB_BUFFER_0.BUFFER_READ_ARRAY_BYTES(8);
                    byte[] CONTENT = RB_BUFFER_0.BUFFER_READ_ARRAY_BYTES(NEW_SIZE - 16 - 10);
                    byte[] GET_PAYLOAD = CRYPTOGRAPHY.DECRYPT(CONTENT, IV);

                    READ_BUFFER RB = new READ_BUFFER(GET_PAYLOAD, 0, true);
                    ushort PACKETID = (ushort)((GET_PAYLOAD[0] << 8) | (GET_PAYLOAD[1]));
                    opcode = (short)PACKETID;

                    if (HANDLERS.HANDLER.ContainsKey(PACKETID))
                    {
                        Log.Write("clog : KTRUser::KSkTRUser::OnRecvCompleted({6}), {0}-{1}-{2}. {3}:{4}:{5}", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Second, DateTime.Now.Minute, DateTime.Now.Hour, PACKETID);

                        Type type = Type.GetType(HANDLERS.TYPE_HANDLER[PACKETID].ToString());

                        object classInstance = Activator.CreateInstance(type, null);

                        HANDLERS.HANDLER[PACKETID].Invoke(classInstance, new object[] { this, RB });
                    }
                    else
                    {
                        WRITE_BUFFER wb = new WRITE_BUFFER();
                        wb.WRITE_BUFFER_INTEGER(0);
                        SESSION_SEND(wb.GET_BUFFER(), (short)(PACKETID + 1));
                        Log.Write("clog : KTRUser::KSkTRUser::OnRecvFailed,Packet unknown {6}! {0}-{1}-{2}. {3}:{4}:{5}", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Second, DateTime.Now.Minute, DateTime.Now.Hour, PACKETID);
                        Log.Write("\nclog : KTRUser::KSkTRUser::OnRecvFailed, Payload: \n{0}", BitConverter.ToString(GET_PAYLOAD).Replace("-", " "));
                    }
                }
                catch (Exception ex)
                {
                    Log.Write("\n{0}\n\n", ex.ToString());
                    WRITE_BUFFER wb = new WRITE_BUFFER();
                    wb.WRITE_BUFFER_INTEGER(0);
                    SESSION_SEND(wb.GET_BUFFER(), (short)(opcode + 1));
                }
            }
        }


        public void DESTROY_SESSION()
        {
            try
            {
                Log.Write("clog : KTRUserManager::Tick(), {0}-{1}-{2}. {3}:{4}:{5}, Delete User : {6}", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Second, DateTime.Now.Minute, DateTime.Now.Hour, Thread.CurrentThread.ManagedThreadId);
                CLIENT_RUNNING = false;
                CLIENT.Close();
            }
            catch (Exception ex)
            {
                Log.Write("\n{0}\n\n", ex.ToString());
            }
        }
    }
}
