using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;

namespace libcomservice
{
    public class HEART_BEAT
    {
        public void HearBeat(Session PLAYER,READ_BUFFER RB)
        {
            WRITE_BUFFER WB = new WRITE_BUFFER();
            WB.WRITE_BUFFER_INTEGER(0);
            PLAYER.SESSION_SEND(WB.GET_BUFFER(),0);

        }
    }
}
