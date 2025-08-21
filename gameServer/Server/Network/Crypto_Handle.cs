using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using System.Security.Cryptography;

namespace libcomservice.REQUEST
{
    class Crypto_Handle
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
            byte[] NEW_CRYPTO_KEY = GENERATE_();
            byte[] NEW_CRYPTO_AUTH = GENERATE_();            
            WriteBuffer WB = new WriteBuffer();
            WB.Short(24787);
            WB.Int(8);
            WB.ArrayBytes(NEW_CRYPTO_AUTH);
            WB.Int(8);
            WB.ArrayBytes(NEW_CRYPTO_KEY);
            WB.Int(1);
            WB.Int(0);
            WB.Int(0);
            PLAYER.Session_Send(WB, 1); 

            PLAYER.Cryptography.AUTHENTIC_KEY = NEW_CRYPTO_AUTH;
            PLAYER.Cryptography.CRYPTOGRAPHY_KEY = NEW_CRYPTO_KEY;

            WriteBuffer WAIT_TIME = new WriteBuffer();
            WAIT_TIME.Int(100);   
            PLAYER.Session_Send(WAIT_TIME, 5);
        }
    }
}
