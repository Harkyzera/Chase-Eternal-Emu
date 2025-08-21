using Common;
using libcomservice.Data;
using libcomservice.GameInf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace libcomservice.Request.Channel
{
    public class InventoryManager
    {
        public void SellItem(Session p, ReadBuffer r)
        {
            WriteBuffer pw = new WriteBuffer();
            r.Int();
            int m_dwDeleteCount = r.Int();
            pw.Int(m_dwDeleteCount);
            for (int i = 0; i < m_dwDeleteCount; i += 1)
            {
                int unk = r.Int();
                pw.Int(unk);
                uint m_dwUID = r.UInt();
                pw.UInt(m_dwUID);
                p.Account.GamePoints += SelectPrice(p, m_dwUID);
                RemoveItem(p, m_dwUID);
            }
            int unk2 = r.Int();
            pw.Int(unk2);

            WriteBuffer ks = new WriteBuffer();
            ks.Int(0);//dwOK
            ks.Int(p.Account.GamePoints);
            ks.Long(0);
            ks.ArrayBytes(pw.GetBuffer());
            p.Session_Send(ks, 867);
        }

        public void AttributeList(Session Player, ReadBuffer r)
        {
            r.Int();
            uint itemuid = r.UInt();
            WriteBuffer wb = new WriteBuffer();
            wb.HexArray("00 00 00 00 00 00 00 00 00 00 00 03 00 00 00 0C 00 00 00 42 A2 00 00 00 01 00 41 F0 00 00 00 02 00 41 F0 00 00 00 07 00 40 20 00 00 00 08 00 3F 90 A3 D7 00 09 00 40 80 00 00 00 0A 00 3E 2C 08 31 00 03 00 43 09 00 00 00 04 00 42 B4 00 00 00 0C 00 3F 07 AE 14 00 1C 00 40 95 C2 8F 00 1A 00 43 5E 00 00 00 00 00 01 00 00 00 1A");
            Player.Session_Send(wb, 781);
        }

        public void SelectAttribute(Session Player, ReadBuffer r)
        {
            r.Int();
            uint itemuid = r.UInt();
            r.Jump(71);
            WriteBuffer wb = new WriteBuffer();
            wb.Int(0);
            wb.HexArray("00 13 40 E8 00 00 00 00 03 FB B8 A7 FF FF FF FF FF FF FF FF 00 02 00 00 00 00 FF FF FF FF 00 00 00 00 5A 7F 4B 15 00 00 00 00 00 00 00 02 00 00 00 00 00 02 00 00 00 00 01 02 00 00 00 03 00 00 01 42 A2 00 00 01 03 01 43 09 00 00 02 0C 01 3F 07 AE 14 00 00 00 00 00 00 00 00 00 00 00 00 12 00 00 00 00 00 00 00 00");
            Player.Session_Send(wb, 783);
        }

        private void RemoveItem(Session p, uint itemuid)
        {
            for (int x = 0; x < p.Inventory.InventoryList.Count; x++)
            {
                if (p.Inventory.InventoryList[x].ItemUID == itemuid)
                {
                    p.Inventory.InventoryList.Remove(p.Inventory.InventoryList[x]);
                }
            }
            Querys.Execute_RemoveItem(p.Account.Login, itemuid);
        }

        public void SendUserWeaponChange(Session player, ReadBuffer reader)
        {
            WriteBuffer Write = new WriteBuffer();
            Write.HexArray("00 00 00 03 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00");
            player.Session_Send(Write, 1444);
            player.Inventory.SendInventory(player);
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

        private int LoadPeriod(uint goodsid)
        {
            DataSet q0 = new DataSet();
            GameServer.Sql.Exec(q0, "SELECT Duration FROM GoodsInfoList WHERE GoodsID = '{0}'", goodsid);
            if (q0.Tables[0].Rows.Count > 0)
            {
                return Convert.ToByte(q0.Tables[0].Rows[0]["Duration"].ToString());
            }
            return -1;
        }

        private string LoadItemName(uint goodsid)
        {
            DataSet q0 = new DataSet();
            GameServer.Sql.Exec(q0, "SELECT GoodsName FROM GoodsInfoList WHERE GoodsID = '{0}'", goodsid);
            if (q0.Tables[0].Rows.Count > 0)
            {
                return q0.Tables[0].Rows[0]["GoodsName"].ToString();
            }
            return string.Empty;
        }

        private int SelectPrice(Session p, uint itemuid)
        {
            for (int x = 0; x < p.Inventory.InventoryList.Count; x++)
            {
                if (p.Inventory.InventoryList[x].ItemUID == itemuid)
                {
                    DataSet q0 = new DataSet();
                    GameServer.Sql.Exec(q0, "SELECT Price FROM GoodsInfoList WHERE GoodsID = '{0}'", p.Inventory.InventoryList[x].ItemID);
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
