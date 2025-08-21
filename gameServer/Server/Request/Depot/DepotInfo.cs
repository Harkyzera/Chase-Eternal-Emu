using Common;
using libcomservice.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.Request.Depot
{
    public class DepotInfo
    {
        public void DepotInsert(Session usr, ReadBuffer rdr)
        {
            uint itemid = rdr.UInt();
            rdr.Int();
            uint itemuid = rdr.UInt();
            rdr.Byte();
            int slot = rdr.Byte();
            byte character = rdr.Byte();

            WriteBuffer wb = new WriteBuffer();
            wb.UInt(itemid);
            wb.Int(1);
            wb.UInt(itemid);
            wb.HexArray("FF FF FF FF FF FF FF FF 01 02 00 00 00 00 FF FF FF FF 00 00 00 00 58 1E BB FE 00 00 00 00 00 00 00 02 00 00 00 00 00 02 00 00 00 00 01 02 00 00 00 03 00 07 01 3F 00 00 00 01 0C 01 3D 23 6E 2F 02 02 01 41 00 00 00 00 00 00 00 01 35 36 67 76 00 00 01");
            wb.Byte(character);
            wb.Int(slot);
            wb.HexArray("00 00 00 00 00 00 00 00");
            usr.Session_Send(wb, 1345);
            usr.Inventory.RemoveItem(usr.Account.Login,itemid);
        }

        public void DepotRemove(Session usr, ReadBuffer rdr)
        {
            uint itemid = rdr.UInt();
            rdr.Int();
            uint itemuid = rdr.UInt();

            WriteBuffer wb = new WriteBuffer();
            wb.UInt(itemid);
            wb.Int(1);
            wb.UInt(itemid);
            wb.HexArray("FF FF FF FF FF FF FF FF 01 02 00 00 00 00 FF FF FF FF 00 00 00 00 58 1E BB FE 00 00 00 00 00 00 00 02 00 00 00 00 00 02 00 00 00 00 01 02 00 00 00 03 00 07 01 3F 00 00 00 01 0C 01 3D 23 6E 2F 02 02 01 41 00 00 00 00 00 00 00 01 35 36 67 76 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00");
            usr.Session_Send(wb, 1347);
            usr.Inventory.AddItem(usr.Account.Login, itemid, -1, itemuid);
        }
    }
}
