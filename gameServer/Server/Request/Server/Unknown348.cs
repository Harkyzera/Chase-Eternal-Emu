using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;

namespace libcomservice.REQUEST
{
    public class Unknown348
    {
        public void Unk_348(Session PLAYER, ReadBuffer RB)
        {
            WriteBuffer BUFF_406 = new WriteBuffer();
            BUFF_406.HexArray("59 9C B1 C9");
            PLAYER.Session_Send(BUFF_406, 406);

            WriteBuffer BUFF_583 = new WriteBuffer();
            BUFF_583.HexArray("00 00 00 01 00 02 9B EE 00 00 00 02 00 02 9C 2A 00 02 9C 34");
            PLAYER.Session_Send(BUFF_583, 583);
        }
    }
}
