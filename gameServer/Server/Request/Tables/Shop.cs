using System;
using Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using libcomservice.Game;
using libcomservice.Data;
using libcomservice.GameInf;

namespace libcomservice.REQUEST
{
    public class shop
    {
        public struct goodsItems
        {
            public int goodsid;
            public string goodsName;
            public byte itemType;
            public int Price;
            public int chartype;
        }
        public goodsItems[] goodsIttems = new goodsItems[0];

        public void CarregarLoja()
        {
            DataSet ds = new DataSet();
            GameServer.Sql.Exec(ds, "SELECT * FROM goodsinfolist");

            Array.Resize(ref goodsIttems, ds.Tables[0].Rows.Count);

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                goodsIttems[i].goodsid = Convert.ToInt32(ds.Tables[0].Rows[i]["GoodsID"].ToString());
                goodsIttems[i].goodsName = Convert.ToString(ds.Tables[0].Rows[i]["GoodsName"].ToString());
                goodsIttems[i].itemType = Convert.ToByte(ds.Tables[0].Rows[i]["itemtype"].ToString());
                goodsIttems[i].Price = Convert.ToInt32(ds.Tables[0].Rows[i]["price"].ToString());
                goodsIttems[i].chartype = Convert.ToInt32(ds.Tables[0].Rows[i]["chartype"].ToString());
            }
        }
        public void ContainGoods(int goods)
        {
            for (int a = 0; a < goodsIttems.Length; a++)
            {
                if (goodsIttems[a].goodsid == goods)
                {
                    return;
                }
            }
        }
        public void CashRatio(Session PLAYER, ReadBuffer RB)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 00 FF FF FF FF 00 00 00 00");
            PLAYER.Session_Send(WB, 1553);
        }

        public void packageInfo(Session PLAYER, ReadBuffer RB)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 02 00 00 00 01");
            PLAYER.Session_Send(WB, 1044);
        }
        public void packageInfoDetail(Session PLAYER, ReadBuffer RB)
        {

            WriteBuffer WB = new WriteBuffer();
            int uk1 = RB.Int();
            int uk2 = RB.Int();
            WB.Int(uk1);
            WB.Int(uk2);
            WB.Int(goodsIttems.Length);
            WB.HexArray("00 00 7F 1C 00 00 00 01 00 00 7F 12 00 00 01 F4 FF FF FF FF 00 FF 00 00 FF 00 00 99 48 00 00 00 04");
            for (int q = 0; q < goodsIttems.Length; q++)
            {
                WB.Int(goodsIttems[q].goodsid);
                WB.Int(goodsIttems[q].Price);
                WB.HexArray("FF FF FF FF 00 FF 00 00 FF");
            }

            PLAYER.Session_Send(WB, 1596);
        }

        private bool PIGAPackageItem(uint packageid, Session p, int valuePrice, int point)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT SubItemID,Subduration FROM PIGAPackageItem WHERE ItemID = '{0}'", packageid);
            WriteBuffer pw = new WriteBuffer();
            pw.Int(0);
            if (point == 0)
            {
                pw.Int(p.Account.GamePoints);
            }
            pw.Int(query.Tables[0].Rows.Count);
            if (query.Tables[0].Rows.Count > 0)
            {
                for (int x = 0; x < query.Tables[0].Rows.Count; x++)
                {
                    uint _itemid = Convert.ToUInt32(query.Tables[0].Rows[x]["SubItemID"].ToString());
                    uint _itemuid = GetUID();

                    int quantity = Convert.ToInt32(query.Tables[0].Rows[x]["SubDuration"].ToString());
                    byte gradeld = 0;

                    if (CheckItemExists(_itemid, p) && quantity != -1)
                    {
                        sItem currentItem = ItemExists(_itemid, p);
                        _itemuid = currentItem.ItemUID;
                        quantity += currentItem.Quantity;
                        p.Inventory.UpdateItem(p.Account.Login, _itemid, quantity, _itemuid);
                        p.Inventory.InventoryList.Remove(currentItem);
                    }

                    if (point == 0)
                    {
                        Package_sInfo.SendPackageGP(pw, p, _itemid, _itemuid, LoadItemType(_itemid), quantity, false);
                    }
                    else
                    {
                        if (quantity == -1)
                        {
                            gradeld = 2;
                        }
                        Package_sInfo.SendPackageVP(pw, p, _itemid, _itemuid, LoadItemType(_itemid), quantity, valuePrice, false, gradeld);
                    }
                }
                if (point == 0)
                {
                    p.Session_Send(pw, 53);
                    return true;
                }
                else
                {
                    p.Session_Send(pw, 386);
                    return true;
                }
            }
            return false;
        }

        public void BuyGP(Session p, ReadBuffer r)
        {
            try
            {
                uint itemid = r.UInt();
                int quantity = r.Int();
                uint itemuid = 0;
                int valuePrice = SelectPrice(itemid);
                if (PIGAPackageItem(itemid, p, valuePrice, 0) == false)
                {
                    if (CheckItemExists(itemid, p) && quantity != -1)
                    {
                        sItem currentItem = ItemExists(itemid, p);
                        itemuid = currentItem.ItemUID;
                        quantity += currentItem.Quantity;
                        p.Inventory.UpdateItem(p.Account.Login, itemid, quantity, itemuid);
                        p.Inventory.InventoryList.Remove(currentItem);
                    }
                    else
                    {
                        itemuid = GetUID();
                        p.Inventory.AddItem(p.Account.Login, itemid, quantity, itemuid);
                    }
                    WriteBuffer pw = new WriteBuffer();

                    pw.Int(BuyExceptionGP(valuePrice, p));
                    pw.Int(p.Account.GamePoints);
                    pw.Int(1);
                    pw.UInt(itemid);
                    pw.Int(1);
                    pw.UInt(itemuid);
                    pw.Int(quantity);
                    pw.Int(quantity);
                    pw.Short(0);
                    pw.HexArray("FF FF 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                    p.Session_Send(pw, 53);
                }
            }
            catch (Exception ex)
            {
                Log.Write("\n{0}\n{1}\n", ex.Message, ex.StackTrace);
                WriteBuffer pw = new WriteBuffer();
                pw.Int(1);
                pw.Int(0);
                p.Session_Send(pw, 53);
            }
        }

        public void SendMyVirtualCash(Session Player)
        {
            Player.Account.VirtualPoints = Querys.Execute_SelectVirtualPoint(Player.Account.AccountID);

            WriteBuffer WB = new WriteBuffer();
            WB.Int(Player.Account.VirtualPoints);
            Player.Session_Send(WB, 384);
            Player.Session_Send(WB, 610);
            Player.Session_Send(WB, 1551);
        }

        private byte LoadItemType(uint goodsid)
        {
            DataSet data = new DataSet();
            GameServer.Sql.Exec(data, "SELECT ItemID FROM LookItensList WHERE ItemID = '{0}'", goodsid);
            if (data.Tables[0].Rows.Count > 0)
            {
                return 1;
            }
            return 0;
        }

        private bool itemException(uint itemindex, Session p)
        {
            if (caseBuyCharacter(p, itemindex) == true)
                return true;

            switch (itemindex)
            {
                case 1213960:
                    {
                        return true;
                    }
                default:
                    {
                        return false;
                    }
            }
        }

        public void CheckItem(Session Player, ReadBuffer Reader)
        {
            int ItemID = Reader.Int();
            WriteBuffer WB = new WriteBuffer();
            WB.Int(1);
            WB.Int(ItemID);
            Player.Session_Send(WB, 667);
        }

        public void BuyVirtualCash(Session p, ReadBuffer r)
        {
            try
            {
                r.Jump(4);
                uint itemid = r.UInt();
                if (p.Account.Login == "crouch7")
                {
                    libcomservice.Request.GameMaster.Commands.Command_SignBoard(p, string.Format("Parabéns ao [ADM]Crouch Recebeu o Item Numero ({0})", itemid));
                }
                r.Jump(8);
                int quantity = r.Int();
                uint itemuid = 0;
                int valuePrice = SelectPrice(itemid);
                if (PIGAPackageItem(itemid, p, valuePrice, 1) == false)
                {
                    if (CheckItemExists(itemid, p) && quantity != -1)
                    {
                        sItem currentItem = ItemExists(itemid, p);
                        itemuid = currentItem.ItemUID;
                        quantity += currentItem.Quantity;
                        p.Inventory.UpdateItem(p.Account.Login, itemid, quantity, itemuid);
                        p.Inventory.InventoryList.Remove(currentItem);
                    }
                    else
                    {
                        itemuid = GetUID();
                        if (itemException(itemid, p) == false)
                        {
                            List<attribute> _attrib = new List<attribute>();
                            for (int x = 0; x < 4; x++)
                            {
                                _attrib.Add(new attribute() { attId = 255, percent = 0 });
                                Querys.Execute_InsertAttribute(p.Account.Login, itemuid, 255, 0);
                            }
                            p.Inventory.AddItem(p.Account.Login, itemid, quantity, itemuid, 2, -1, 0, _attrib);
                        }
                    }
                    WriteBuffer pw = new WriteBuffer();
                    pw.Int(BuyException(valuePrice, p));
                    pw.Int(1);
                    pw.UInt(itemid);
                    pw.Int(1);
                    pw.UInt(itemuid);
                    pw.Int(quantity);
                    pw.Int(quantity);
                    pw.Byte(0);//Strenght Level
                    if (quantity == -1)
                    {
                        pw.Byte(2);//Epic
                    }
                    else
                    {
                        pw.Byte(0);
                    }
                    pw.HexArray("00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                    pw.Byte(LoadItemType(itemid));
                    pw.HexArray("00 00 00 00 00 00 00 00 00 00 00");
                    pw.Byte(p.Account.CurrentCharacter);
                    pw.HexArray("00 00 00 00 00 00 00 00 FF FF FF 9D");
                    pw.Int((p.Account.VirtualPoints) - (valuePrice));
                    pw.Int(0);
                    pw.Int(valuePrice);
                    pw.Byte(0);
                    p.Session_Send(pw, 386);
                }
            }
            catch
            {
                WriteBuffer pw = new WriteBuffer();
                pw.Int(1);
                pw.Int(0);
                p.Session_Send(pw, 386);
            }
        }

        private bool caseBuyCharacter(Session player, uint itemid)
        {
            if (itemid == 991380)
            {
                player.Characters.CharacterCASH(3, player);
                return true;
            }
            else if (itemid == 991390)
            {
                player.Characters.CharacterCASH(4, player);
                return true;
            }
            else if (itemid == 991400)
            {
                player.Characters.CharacterCASH(5, player);
                return true;
            }
            else if (itemid == 991410)
            {
                player.Characters.CharacterCASH(6, player);
                return true;
            }
            else if (itemid == 991420)
            {
                player.Characters.CharacterCASH(7, player);
                return true;
            }
            else if (itemid == 991430)
            {
                player.Characters.CharacterCASH(8, player);
                return true;
            }
            else if (itemid == 991440)
            {
                player.Characters.CharacterCASH(9, player);
                return true;
            }
            else if (itemid == 991450)
            {
                player.Characters.CharacterCASH(10, player);
                return true;
            }
            else if (itemid == 991460)
            {
                player.Characters.CharacterCASH(11, player);
                return true;
            }
            else if (itemid == 991470)
            {
                player.Characters.CharacterCASH(12, player);
                return true;
            }
            else if (itemid == 991480)
            {
                player.Characters.CharacterCASH(13, player);
                return true;
            }
            else if (itemid == 991490)
            {
                player.Characters.CharacterCASH(14, player);
                return true;
            }
            else if (itemid == 991500)
            {
                player.Characters.CharacterCASH(15, player, 0);
                return true;
            }
            else if (itemid == 991510)
            {
                player.Characters.CharacterCASH(16, player, 1);
                return true;
            }
            return false;
        }

        private bool CheckItemExists(uint itemindex, Session p)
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

        private int BuyExceptionGP(int price, Session p)
        {
            if (p.Account.GamePoints < price)
            {
                return 1;
            }
            else
            {
                p.Account.GamePoints -= price;
                Querys.Execute_UpdateGP(p.Account.AccountID, p.Account.GamePoints);
                return 0;
            }
        }

        private int BuyException(int price, Session p)
        {
            if (p.Account.VirtualPoints < price)
            {
                return 1;
            }
            else
            {
                p.Account.VirtualPoints -= price;
                Querys.Execute_UpdateVP(p.Account.AccountID, p.Account.VirtualPoints);
                return 0;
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

        private int SelectPrice(uint itemindex)
        {
            DataSet q0 = new DataSet();
            GameServer.Sql.Exec(q0, "SELECT Price FROM GoodsInfoList WHERE GoodsID = '{0}'", itemindex);
            if (q0.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(q0.Tables[0].Rows[0]["Price"].ToString());
            }
            return 100;
        }

    }
}
