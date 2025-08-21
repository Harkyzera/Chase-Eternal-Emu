using System;
using Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using libcomservice.Game;
using libcomservice.Data;
using libcomservice.GameInf;

namespace libcomservice.Request.Server
{
    public class Calender
    {
        public void OpenCalender(Session p, ReadBuffer r)
        {
            WriteBuffer pw = new WriteBuffer();
            pw.Int(1);
            pw.Int(0);
            pw.UInt(990);
            pw.UInt(990);
            pw.Byte(0);
            p.Session_Send(pw, 1049);
        }

        public void BuyDPoint(Session p, ReadBuffer r)
        {
            uint ItemID = r.UInt();
            uint ItemUID = r.UInt();
            int Quantity = r.Int();
            int valuePrice = SelectPriceDP(ItemID);
            WriteBuffer pw = new WriteBuffer();

            pw.Int(valuePrice);
            pw.Int(p.Account.DiaryPoints);
            pw.Int(1);
            pw.UInt(ItemID);
            pw.Int(0);
            pw.UInt(ItemUID);
            pw.Int(Quantity);
            pw.Int(Quantity);
            pw.Short(0);
            pw.HexArray("FF FF 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00");
            p.Session_Send(pw, 271);
        }

        private int SelectPriceDP(uint ItemID)
        {
            DataSet q0 = new DataSet();
            GameServer.Sql.Exec(q0, "SELECT Price FROM GPointBagItemList WHERE ItemID = '{0}'", ItemID);
            if (q0.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(q0.Tables[0].Rows[0]["Price"].ToString());
            }
            return 100;
        }


    }
}
