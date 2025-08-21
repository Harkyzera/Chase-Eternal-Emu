using Common;
using libcomservice.Data;
using libcomservice.GameInf;
using libcomservice.Request.Channel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace libcomservice.Game
{
    public struct attribute
    {
        public byte attId { get; set; }
        public int percent { get; set; }
    }

    public struct sItem
    {
        public uint ItemUID { get; set; }
        public string ItemName { get; set; }
        public uint ItemID { get; set; }
        public int Period { get; set; }
        public byte ItemType { get; set; }
        public int Quantity { get; set; }
        public byte StrongLevel { get; set; }
        public byte RequiredLevel { get; set; }
        public byte Grade { get; set; }
        public List<attribute> Attribs { get; set; }
    }

    public class inventory
    {
        internal List<sItem> InventoryList = new List<sItem>();

        internal void AddItem(string login, uint itemid, int quantity, uint itemuid, byte gradeid = 0, int period = -1, byte reqlv = 0, List<attribute> attrib = null)
        {
            if (attrib == null)
            {
                attrib = new List<attribute>();
            }
            int duration = period;
            byte itemtype = LoadItemType(itemid);
            InventoryList.Add(
                        new sItem
                        {
                            ItemID = itemid,
                            ItemType = itemtype,
                            ItemUID = itemuid,
                            Period = duration,
                            ItemName = LoadItemName(itemid),
                            StrongLevel = 0,
                            Quantity = quantity,
                            RequiredLevel = reqlv,
                            Grade = gradeid,
                            Attribs = attrib
                        }
                    );
            Querys.Execute_InsertItem(login, itemuid, itemid, quantity, duration, itemtype, gradeid);
        }

        internal void RemoveItem(string login, uint itemuid)
        {
            for (int x = 0; x < InventoryList.Count; x++)
            {
                if (InventoryList[x].ItemUID == itemuid)
                {
                    InventoryList.Remove(InventoryList[x]);
                }
            }
            Querys.Execute_RemoveItem(login, itemuid);
        }

        internal void GetInventoryInfo(Session PLAYER)
        {
            InventoryList.Clear();
            DataSet DBAcess_0 = new DataSet();
            GameServer.Sql.Exec(DBAcess_0, "SELECT * FROM GoodsObjectList WHERE BuyerLogin = '{0}'", PLAYER.Account.Login);
            for (int i = 0; i < DBAcess_0.Tables[0].Rows.Count; i++)
            {
                List<attribute> currentAttribs = new List<attribute>();
                DataSet Query = new DataSet();
                GameServer.Sql.Exec(Query, "SELECT  attId, ipercent FROM  attributesinfo  WHERE Login = '{0}' AND itemid = '{1}'", PLAYER.Account.Login, Convert.ToInt32(DBAcess_0.Tables[0].Rows[i]["ItemUID"].ToString()));
                for (int x = 0; x < Query.Tables[0].Rows.Count; x++)
                {
                    currentAttribs.Add
                    (
                        new attribute
                        {
                            attId = Convert.ToByte(Query.Tables[0].Rows[x]["attId"].ToString()),
                            percent = Convert.ToInt32(Query.Tables[0].Rows[x]["ipercent"].ToString())
                        }
                    );
                }

                InventoryList.Add
                (
                new sItem
                {
                    ItemID = Convert.ToUInt32(DBAcess_0.Tables[0].Rows[i]["ItemID"].ToString()),
                    ItemType = LoadLookItem(Convert.ToUInt32(DBAcess_0.Tables[0].Rows[i]["ItemUID"].ToString()), Convert.ToUInt32(DBAcess_0.Tables[0].Rows[i]["ItemID"].ToString())),
                    ItemUID = Convert.ToUInt32(DBAcess_0.Tables[0].Rows[i]["ItemUID"].ToString()),
                    Period = Convert.ToInt32(DBAcess_0.Tables[0].Rows[i]["Period"].ToString()),
                    ItemName = LoadItemName(Convert.ToUInt32(DBAcess_0.Tables[0].Rows[i]["ItemID"].ToString())),
                    StrongLevel = Convert.ToByte(DBAcess_0.Tables[0].Rows[i]["StrongLevel"].ToString()),
                    Quantity = Convert.ToInt32(DBAcess_0.Tables[0].Rows[i]["Quantity"].ToString()),
                    RequiredLevel = Convert.ToByte(DBAcess_0.Tables[0].Rows[i]["RequiredLevel"].ToString()),
                    Grade = Convert.ToByte(DBAcess_0.Tables[0].Rows[i]["Grade"].ToString()),
                    Attribs = currentAttribs
                }
                    );
            }
        }

        public void SendInventory(Session Player)
        {
            GetInventoryInfo(Player);
            WriteBuffer WB = new WriteBuffer();
            WB.Int(1);
            WB.Int(1);
            WB.Int(InventoryList.Count);
            for (Int32 i = 0; i < InventoryList.Count; i++)
            {
                WB.UInt(InventoryList[i].ItemID);
                WB.Int(1);
                WB.UInt(InventoryList[i].ItemUID);
                WB.Int(InventoryList[i].Quantity);
                WB.Int(InventoryList[i].Quantity);
                WB.Byte(InventoryList[i].StrongLevel);
                WB.Byte(InventoryList[i].Grade);
                WB.Byte(0);//00
                WB.Byte(InventoryList[i].RequiredLevel);//00
                WB.Short(0);//00 00
                WB.Int(-1);//Periodo
                WB.HexArray("00 00 00 00 57 A8 08 76");
                WB.HexArray("00 00 00 00 00 00 00 00");
                if (InventoryList[i].Attribs.Count == 0 && InventoryList[i].Quantity != -1)
                {
                    WB.Int(0);
                }
                else
                {
                    WB.Int(InventoryList[i].Attribs.Count);
                    for (byte x = 0; x < InventoryList[i].Attribs.Count; x++)
                    {
                        WB.Byte(x);
                        WB.Byte(InventoryList[i].Attribs[x].attId);
                        WB.Byte(1);
                        WB.UShort((ushort)(15800 + (15 * InventoryList[i].Attribs[x].percent)));
                        WB.Short(0);
                    }
                }
                WB.Byte((byte)InventoryList[i].ItemType);
                if (InventoryList[i].StrongLevel > 0)
                {
                    WB.Int(1);
                    WB.Int(892757879);
                }
                else
                {
                    WB.Int(0);
                    WB.Int(0);
                }
                WB.HexArray("00 00 00 00");//00 00 00 FF
                WB.HexArray("00 00 00 00 00 00 00 00");
            }
            Player.Session_Send(WB, 224);
        }

        internal void UpdateItem(string login, uint itemid, int quantity, uint itemuid, byte reqlv = 0)
        {
            try
            {
                InventoryList.Add(
                            new sItem
                            {
                                ItemID = itemid,
                                ItemType = LoadItemType(itemid),
                                ItemUID = itemuid,
                                Period = LoadPeriod(itemid),
                                ItemName = LoadItemName(itemid),
                                StrongLevel = 0,
                                Quantity = quantity,
                                RequiredLevel = reqlv
                            }
                        );
                Querys.Execute_UpdateItem(login, itemid, itemuid, quantity);
            }
            catch (Exception ex)
            {
                Log.Write("Update:{0}", ex.ToString());
            }
        }

        internal byte LoadLookItem(uint itemuid, uint itemid)
        {
            DataSet data = new DataSet();
            GameServer.Sql.Exec(data, "SELECT ItemID FROM LookItensList WHERE ItemID = '{0}'", itemid);
            if (data.Tables[0].Rows.Count > 0)
            {
                return 1;
            }
            DataSet q0 = new DataSet();
            GameServer.Sql.Exec(q0, "SELECT * FROM GoodsObjectList WHERE ItemUID = '{0}'", itemuid);
            if (q0.Tables[0].Rows.Count > 0)
            {
                return Convert.ToByte(q0.Tables[0].Rows[0]["isLook"].ToString());
            }
            return 0;
        }

        internal byte LoadItemType(uint goodsid)
        {
            DataSet data = new DataSet();
            GameServer.Sql.Exec(data, "SELECT ItemID FROM LookItensList WHERE ItemID = '{0}'", goodsid);
            if (data.Tables[0].Rows.Count > 0)
            {
                return 1;
            }
            return 0;
        }

        internal int LoadPeriod(uint goodsid)
        {
            DataSet q0 = new DataSet();
            GameServer.Sql.Exec(q0, "SELECT Duration FROM GoodsInfoList WHERE GoodsID = '{0}'", goodsid);
            if (q0.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(q0.Tables[0].Rows[0]["Duration"].ToString());
            }
            return -1;
        }

        public string LoadItemName(uint goodsid)
        {
            DataSet q0 = new DataSet();
            GameServer.Sql.Exec(q0, "SELECT GoodsName FROM GoodsInfoList WHERE GoodsID = '{0}'", goodsid);
            if (q0.Tables[0].Rows.Count > 0)
            {
                return q0.Tables[0].Rows[0]["GoodsName"].ToString();
            }
            return string.Empty;
        }

        public sItem ItemExists(uint itemindex, Session p)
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

        public sItem GetCurrentItem(uint itemuid)
        {
            for (byte x = 0; x < InventoryList.Count; x++)
            {
                if (InventoryList[x].ItemUID == itemuid)
                {
                    return InventoryList[x];
                }
            }
            return InventoryList[0];
        }

        public uint GetUID()
        {
            DataSet q0 = new DataSet();
            GameServer.Sql.Exec(q0, "SELECT * FROM GoodsObjectList");
            return (uint)q0.Tables[0].Rows.Count;
        }

        public bool CheckItemExists(uint itemindex, Session p)
        {
            for (int x = 0; x < p.Inventory.InventoryList.Count; x += 1)
            {
                if (p.Inventory.InventoryList[x].ItemID == itemindex && p.Inventory.InventoryList[x].Quantity != -1)
                {
                    return true;
                }
            }
            return false;
        }

        public int SelectPrice(uint itemuid)
        {
            for (int x = 0; x < InventoryList.Count; x++)
            {
                if (InventoryList[x].ItemUID == itemuid)
                {
                    DataSet q0 = new DataSet();
                    GameServer.Sql.Exec(q0, "SELECT Price FROM GoodsInfoList WHERE GoodsID = '{0}'", InventoryList[x].ItemID);
                    if (q0.Tables[0].Rows.Count > 0)
                    {
                        return Convert.ToInt32(q0.Tables[0].Rows[0]["Price"].ToString());
                    }
                }
            }
            return 300;
        }
    }
}
