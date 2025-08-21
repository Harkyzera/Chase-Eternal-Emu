using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Common;
using libcomservice.Data;
using libcomservice.Game;

namespace libcomservice.REQUEST
{
    public struct DungeonInfo
    {
        public int Difficulty;
    }
    public struct Dungeon
    {
        public int ModeID;
        public DungeonInfo[] ModeInfo;
    }

    public class dungeons
    {
        public Dungeon[] DungeonsInfo;
        public void DungeonGameClear(Session PLAYER)
        {
            DataSet DBAcess = new DataSet();
            GameServer.Sql.Exec(DBAcess, "SELECT `ModeID` FROM  `uggausergameclear` WHERE `LoginUID` = '{0}'  ORDER BY ModeID ASC", PLAYER.Account.AccountID);
            DungeonsInfo = new Dungeon[DBAcess.Tables[0].Rows.Count];

            for (int i = 0; i < DBAcess.Tables[0].Rows.Count; i++)
            {
                DungeonsInfo[i].ModeID = Convert.ToInt32(DBAcess.Tables[0].Rows[i]["ModeID"].ToString());

                DataSet NewDBAcess = new DataSet();
                GameServer.Sql.Exec(NewDBAcess, "SELECT `Difficulty` FROM  `uggausergameclear` WHERE `LoginUID` = '{0}' AND `ModeID`= '{1}'  ORDER BY Difficulty ASC", PLAYER.Account.AccountID, DungeonsInfo[i].ModeID);
                DungeonsInfo[i].ModeInfo = new DungeonInfo[NewDBAcess.Tables[0].Rows.Count];
                for (int j = 0; j < NewDBAcess.Tables[0].Rows.Count; j++)
                {
                    DungeonsInfo[i].ModeInfo[j].Difficulty = Convert.ToInt32(NewDBAcess.Tables[0].Rows[j]["Difficulty"].ToString());
                }
            }
        }

        public void DungeonBuy(Session p,ReadBuffer reader)
        {
            byte unk = reader.Byte();
            byte unk2 = reader.Byte();
            uint itemid = reader.UInt();
            uint itemuid = reader.UInt();
            int quantity = 0;
            int price = p.Inventory.SelectPrice(itemid);

            int myCoins = 0;
            for (int x = 0; x < p.Inventory.InventoryList.Count; x++ )
            {
                if (p.Inventory.InventoryList[x].ItemID == 362080)
                {
                    myCoins += p.Inventory.InventoryList[x].Quantity;
                }
            }

            if (p.Inventory.CheckItemExists(itemid, p))
            {
                sItem currentItem = p.Inventory.ItemExists(itemid, p);
                if (currentItem.Quantity != -1)
                {
                    itemuid = currentItem.ItemUID;
                    quantity += currentItem.Quantity;
                    p.Inventory.UpdateItem(p.Account.Login, itemid, quantity, itemuid);
                    p.Inventory.InventoryList.Remove(currentItem);
                }
                else
                {
                    itemuid = p.Inventory.GetUID();
                    p.Inventory.AddItem(p.Account.Login, itemid, quantity, itemuid);
                }
            }
            else
            {
                itemuid = p.Inventory.GetUID();
                p.Inventory.AddItem(p.Account.Login, itemid, quantity, itemuid);
            }

            WriteBuffer write = new WriteBuffer();
            if (myCoins >= price)
            {
                write.Int(0);
            }
            else
            {
                write.Int(1);
            }
            write.HexArray("00 00 68 CE 00 70");
            write.UInt(itemid);
            write.Short(0);
            write.Int(1);
            write.UInt(itemid);
            write.Int(1);
            write.UInt(itemuid);
            write.Int(quantity);
            write.Int(quantity);
            write.HexArray("00 03 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 01 00 05 86 60 00 00 00 01 2D 48 F3 16");
            write.Int(myCoins - price);
            write.Int(myCoins - price);
            write.HexArray("00 03 00 00 00 00 FF FF FF FF 00 00 00 00 56 A9 B6 B3 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 05 86 60 00 00 00 02 FF FF FF FF 00 FF 00 00 00 00 00 01 00 05 86 60 00 05 86 60 00 00 00 01 2D 48 F3 16 00 00 00 62 00 00 00 64 00 03 00 00 00 00 FF FF FF FF 00 00 00 00 56 A9 B6 B3 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00");
            p.Session_Send(write, 891);
        }
    }
}
