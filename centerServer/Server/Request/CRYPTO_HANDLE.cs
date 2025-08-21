using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using System.Security.Cryptography;

namespace libcomservice.REQUEST
{
    class CRYPTO_HANDLE
    {
        public byte[] GENERATE_()
        {
            byte[] GENERATE_KEY = new byte[8];

            RNGCryptoServiceProvider RANGE_GRYPTO_GENERATE = new RNGCryptoServiceProvider();            
            RANGE_GRYPTO_GENERATE.GetBytes(GENERATE_KEY);            
            return GENERATE_KEY;
        }

        public void SEND_CRYPTOBUFFER(Session PLAYER)
        {
            try
            {
                byte[] NEW_CRYPTO_KEY = GENERATE_();
                byte[] NEW_CRYPTO_AUTH = GENERATE_();
                WRITE_BUFFER WB = new WRITE_BUFFER();
                WB.WRITE_BUFFER_SHORT(24787);
                WB.WRITE_BUFFER_INTEGER(8);
                WB.WRITE_BUFFER_ARRAY_BYTES(NEW_CRYPTO_AUTH);
                WB.WRITE_BUFFER_INTEGER(8);
                WB.WRITE_BUFFER_ARRAY_BYTES(NEW_CRYPTO_KEY);
                WB.WRITE_BUFFER_INTEGER(1);
                WB.WRITE_BUFFER_INTEGER(0);
                WB.WRITE_BUFFER_INTEGER(0);
                PLAYER.SESSION_SEND(WB.GET_BUFFER(), 1);

                PLAYER.CRYPTOGRAPHY.AUTHENTIC_KEY = NEW_CRYPTO_AUTH;
                PLAYER.CRYPTOGRAPHY.CRYPTOGRAPHY_KEY = NEW_CRYPTO_KEY;

                WRITE_BUFFER WAIT_TIME = new WRITE_BUFFER();
                WAIT_TIME.WRITE_BUFFER_INTEGER(100);
                PLAYER.SESSION_SEND(WAIT_TIME.GET_BUFFER(), 5);
                System.Threading.Thread.Sleep(100);
            }
            catch (Exception ex)
            {
                Log.Write("\n{0}\n\n", ex.ToString());
            }
        }
    }
}
