using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.Request.Server
{
    public static class Events
    {
        public static void EventoArcoIris(Session player)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 00 01 FF FF FF FF 00 00 00 00 00 00 00 00");
            player.Session_Send(WB, 597);
        }

        public static void EventoRKTornado(Session player)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 00 00 00 00 00 00 5D 01 37 46 00 00 00 00");
            player.Session_Send(WB, 1045);
        }
    }
}
