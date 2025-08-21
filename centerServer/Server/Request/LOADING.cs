using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;

namespace libcomservice.REQUEST
{
    public class LOADING
    {
        private string[] TtLoad = new string[4];
        private string[] Match = new string[3];
        private string[] Square = new string[3];

        public LOADING()
        {
            TtLoad[0] = "Load1_1.dds";
            TtLoad[1] = "Load1_2.dds";
            TtLoad[2] = "Load1_3.dds";
            TtLoad[3] = "LoadGauge.dds";
            Square[0] = "Square.lua";
            Square[1] = "SquareObject.lua";
            Square[2] = "Square3DObject.lua";
            Match[0] = "ui_match_load1.dds";
            Match[1] = "ui_match_load2.dds";
            Match[2] = "ui_match_load3.dds";
        }

        public void Loading(Session PLAYER, READ_BUFFER RB)
        {
            WRITE_BUFFER WB = new WRITE_BUFFER();
            WB.WRITE_BUFFER_HEX_ARRAY("00 00 00 00 00 00 00 05 00 00 00 00 00 00 00 01 00 00 00");
            WB.WRITE_BUFFER_HEX_ARRAY("02 00 00 00 03 00 00 00 04 00 00 00 01 00 00 00 00");

            WB.WRITE_BUFFER_INTEGER(TtLoad.Length);
            WB.WRITE_BUFFER_UNICODE_STRING(TtLoad[0]);
            WB.WRITE_BUFFER_UNICODE_STRING(TtLoad[1]);
            WB.WRITE_BUFFER_UNICODE_STRING(TtLoad[2]);
            WB.WRITE_BUFFER_UNICODE_STRING(TtLoad[3]);
            WB.WRITE_BUFFER_HEX_ARRAY("00 00 00 02 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00");

            WB.WRITE_BUFFER_INTEGER(Match.Length);
            WB.WRITE_BUFFER_UNICODE_STRING(Match[0]);
            WB.WRITE_BUFFER_UNICODE_STRING(Match[1]);
            WB.WRITE_BUFFER_UNICODE_STRING(Match[2]);
            WB.WRITE_BUFFER_INTEGER(0);

            WB.WRITE_BUFFER_INTEGER(Square.Length);
            WB.WRITE_BUFFER_INTEGER(0);
            WB.WRITE_BUFFER_UNICODE_STRING(Square[0]);
            WB.WRITE_BUFFER_INTEGER(1);
            WB.WRITE_BUFFER_UNICODE_STRING(Square[1]);
            WB.WRITE_BUFFER_INTEGER(2);
            WB.WRITE_BUFFER_UNICODE_STRING(Square[2]);
            WB.WRITE_BUFFER_HEX_ARRAY("00 00 00 03 00 00 00 00 00 00 00 01 00 00 00 02 00 00 00 00");
            WB.WRITE_BUFFER_INTEGER(0);
            PLAYER.SESSION_SEND(WB.GET_BUFFER(),24);
            WaitTime(PLAYER, RB);
        }

        public void WaitTime(Session PLAYER, READ_BUFFER RB)
        {
            WRITE_BUFFER WB = new WRITE_BUFFER();
            WB.WRITE_BUFFER_INTEGER(0);
            PLAYER.SESSION_SEND(WB.GET_BUFFER(),5);
        }
    }
}
