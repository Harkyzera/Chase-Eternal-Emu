using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;

namespace libcomservice.REQUEST
{
    public class Couple
    {
        public void Divorce(Session PLAYER, ReadBuffer RB)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 05 00 00 97 9A 00 00 00 00 01 00 01 9A 96 00 00 97 B8 00 00 00 00 01 00 01 9A A0 00 00 A5 6E 00 00 00 00 01 00 01 A5 CC 00 01 34 D4 00 00 00 00 01 00 01 B9 04 00 01 77 F0 00 00 00 00 01 00 01 9A AA");
            PLAYER.Session_Send(WB, 505);

            WriteBuffer WB_511 = new WriteBuffer();
            WB_511.HexArray("00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 64");
            PLAYER.Session_Send(WB_511, 511);
        }

        public void Divorce_Chat(Session PLAYER, ReadBuffer RB)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
            PLAYER.Session_Send(WB, 513);
        }
    }
}
