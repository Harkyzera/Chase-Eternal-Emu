using Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace libcomservice.Request.Player
{
    public struct PetInfo
    {
        public int PetUID,PetID;
        public string PetName;
        public byte Promotion;
        public int Atk0, Atk1;
    }
    public class Pet
    {
        public List<PetInfo> Pets = new List<PetInfo>();
        public void LoadPets(int accountId)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT * FROM  GPet   WHERE LoginUID = '{0}'", accountId);
            for(int x=0; x < query.Tables[0].Rows.Count; x++)
            {
                int atk0 = 0, atk1 = 0;
                DataSet query0 = new DataSet();
                GameServer.Sql.Exec(query0, "SELECT * FROM GPetEquip WHERE PetUID = '{0}' AND ItemType = '0'", Convert.ToInt32(query.Tables[0].Rows[x]["PetUID"].ToString()));
                if (query0.Tables[0].Rows.Count > 0)
                    atk0 = Convert.ToInt32(query0.Tables[0].Rows[0]["ItemUID"].ToString());
                DataSet query1 = new DataSet();
                GameServer.Sql.Exec(query1, "SELECT * FROM GPetEquip WHERE PetUID = '{0}' AND ItemType = '1'", Convert.ToInt32(query.Tables[0].Rows[x]["PetUID"].ToString()));
                if (query1.Tables[0].Rows.Count > 0)
                    atk1 = Convert.ToInt32(query1.Tables[0].Rows[0]["ItemUID"].ToString());

                Pets.Add(new PetInfo() 
                { 
                    PetID = Convert.ToInt32(query.Tables[0].Rows[x]["PetID"].ToString()),
                    PetUID = Convert.ToInt32(query.Tables[0].Rows[x]["PetUID"].ToString()),
                    PetName = query.Tables[0].Rows[x]["PetName"].ToString(),
                    Promotion = Convert.ToByte(query.Tables[0].Rows[x]["Promotion"].ToString()),
                    Atk0 = atk0,
                    Atk1 = atk1
                });
            }
        }

        private string GetPetName(uint petid)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT Name FROM GMessageName WHERE ItemID = '{0}'", petid);
            if (query.Tables[0].Rows.Count > 0)
            {
                return query.Tables[0].Rows[0]["Name"].ToString();
            }
            return "GCEternalPet";
        }

        private uint GetPetAtk(uint petid)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT ItemID FROM GPetItem WHERE PetID = '{0}'", petid);
            if (query.Tables[0].Rows.Count > 0)
            {
                return Convert.ToUInt32(query.Tables[0].Rows[0]["ItemID"].ToString());
            }
            return 0;
        }

        private byte GetPetPromotion(uint petid, uint atk)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT Promotion FROM GPetItem WHERE PetID = '{0}' AND ItemID = '{1}'", petid, atk);
            if (query.Tables[0].Rows.Count > 0)
            {
                return Convert.ToByte(query.Tables[0].Rows[0]["Promotion"].ToString());
            }
            return 0;
        }

        public void PetCustom(Session player, ReadBuffer reader) 
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT * FROM GPetItem");

            WriteBuffer pw = new WriteBuffer();
            pw.Int(query.Tables[0].Rows.Count);
            for (int x = 0; x < query.Tables[0].Rows.Count; x++ )
            {
                pw.UInt(Convert.ToUInt32(query.Tables[0].Rows[x]["ItemID"].ToString()));
                pw.Byte(Convert.ToByte(query.Tables[0].Rows[x]["Promotion"].ToString()));
                pw.Int(1);
                pw.UInt(Convert.ToUInt32(query.Tables[0].Rows[x]["PetID"].ToString()));
            }
            pw.Byte(0);
            
            player.Session_Send(pw, 518);
        }

        private int PetExists(uint petid, uint petuid, int loginuid,string PetName)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT * FROM GPet WHERE PetID = '{0}' AND PetUID = '{1}' AND LoginUID = '{2}'", petid, petuid, loginuid);
            if (query.Tables[0].Rows.Count > 0)
            {
                return 0;
            }
            else
            {

                libcomservice.Data.Querys.InsertPet(loginuid, petid, petuid, PetName);
                return 1;
            }
        }

        public void CreatePet(Session player, ReadBuffer reader)
        {
            reader.Jump(1);
            uint PetID = reader.UInt();
            reader.Jump(4);
            uint PetUID = reader.UInt();
            string PetName = GetPetName(PetID);
            int m_mapInitExp = 3;
            int m_dwEXP = 100;
            int m_iLevel = 0;
            uint atkId = GetPetAtk(PetID);
            uint atkUid = player.Inventory.GetUID();
            int quantity = 100;
            byte m_cPromotion = GetPetPromotion(PetID, atkId);
            int m_nHatchingID = -1;
            int m_iInitSatiation = 1000;
            int m_iSatiation = 1000;

            WriteBuffer write = new WriteBuffer();
            write.Int(0);
            write.Byte(255);
            write.Int(PetExists(PetID, PetUID, player.Account.AccountID,PetName));
            write.UInt(PetUID);
            write.UInt(PetID);
            write.UNIString(PetName);
            write.Int(m_mapInitExp);
            for (byte x = 0; x < m_mapInitExp; x++)
            {
                write.Byte(x);
                write.Int(100);
            }
            write.Int(m_dwEXP);
            write.Int(m_iLevel);
            write.Byte(m_cPromotion);
            write.Int(m_nHatchingID);
            write.Int(m_iInitSatiation);
            write.Int(m_iSatiation);
            write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF");
            if (atkId > 0)
            {
                if (player.Inventory.ItemExists(atkId, player).ItemID == atkId)
                {
                    write.Int(0);
                }
                else
                {
                    write.Int(1);
                    write.UInt(atkId);
                    write.Int(1);
                    write.UInt(atkUid);
                    write.Int(quantity);
                    write.Int(quantity);
                    write.HexArray("00 00 FF FF 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00");
                    player.Inventory.AddItem(player.Account.Login, atkId, quantity, atkUid,0, -1);
                }
            }
            else
            {
                write.Int(0);
            }

            player.Session_Send(write, 206);
        }
    }
}
