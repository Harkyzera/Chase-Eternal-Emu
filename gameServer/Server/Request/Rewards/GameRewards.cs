using Common;
using libcomservice.Data;
using libcomservice.Game;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace libcomservice.Request.Rewards
{
    public class GameRewards
    {
        public void DungeonRewardItem(Session user, ReadBuffer reader)
        {
            try
            {
                Random rnd = new Random();
                reader.Jump(8);
                uint itemuid = reader.UInt();
                int quantity = reader.Int();
                int Id = reader.Int();
                quantity = -1;
                itemuid = GetUID();

                uint itemid = (uint)RewardItems.Items[rnd.Next(user.Account.CurrentRoom.GameMode * 18)];
                int attribsCount = rnd.Next(6);
                byte[] attrib = new byte[attribsCount];
                for (int x = 0; x < attribsCount; x++)
                {
                    attrib[x] = (byte)rnd.Next(40);
                }
                if (user.Inventory.CheckItemExists(itemid, user) && quantity != -1)
                {
                    sItem currentItem = ItemExists(itemid, user);
                    itemuid = currentItem.ItemUID;
                    quantity += currentItem.Quantity;
                    user.Inventory.UpdateItem(user.Account.Login, itemid, quantity, itemuid);
                    user.Inventory.InventoryList.Remove(currentItem);
                }
                else
                {
                    itemuid = GetUID();
                    List<attribute> _attrib = new List<attribute>();
                    for (int x = 0; x < attribsCount; x++)
                    {
                        _attrib.Add(new attribute() { attId = attrib[x], percent = user.Account.CurrentRoom.GameMode });
                        Querys.Execute_InsertAttribute(user.Account.Login, itemuid, attrib[x], user.Account.CurrentRoom.GameMode);
                    }
                    user.Inventory.AddItem(user.Account.Login, itemid, quantity, itemuid, 0, -1, 0, _attrib);
                }

                WriteBuffer write = new WriteBuffer();
                write.Int(0);
                write.Int(user.Account.AccountID);
                write.Int(1);
                write.UInt(itemid);
                write.Int(1);
                write.UInt(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 00 00 00 00 00 FF FF FF FF 00 00 00 00 57 AD 34 5C 00 00 00 00 00 00 00 00");
                write.Int(attribsCount);
                for (byte x = 0; x < attribsCount; x++)
                {
                    write.Byte(x);
                    write.Byte((byte)attrib[x]);
                    write.Byte(1);
                    write.UShort((ushort)(15800 + (15 * user.Account.CurrentRoom.GameMode)));
                    write.Short(0);
                }
                write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00");
                write.HexArray("00 00 00 00 00 00 00 01");
                write.Int(user.Account.AccountID);
                write.HexArray("00 00 00 26 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                for (int x = 0; x < user.Account.CurrentRoom.MaxPlayers; x++)
                {
                    if (user.Account.CurrentRoom.Slots[x].Active == true)
                    {
                        user.Account.CurrentRoom.Slots[x].Player.Session_Send(write, 919);
                        user.Account.CurrentRoom.Slots[x].Player.Account.GamePoints += 10 * user.Account.CurrentRoom.GameMode;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Write("{0}", ex.ToString());
            }
        }

        private sItem ItemExists(uint itemindex, Session p)
        {
            for (int x = 0; x < p.Inventory.InventoryList.Count; x += 1)
            {
                if (p.Inventory.InventoryList[x].ItemID == itemindex)
                {
                    return p.Inventory.InventoryList[x];
                }
            }
            return p.Inventory.InventoryList[0];
        }

        private uint GetUID()
        {
            DataSet q0 = new DataSet();
            GameServer.Sql.Exec(q0, "SELECT * FROM GoodsObjectList");
            return (uint)q0.Tables[0].Rows.Count;
        }
    }
}
