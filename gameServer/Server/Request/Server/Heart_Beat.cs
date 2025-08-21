using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;

namespace libcomservice
{
    public class Heart_Beat
    {
        public void SendHearBeat(Session PLAYER, ReadBuffer RB)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);
            PLAYER.Session_Send(WB,0);
        }
    }
}
