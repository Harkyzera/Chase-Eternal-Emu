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
    public struct PetAttacks
    {
        public int AtkID;
        public uint AtkUID;
    }

    public struct PetInfo
    {
        public int m_dwUID;
        public int m_dwID;
        public string m_strName;
        public int m_mapInitExp;
        public uint m_dwEXP;
        public int m_iLevel;
        public byte m_cPromotion;
        public int m_nHatchingID;
        public int m_iInitSatiation;
        public int m_iSatiation;
        public List<PetAttacks> Slot1;
        public List<PetAttacks> Slot2;
    }

    public struct Skill
    {
        public int SkillGroup;
        public int SkillID;
        public byte Promotion;      
    }

    public struct Coordi
    {
        public uint ItemID;
        public uint ItemUID;
    }

    public struct Equip
    {
        public uint ItemID;
        public uint ItemUID;
    }

    public struct Chars
    {
        public int CharType;
        public int Win;
        public int Lose;
        public int Promotion;
        public long Exp;
        public int Level;
        public uint SecondWeapon;
        public List<Equip> Equips;
        public List<Coordi> CoordiEquips;
        public List<Skill> Skills;
        public PetInfo[] Pet;
    }

    public class Character
    {
        public Chars[] MyCharacters;

        public int PositionCharacter(int CharacterID)
        {
            for (int i = 0; i < MyCharacters.Length; i++)
                if (MyCharacters[i].CharType == CharacterID)
                    return i;
            return 0;
        }

        public void LoadCharacters(string Login, int LoginUID)
        {
            DataSet DBAcess = new DataSet();
            GameServer.Sql.Exec(DBAcess, "SELECT * FROM  characters WHERE Login = '{0}' ORDER BY CharType ASC", Login);

            MyCharacters = new Chars[DBAcess.Tables[0].Rows.Count];

            if (DBAcess.Tables[0].Rows.Count == 0)
            {
                DataSet Query = new DataSet();
                GameServer.Sql.Exec(Query, "INSERT INTO characters (  Login,  CharType,  Promotion,  Exp,  Level, Win,  Lose,  PetID) VALUES  (    '{0}','0','0','100','1','0','0','0' )", Login);
            }

            for (int i = 0; i < DBAcess.Tables[0].Rows.Count; i++)
            {
                MyCharacters[i].CharType = Convert.ToInt32(DBAcess.Tables[0].Rows[i]["CharType"].ToString());
                MyCharacters[i].Promotion = Convert.ToInt32(DBAcess.Tables[0].Rows[i]["Promotion"].ToString());
                MyCharacters[i].Exp = Convert.ToInt64(DBAcess.Tables[0].Rows[i]["Exp"].ToString());
                MyCharacters[i].Level = Convert.ToInt32(DBAcess.Tables[0].Rows[i]["Level"].ToString());
                MyCharacters[i].Win = Convert.ToInt32(DBAcess.Tables[0].Rows[i]["Win"].ToString());
                MyCharacters[i].Lose = Convert.ToInt32(DBAcess.Tables[0].Rows[i]["Lose"].ToString());
                MyCharacters[i].SecondWeapon = Convert.ToUInt32(DBAcess.Tables[0].Rows[i]["SecondWeapon"].ToString());

                DataSet NewDBAcess = new DataSet();
                GameServer.Sql.Exec(NewDBAcess, "SELECT ItemID, ItemUID FROM  GEIEquipItem WHERE LoginUID = '{0}' AND CharType = '{1}'", LoginUID, MyCharacters[i].CharType);
                MyCharacters[i].Equips = new List<Equip>();
                for (int j = 0; j < NewDBAcess.Tables[0].Rows.Count; j++)
                {
                    MyCharacters[i].Equips.Add
                    (
                        new Equip()
                        {
                            ItemID = Convert.ToUInt32(NewDBAcess.Tables[0].Rows[j]["ItemID"].ToString()),
                            ItemUID = Convert.ToUInt32(NewDBAcess.Tables[0].Rows[j]["ItemUID"].ToString())
                        }
                    );
                }

                DataSet NewDBAcess_0 = new DataSet();
                GameServer.Sql.Exec(NewDBAcess_0, "SELECT * FROM  GEIEEquipLook WHERE LoginUID = '{0}' AND CharType = '{1}'", LoginUID, MyCharacters[i].CharType);
                MyCharacters[i].CoordiEquips = new List<Coordi>();
                for (int j = 0; j < NewDBAcess_0.Tables[0].Rows.Count; j++)
                {
                    MyCharacters[i].CoordiEquips.Add
                    (
                        new Coordi()
                        {
                            ItemID = Convert.ToUInt32(NewDBAcess_0.Tables[0].Rows[j]["ItemID"].ToString()),
                            ItemUID = Convert.ToUInt32(NewDBAcess_0.Tables[0].Rows[j]["ItemUID"].ToString())
                        }
                    );
                }

                DataSet NewDBAcess_1 = new DataSet();
                GameServer.Sql.Exec(NewDBAcess_1, "SELECT * FROM  STGSkillTreeSet WHERE LoginUID = '{0}' AND CharType = '{1}'", LoginUID, MyCharacters[i].CharType);
                MyCharacters[i].Skills = new List<Skill>();
                for (int j = 0; j < NewDBAcess_1.Tables[0].Rows.Count; j++)
                {
                    MyCharacters[i].Skills.Add
                    (
                        new Skill()
                        {
                            SkillID = Convert.ToInt32(NewDBAcess_1.Tables[0].Rows[j]["SkillID"].ToString()),
                            SkillGroup = Convert.ToInt32(NewDBAcess_1.Tables[0].Rows[j]["SetID"].ToString()),
                            Promotion = Convert.ToByte(NewDBAcess_1.Tables[0].Rows[j]["Promotion"].ToString())
                        }
                    );
                }

                MyCharacters[i].Pet = new PetInfo[1];
                MyCharacters[i].Pet[0].m_dwUID = Convert.ToInt32(DBAcess.Tables[0].Rows[i]["PetID"].ToString());
                MyCharacters[i].Pet[0].m_dwID = 0;
                MyCharacters[i].Pet[0].m_strName = "";
                MyCharacters[i].Pet[0].m_mapInitExp = 0;
                MyCharacters[i].Pet[0].m_dwEXP = 0;
                MyCharacters[i].Pet[0].m_iLevel = 0;
                MyCharacters[i].Pet[0].m_cPromotion = 0;
                MyCharacters[i].Pet[0].m_nHatchingID = 0;
                MyCharacters[i].Pet[0].m_iInitSatiation = 0;
                MyCharacters[i].Pet[0].m_iSatiation = 0;
                MyCharacters[i].Pet[0].Slot1 = new List<PetAttacks>();
                MyCharacters[i].Pet[0].Slot2 = new List<PetAttacks>();

                DataSet Query = new DataSet();
                GameServer.Sql.Exec(Query, "SELECT * FROM  GPet WHERE  LoginUID = '{0}' AND PetUID = '{1}'", LoginUID, MyCharacters[i].Pet[0].m_dwUID);
                if (Query.Tables[0].Rows.Count > 0)
                {
                    MyCharacters[i].Pet[0].m_strName = Query.Tables[0].Rows[0]["PetName"].ToString();
                    MyCharacters[i].Pet[0].m_dwUID = Convert.ToInt32(Query.Tables[0].Rows[0]["PetUID"].ToString());
                    MyCharacters[i].Pet[0].m_dwID = Convert.ToInt32(Query.Tables[0].Rows[0]["PetID"].ToString());
                    MyCharacters[i].Pet[0].m_mapInitExp = 3;
                    MyCharacters[i].Pet[0].m_dwEXP = 100;
                    MyCharacters[i].Pet[0].m_iLevel = 0;
                    MyCharacters[i].Pet[0].m_nHatchingID = -1;
                    MyCharacters[i].Pet[0].m_iInitSatiation = 1000;
                    MyCharacters[i].Pet[0].m_iSatiation = 1000;
                    MyCharacters[i].Pet[0].m_cPromotion = Convert.ToByte(Query.Tables[0].Rows[0]["Promotion"].ToString());
                    DataSet query0 = new DataSet();
                    GameServer.Sql.Exec(query0, "SELECT * FROM GPetEquip WHERE PetUID = '{0}' AND ItemType = '0'", MyCharacters[i].Pet[0].m_dwUID);
                    if (query0.Tables[0].Rows.Count > 0)
                    {
                        MyCharacters[i].Pet[0].Slot1.Add(new PetAttacks() { AtkID = Convert.ToInt32(query0.Tables[0].Rows[0]["ItemUID"].ToString()), AtkUID = Convert.ToUInt32(query0.Tables[0].Rows[0]["ItemUID"].ToString()) });
                    }
                    DataSet query1 = new DataSet();
                    GameServer.Sql.Exec(query1, "SELECT * FROM GPetEquip WHERE PetUID = '{0}' AND ItemType = '1'", MyCharacters[i].Pet[0].m_dwUID);
                    if (query1.Tables[0].Rows.Count > 0)
                    {
                        MyCharacters[i].Pet[0].Slot2.Add(new PetAttacks() { AtkID = Convert.ToInt32(query1.Tables[0].Rows[0]["ItemUID"].ToString()), AtkUID = Convert.ToUInt32(query1.Tables[0].Rows[0]["ItemUID"].ToString()) });
                    }
                }
            }
        }

        public void ChageSlot(Session player, ReadBuffer reader)
        {
            WriteBuffer Write = new WriteBuffer();
            Write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00");
            player.Session_Send(Write, 311);
        }

        public void CoordiEquipItem(Session player, ReadBuffer reader)
        {
            int CharactersCount = reader.Int();

            for (int i = 0; i < CharactersCount; i++)
            {
                player.Account.CurrentCharacter = reader.Byte();
                int CharacterPosition = player.Characters.PositionCharacter(player.Account.CurrentCharacter);
                reader.Jump(8);
                int ItemsCount = reader.Int();
                for (int j = 0; j < ItemsCount; j++)
                {
                    reader.Jump(4);
                    int ItemPosition = 0;
                    uint ItemUID = reader.UInt();

                    for (int i2 = 0; i2 < player.Inventory.InventoryList.Count; i2++)
                    {
                        if (player.Inventory.InventoryList[i2].ItemUID == ItemUID)
                        {
                            ItemPosition = i2; break;
                        }
                    }
                    uint ItemID = player.Inventory.InventoryList[ItemPosition].ItemID;

                    player.Characters.AddCoordiItem(ItemID, ItemUID, CharacterPosition);
                    DataSet NewDBInsert = new DataSet();
                    GameServer.Sql.Exec(NewDBInsert, "INSERT INTO GEIEEquipLook (  LoginUID,   CharType,  ItemUID,  ItemID) VALUES  (    '{0}',    '{1}',    '{2}',    '{3}')", player.Account.AccountID, player.Characters.MyCharacters[CharacterPosition].CharType, ItemUID, ItemID);
                }
                int DeleteCount = reader.Int();
                for (int j = 0; j < DeleteCount; j++)
                {
                    reader.Jump(4);
                    int ItemPosition = 0;
                    uint ItemUID = reader.UInt();

                    for (int i2 = 0; i2 < player.Inventory.InventoryList.Count; i2++)
                    {
                        if (player.Inventory.InventoryList[i2].ItemUID == ItemUID)
                        {
                            ItemPosition = i2; break;
                        }
                    }
                    uint ItemID = player.Inventory.InventoryList[ItemPosition].ItemID;

                    DataSet NewDBCheck = new DataSet();
                    GameServer.Sql.Exec(NewDBCheck, "DELETE FROM  GEIEEquipLook WHERE LoginUID = '{0}'   AND CharType = '{1}'   AND ItemID = '{2}'", player.Account.AccountID, player.Characters.MyCharacters[CharacterPosition].CharType, ItemID);
                    player.Characters.RemoveCoordiItem(ItemID, CharacterPosition);
                }
            }

            WriteBuffer Write = new WriteBuffer();

            Write.Int(player.Account.AccountID);
            Write.Int(player.Characters.MyCharacters.Length);
            for (int i = 0; i < player.Characters.MyCharacters.Length; i++)
            {
                Write.Byte((byte)player.Characters.MyCharacters[i].CharType);
                Write.Int(player.Characters.MyCharacters[i].CoordiEquips.Count);
                for (int j = 0; j < player.Characters.MyCharacters[i].CoordiEquips.Count; j++)
                {
                    Write.UInt(player.Characters.MyCharacters[i].CoordiEquips[j].ItemID);
                    Write.Int(1);
                    Write.UInt(player.Characters.MyCharacters[i].CoordiEquips[j].ItemUID);
                    Write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                }
            }
            if (player.Account.PlayerStatus == "ROOM")
            {
                for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
                {
                    if (player.Account.CurrentRoom.Slots[i].Active == true)
                    {

                        player.Account.CurrentRoom.Slots[i].Player.Session_Send(Write, 861);
                        player.Account.CurrentRoom.Slots[i].Player.Session_Send(Write, 862);
                        player.Account.CurrentRoom.Slots[i].Player.Session_Send(Write, 864);
                    }
                }
            }
            else
            {
                player.Session_Send(Write, 861);
                player.Session_Send(Write, 862);
                player.Session_Send(Write, 864);
            }
        }

        public void EquipItem(Session right, ReadBuffer rs)
        {
            try
            {
                string login = rs.UNIString();
                byte CurrentCharacter = rs.Byte();
                int charactersCount = rs.Int();
                if (charactersCount > 0)
                {
                    WriteBuffer pw = new WriteBuffer();
                    byte inc = rs.GetBuffer()[rs.GetBuffer().Length - 1];
                    byte[] data = new byte[rs.GetBuffer().Length - 7 - 5 - inc - 6];
                    Array.Copy(rs.GetBuffer(), 7, data, 0, data.Length);
                    pw.ArrayBytes(data);
                    pw.Int(right.Account.AccountID);
                    pw.Short(0);

                    right.Account.CurrentCharacter = CurrentCharacter;

                    for (int i = 0; i < charactersCount; i++)
                    {
                        byte currentChar = rs.Byte();
                        int position = right.Characters.PositionCharacter(currentChar);

                        DataSet data_0 = new DataSet();
                        GameServer.Sql.Exec(data_0, "DELETE FROM GEIEquipItem WHERE LoginUID = '{0}' AND CharType = '{1}'", right.Account.AccountID, currentChar);

                        int equipsCount = rs.Int();
                        for (int j = 0; j < equipsCount; j++)
                        {
                            uint _i = rs.UInt();
                            int _u = rs.Int();
                            uint _ui = rs.UInt();
                            byte upgrade = rs.Byte();
                            byte grade = rs.Byte();
                            int lv = rs.Int();
                            byte __u = rs.Byte();
                            int ___u = rs.Int();
                            int ____u = rs.Int();
                            int attribs = rs.Int();
                            for (int z = 0; z < attribs; z++)
                            {
                                byte _z = rs.Byte();
                                byte _attrib = rs.Byte();
                                byte __z = rs.Byte();
                                byte[] percent = rs.ArrayBytes(4);
                            }
                            right.Characters.AddEquipment(_i, _ui, position);
                            DataSet NewDBInsert = new DataSet();
                            GameServer.Sql.Exec(NewDBInsert, "INSERT INTO GEIEquipItem (  LoginUID,   CharType,  ItemUID,  ItemID, ItemType) VALUES  (    '{0}',    '{1}',    '{2}',    '{3}', 'false')", right.Account.AccountID, right.Characters.MyCharacters[position].CharType, _ui, _i);
                        }

                        int deleteEquipsCount = rs.Int();
                        for (int j = 0; j < deleteEquipsCount; j++)
                        {
                            uint _i = rs.UInt();
                            int _u = rs.Int();
                            uint _ui = rs.UInt();
                            byte upgrade = rs.Byte();
                            byte grade = rs.Byte();
                            int lv = rs.Int();
                            byte __u = rs.Byte();
                            int ___u = rs.Int();
                            int ____u = rs.Int();
                            int attribs = rs.Int();
                            for (int z = 0; z < attribs; z++)
                            {
                                byte _z = rs.Byte();
                                byte _attrib = rs.Byte();
                                byte __z = rs.Byte();
                                byte[] percent = rs.ArrayBytes(4);
                            }
                            right.Characters.RemoveEquipment(_i, position);
                            DataSet NewDBCheck = new DataSet();
                            GameServer.Sql.Exec(NewDBCheck, "DELETE FROM  GEIEquipItem WHERE LoginUID = '{0}'   AND CharType = '{1}'   AND ItemID = '{2}'", right.Account.AccountID, right.Characters.MyCharacters[position].CharType, _i);
                        }

                        int m_dwPetIsNew = rs.Int();
                        int m_dwPetUID = rs.Int();
                        int m_dwPetID = rs.Int();
                        string m_strPetName = rs.String();
                        int m_mapInitExp = rs.Int();
                        for (int x = 0; x < m_mapInitExp; x++)
                        {
                            rs.Byte();
                            rs.Int();
                        }
                        uint m_dwExp = rs.UInt();
                        int m_iLevel = rs.Int();
                        byte m_cPromotion = rs.Byte();
                        int m_nHatchingID = rs.Int();
                        int m_iInitSatiation = rs.Int();
                        int m_iSatiation = rs.Int();

                        Querys.SetCharacterPet(right, m_dwPetID, m_dwPetUID, m_strPetName, right.Characters.MyCharacters[position].CharType);

                        uint m_vecEquipItem = rs.UInt();
                        right.Characters.MyCharacters[position].Pet[0].Slot1.Clear();
                        DataSet UpdateQuery = new DataSet();
                        GameServer.Sql.Exec(UpdateQuery, "DELETE FROM GPetEquip WHERE PetUID = '{0}'", m_dwPetUID);
                        for (uint x = 0; x < m_vecEquipItem; x++)
                        {
                            uint m_dwPetAtkId = rs.UInt();
                            rs.Jump(4);
                            uint m_dwPetAtkUID = rs.UInt();
                            rs.Byte();
                            right.Characters.AddAtkPetSlot1(m_dwPetUID, (int)m_dwPetAtkId, m_dwPetAtkUID, position, right);
                        }
                        uint m_vecEquipItem2 = rs.UInt();
                        right.Characters.MyCharacters[position].Pet[0].Slot2.Clear();
                        for (uint x = 0; x < m_vecEquipItem2; x++)
                        {
                            uint m_dwPetAtkId = rs.UInt();
                            rs.Jump(4);
                            uint m_dwPetAtkUID = rs.UInt();
                            rs.Byte();
                            right.Characters.AddAtkPetSlot2(m_dwPetUID, (int)m_dwPetAtkId, m_dwPetAtkUID, position, right);
                        }

                        right.Characters.MyCharacters[position].Pet[0].m_dwUID = m_dwPetUID;
                        right.Characters.MyCharacters[position].Pet[0].m_dwID = m_dwPetID;
                        right.Characters.MyCharacters[position].Pet[0].m_strName = m_strPetName;
                        right.Characters.MyCharacters[position].Pet[0].m_cPromotion = m_cPromotion;
                        right.Characters.MyCharacters[position].Pet[0].m_dwEXP = m_dwExp;
                        right.Characters.MyCharacters[position].Pet[0].m_iInitSatiation = m_iInitSatiation;
                        right.Characters.MyCharacters[position].Pet[0].m_iLevel = m_iLevel;
                        right.Characters.MyCharacters[position].Pet[0].m_iSatiation = m_iSatiation;
                        right.Characters.MyCharacters[position].Pet[0].m_mapInitExp = m_mapInitExp;
                        right.Characters.MyCharacters[position].Pet[0].m_nHatchingID = m_nHatchingID;

                        rs.Jump(46);
                    }
                    if (right.Account.CurrentRoom != null)
                    {
                        for (int i = 0; i < right.Account.CurrentRoom.MaxPlayers; i++)
                        {
                            if (right.Account.CurrentRoom.Slots[i].Active == true)
                            {
                                right.Account.CurrentRoom.Slots[i].Player.Session_Send(pw, 64);
                            }
                        }
                    }
                    else
                    {
                        right.Session_Send(pw, 64);
                    }
                }
                else
                {
                    WriteBuffer wb = new WriteBuffer();
                    wb.UNIString(right.Account.Login);
                    wb.Byte(0);
                    wb.Int(right.Characters.MyCharacters.Length);
                    for (int i = 0; i < right.Characters.MyCharacters.Length; i++)
                    {
                        wb.Byte((byte)right.Characters.MyCharacters[i].CharType);
                        wb.Int(right.Characters.MyCharacters[i].Equips.Count);
                        for (int j = 0; j < right.Characters.MyCharacters[i].Equips.Count; j++)
                        {
                            sItem item = right.Inventory.GetCurrentItem(right.Characters.MyCharacters[i].Equips[j].ItemUID);
                            wb.UInt(item.ItemID);
                            wb.Int(1);
                            wb.UInt(item.ItemUID);
                            wb.Int();
                            wb.Int();
                            wb.Int();
                            wb.Byte();
                            wb.Byte();
                            wb.Byte();
                            wb.Int();
                            wb.Int(item.Attribs.Count);
                            for (byte x = 0; x < item.Attribs.Count; x++)
                            {
                                wb.Byte(x);
                                wb.Byte(item.Attribs[x].attId);
                                wb.Byte(1);
                                wb.UShort((ushort)(15800 + (15 * item.Attribs[x].percent)));
                                wb.Short(0);
                            }
                        }
                        wb.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                    }
                    wb.Int(right.Account.AccountID);
                    wb.Short(0);

                    right.Session_Send(wb, 64);
                }
            }
            catch (Exception ex)
            {
                Log.Write("Error on Equip:\n{0}\n\n{1}\n\n", ex.Message, ex.StackTrace);
                WriteBuffer pw = new WriteBuffer();
                byte inc = rs.GetBuffer()[rs.GetBuffer().Length - 1];
                byte[] data = new byte[rs.GetBuffer().Length - 7 - 5 - inc - 6];
                Array.Copy(rs.GetBuffer(), 7, data, 0, data.Length);
                pw.ArrayBytes(data);
                pw.Int(right.Account.AccountID);
                pw.Short(0);
                right.Session_Send(pw, 64);
            }
        }

        internal void AddAtkPetSlot1(int _petuid, int _petAtkId, uint _petAtkUID, int charPosition, Session right)
        {
            right.Characters.MyCharacters[charPosition].Pet[0].Slot1.Add(new PetAttacks() { AtkID = _petAtkId, AtkUID = _petAtkUID });
            DataSet InsertQuery = new DataSet();
            GameServer.Sql.Exec(InsertQuery, "INSERT INTO GPetEquip(PetUID,ItemUID,ItemType)VALUES('{0}','{1}','0')", _petuid, _petAtkId);
        }

        internal void AddAtkPetSlot2(int _petuid, int _petAtkId, uint _petAtkUID, int charPosition, Session right)
        {
            right.Characters.MyCharacters[charPosition].Pet[0].Slot2.Add(new PetAttacks() { AtkID = _petAtkId, AtkUID = _petAtkUID });
            DataSet InsertQuery = new DataSet();
            GameServer.Sql.Exec(InsertQuery, "INSERT INTO GPetEquip(PetUID,ItemUID,ItemType)VALUES('{0}','{1}','1')", _petuid,_petAtkId);
        }

        internal void AddCoordiItem(uint _itemID, uint _ItemUID, int CharacterPosition)
        {
            MyCharacters[CharacterPosition].CoordiEquips.Add
                (
                    new Coordi() { ItemID = _itemID, ItemUID = _ItemUID }
                );
        }

        internal void RemoveCoordiItem(uint _itemID, int CharacterPosition)
        {
            int ItemPosition = 0;

            for (int i = 0; i < MyCharacters[CharacterPosition].CoordiEquips.Count; i++)

                if (MyCharacters[CharacterPosition].CoordiEquips[i].ItemID == _itemID)
                    ItemPosition = i;

            MyCharacters[CharacterPosition].CoordiEquips.Remove(MyCharacters[CharacterPosition].CoordiEquips[ItemPosition]);
        }

        internal void AddEquipment(uint _itemID, uint _ItemUID, int CharacterPosition)
        {
            MyCharacters[CharacterPosition].Equips.Add
                (
                    new Equip() { ItemID = _itemID, ItemUID = _ItemUID }
                );
        }

        internal void RemoveEquipment(uint _itemID, int CharacterPosition)
        {
            for (int i = 0; i < MyCharacters[CharacterPosition].Equips.Count; i++)
                if (MyCharacters[CharacterPosition].Equips[i].ItemID == _itemID)
                    MyCharacters[CharacterPosition].Equips.Remove(MyCharacters[CharacterPosition].Equips[i]);
        }

        public void CharacterCASH(byte chartype, Session player, byte promotion = 3)
        {
            long exp = 100;
            int win = 0;
            int lose = 0;
            int level = 1;

            int totalequips = 0;
            int helm = 0;
            int upper = 0;
            int down = 0;
            int weapon = 0;
            int gloves = 0;
            int shoes = 0;
            int itemuid = 0;

            if (chartype == 17)
            {
                promotion = 1;
                exp = 28982;
                level = 20;
            }
            else if (chartype == 16)
            {
                promotion = 0;
            }
            else if (chartype == 18)
            {
                promotion = 0;
                exp = 28982;
                level = 20;
            }
            else if (chartype == 15)
            {
                promotion = 1;
            }
            else if (chartype == 10)
            {
                exp = 114074;
                level = 30;
            }
            else if (chartype == 19)
            {
                exp = 114074;
                level = 30;
                promotion = 0;
            }

            WriteBuffer write = new WriteBuffer();
            write.Int(0);
            write.Byte(chartype);
            write.Int(0);
            write.Byte(promotion);
            write.Byte(promotion);
            write.Long(exp);
            write.Int(win);
            write.Int(lose);
            write.Int(win);
            write.Int(lose);
            write.Long(0);
            write.Long(exp);
            write.Int(level);
            write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 A0 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 64 00 00 00 00 00 00 00 64 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 2C 00 00 01 2C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 07");
            Serializables.Write_StagesInfo(write, player);
            write.Int(totalequips);
            if (totalequips > 0)
            {
                itemuid += 1;
                write.Int(helm);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(upper);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(down);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(weapon);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(gloves);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(shoes);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");
            }
            write.HexArray("00 00 00 01 11 FF 00 00 00 01 00 00 06 1F 00 00 00 02");
            write.HexArray("00 00 00 13 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 00 00 03 00 00 00 03 00 00 00 00 00 00 00 00 00 00 00 00 00 04 00 00 00 04 00 00 00 00 00 00 00 00 00 00 00 00 00 05 00 00 00 05 00 00 00 00 00 00 00 00 00 00 00 00 00 06 00 00 00 06 00 00 00 00 00 00 00 00 00 00 00 00 00 07 00 00 00 07 00 00 00 00 00 00 00 00 00 00 00 00 00 08 00 00 00 08 00 00 00 00 00 00 00 00 00 00 00 00 00 09 00 00 00 09 00 00 00 00 00 00 00 00 00 00 00 00 00 0A 00 00 00 0A 00 00 00 00 00 00 00 00 00 00 00 00 00 0B 00 00 00 0B 00 00 00 00 00 00 00 00 00 00 00 00 00 0C 00 00 00 0C 00 00 00 00 00 00 00 00 00 00 00 00 00 0D 00 00 00 0D 00 00 00 00 00 00 00 00 00 00 00 00 00 0E 00 00 00 0E 00 00 00 00 00 00 00 00 00 00 00 00 00 0F 00 00 00 0F 00 00 00 00 00 00 00 00 00 00 00 00 00 10 00 00 00 10 00 00 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 11 00 00 00 00 00 00 00 00 00 00 00 00 00 12 00 00 00 12 00 00 00 00 00 00 00 00 00 00");
            player.Session_Send(write, 1409);

            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "INSERT INTO characters (  Login,  CharType,  Promotion,  Exp,  Level,  Win,  Lose,  PetID) VALUES  (    '{0}',    '{1}',  '{2}',    '{3}',    '{4}',    '{5}',    '{6}', '0'  )", player.Account.Login, chartype, promotion, exp, level, win, lose, 0);

            Array.Resize(ref player.Characters.MyCharacters, player.Characters.MyCharacters.Length + 1);

            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].CharType = chartype;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Exp = exp;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Level = level;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Promotion = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Win = win;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Lose = lose;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Equips = new List<Equip>();
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Skills = new List<Skill>();
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].CoordiEquips = new List<Coordi>();

            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet = new PetInfo[1];
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_dwUID = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_dwID = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_strName = "";
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_mapInitExp = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_dwEXP = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_iLevel = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_cPromotion = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_nHatchingID = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_iInitSatiation = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_iSatiation = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].Slot1 = new List<PetAttacks>();
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].Slot2 = new List<PetAttacks>();
        }

        public void NewCharacter(Session player, ReadBuffer reader)
        {
            byte chartype = reader.Byte();
            int unk = reader.Int();

            byte promotion = 0;
            long exp = 100;
            int win = 0;
            int lose = 0;
            int level = 1;

            int totalequips = 0;
            int helm = 0;
            int upper = 0;
            int down = 0;
            int weapon = 0;
            int gloves = 0;
            int shoes = 0;
            int itemuid = 0;
            if (chartype == 17)
            {
                promotion = 1;
                exp = 28982;
                level = 20;
            }
            else if (chartype == 16)
            {
                promotion = 0;
            }
            else if (chartype == 18)
            {
                promotion = 0;
                exp = 28982;
                level = 20;
            }
            else if (chartype == 15)
            {
                promotion = 1;
            }
            else if (chartype == 10)
            {
                exp = 114074;
                level = 30;
            }
            else if (chartype == 19)
            {
                exp = 114074;
                level = 30;
                promotion = 0;
            }

            WriteBuffer write = new WriteBuffer();
            write.Int(0);
            write.Byte(chartype);
            write.Int(0);
            write.Byte(promotion);
            write.Byte(promotion);
            write.Long(exp);
            write.Int(win);
            write.Int(lose);
            write.Int(win);
            write.Int(lose);
            write.Long(0);
            write.Long(exp);
            write.Int(level);
            write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 A0 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 64 00 00 00 00 00 00 00 64 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 2C 00 00 01 2C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 07");
            Serializables.Write_StagesInfo(write, player);
            write.Int(totalequips);
            if (totalequips > 0)
            {
                itemuid += 1;
                write.Int(helm);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(upper);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(down);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(weapon);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(gloves);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");

                itemuid += 1;
                write.Int(shoes);
                write.Int(1);
                write.Int(itemuid);
                write.Int(-1);
                write.Int(-1);
                write.HexArray("00 02 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 59 DF 1E A8 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00");
            }
            write.HexArray("00 00 00 01 11 FF 00 00 00 01 00 00 06 1F 00 00 00 02");
            write.HexArray("00 00 00 13 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 00 00 03 00 00 00 03 00 00 00 00 00 00 00 00 00 00 00 00 00 04 00 00 00 04 00 00 00 00 00 00 00 00 00 00 00 00 00 05 00 00 00 05 00 00 00 00 00 00 00 00 00 00 00 00 00 06 00 00 00 06 00 00 00 00 00 00 00 00 00 00 00 00 00 07 00 00 00 07 00 00 00 00 00 00 00 00 00 00 00 00 00 08 00 00 00 08 00 00 00 00 00 00 00 00 00 00 00 00 00 09 00 00 00 09 00 00 00 00 00 00 00 00 00 00 00 00 00 0A 00 00 00 0A 00 00 00 00 00 00 00 00 00 00 00 00 00 0B 00 00 00 0B 00 00 00 00 00 00 00 00 00 00 00 00 00 0C 00 00 00 0C 00 00 00 00 00 00 00 00 00 00 00 00 00 0D 00 00 00 0D 00 00 00 00 00 00 00 00 00 00 00 00 00 0E 00 00 00 0E 00 00 00 00 00 00 00 00 00 00 00 00 00 0F 00 00 00 0F 00 00 00 00 00 00 00 00 00 00 00 00 00 10 00 00 00 10 00 00 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 11 00 00 00 00 00 00 00 00 00 00 00 00 00 12 00 00 00 12 00 00 00 00 00 00 00 00 00 00");
            player.Session_Send(write, 1409);

            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "INSERT INTO characters (  Login,  CharType,  Promotion,  Exp,  Level, Win,  Lose,  PetID) VALUES  (    '{0}',    '{1}',  '{2}',    '{3}',    '{4}',    '{5}',    '{6}', '0'  )", player.Account.Login, chartype, promotion, exp, level, win, lose, 0, 0);

            Array.Resize(ref player.Characters.MyCharacters, player.Characters.MyCharacters.Length + 1);

            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].CharType = chartype;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Exp = exp;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Level = level;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Promotion = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Win = win;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Lose = lose;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Equips = new List<Equip>();
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Skills = new List<Skill>();
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].CoordiEquips = new List<Coordi>();

            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet = new PetInfo[1];
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_dwUID = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_dwID = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_strName = "";
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_mapInitExp = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_dwEXP = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_iLevel = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_cPromotion = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_nHatchingID = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_iInitSatiation = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].m_iSatiation = 0;
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].Slot1 = new List<PetAttacks>();
            player.Characters.MyCharacters[player.Characters.MyCharacters.Length - 1].Pet[0].Slot2 = new List<PetAttacks>();
        }

        public void FullLookInfo(Session player)
        {
            WriteBuffer Wb = new WriteBuffer();
            int charsCount = 0;
            for (int i = 0; i < player.Characters.MyCharacters.Length; i++)
            {
                if (player.Characters.MyCharacters[i].CoordiEquips.Count > 0)
                    charsCount++;
            }
            Wb.Int(charsCount);
            for (int i = 0; i < player.Characters.MyCharacters.Length; i++)
            {
                if (player.Characters.MyCharacters[i].CoordiEquips.Count > 0)
                {
                    Wb.Byte((byte)player.Characters.MyCharacters[i].CharType);
                    Wb.HexArray("00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00");
                    Wb.Int(player.Characters.MyCharacters[i].CoordiEquips.Count);
                    for (int j = 0; j < player.Characters.MyCharacters[i].CoordiEquips.Count; j++)
                    {
                        Wb.Int(0);
                        Wb.UInt(player.Characters.MyCharacters[i].CoordiEquips[j].ItemUID);
                    }
                }
            }
            Wb.HexArray("00 05 7E 2C 00 00 01 90");
            player.Session_Send(Wb, 861);
            player.Session_Send(Wb, 862);
            player.Session_Send(Wb, 864);


            WriteBuffer Write = new WriteBuffer();

            Write.Int(player.Account.AccountID);
            Write.Int(player.Characters.MyCharacters.Length);
            for (int i = 0; i < player.Characters.MyCharacters.Length; i++)
            {
                Write.Byte((byte)player.Characters.MyCharacters[i].CharType);
                Write.Int(player.Characters.MyCharacters[i].CoordiEquips.Count);
                for (int j = 0; j < player.Characters.MyCharacters[i].CoordiEquips.Count; j++)
                {
                    Write.UInt(player.Characters.MyCharacters[i].CoordiEquips[j].ItemID);
                    Write.Int(1);
                    Write.UInt(player.Characters.MyCharacters[i].CoordiEquips[j].ItemUID);
                    Write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                }
            }
            player.Session_Send(Write, 861);
            player.Session_Send(Write, 862);
            player.Session_Send(Write, 864);
        }

    }
}
