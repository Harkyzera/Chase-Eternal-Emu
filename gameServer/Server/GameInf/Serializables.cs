using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.Game
{
    internal static class Serializables
    {
        internal static void Write_Verify_Characters(Session PLAYER, WriteBuffer WB)
        {
            WB.Int(PLAYER.Characters.MyCharacters.Length);
            for (int i = 0; i < PLAYER.Characters.MyCharacters.Length; i++)
            {
            WB.Byte((byte)PLAYER.Characters.MyCharacters[i].CharType);
                WB.Byte((byte)PLAYER.Characters.MyCharacters[i].CharType);
                WB.Int(0);
                WB.Byte((byte)PLAYER.Characters.MyCharacters[i].Promotion);
                WB.Byte((byte)PLAYER.Characters.MyCharacters[i].Promotion);
                WB.Long(PLAYER.Characters.MyCharacters[i].Exp);
                WB.Int(PLAYER.Characters.MyCharacters[i].Win);
                WB.Int(PLAYER.Characters.MyCharacters[i].Lose);
                WB.Int(PLAYER.Characters.MyCharacters[i].Win);
                WB.Int(PLAYER.Characters.MyCharacters[i].Lose);
                WB.Long(PLAYER.Characters.MyCharacters[i].Exp);
                WB.Int(PLAYER.Characters.MyCharacters[i].Level);
                WB.Int(PLAYER.Characters.MyCharacters[i].Equips.Count);
                for (int j = 0; j < PLAYER.Characters.MyCharacters[i].Equips.Count; j++)
                {
                    for (int k = 0; k < PLAYER.Inventory.InventoryList.Count; k++)
                    {
                        if (PLAYER.Inventory.InventoryList[k].ItemUID == PLAYER.Characters.MyCharacters[i].Equips[j].ItemUID)
                        {
                            WB.UInt(PLAYER.Inventory.InventoryList[k].ItemID);
                            WB.Int(1);
                            WB.UInt(PLAYER.Inventory.InventoryList[k].ItemUID);
                            WB.Byte(PLAYER.Inventory.InventoryList[k].StrongLevel);
                            WB.Byte(PLAYER.Inventory.InventoryList[k].Grade);
                            WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                            break;
                        }
                    }
                }
                if (PLAYER.Characters.MyCharacters[i].Pet[0].m_dwUID > 0)
                    WB.Int(1);
                else
                    WB.Int(0);
                WB.Int(PLAYER.Characters.MyCharacters[i].Pet[0].m_dwUID);                
                WB.Int(255);//SP LEFT
                WB.HexArray("00 00 00 A0 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 64 00 00 00 00 00 00 00 64");
                if (PLAYER.Characters.MyCharacters[i].SecondWeapon > 0)
                {
                    sItem currentItem = PLAYER.Inventory.GetCurrentItem(PLAYER.Characters.MyCharacters[i].SecondWeapon);
                    WB.UInt(currentItem.ItemID);
                    WB.Int(1);
                    WB.UInt(currentItem.ItemUID);
                    WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                }
                else
                {
                    WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                }
                WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 2C 00 00 01 2C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 07");
            }
        }

        internal static void Write_Characters(Session PLAYER, WriteBuffer WB)
        {
            WB.Int(PLAYER.Characters.MyCharacters.Length);
            for (int i = 0; i < PLAYER.Characters.MyCharacters.Length; i++)
            {
                WB.Byte((byte)PLAYER.Characters.MyCharacters[i].CharType);
                WB.Int(0);
                WB.Byte((byte)PLAYER.Characters.MyCharacters[i].Promotion);
                WB.Byte(0);
                WB.Long(PLAYER.Characters.MyCharacters[i].Exp);
                WB.Int(PLAYER.Characters.MyCharacters[i].Level);
                WB.Int(PLAYER.Characters.MyCharacters[i].Win);
                WB.Int(PLAYER.Characters.MyCharacters[i].Lose);
                WB.Int(PLAYER.Characters.MyCharacters[i].Equips.Count);
                for (int j = 0; j < PLAYER.Characters.MyCharacters[i].Equips.Count; j++)
                {
                    for (int k = 0; k < PLAYER.Inventory.InventoryList.Count; k++)
                    {
                        if (PLAYER.Inventory.InventoryList[k].ItemUID == PLAYER.Characters.MyCharacters[i].Equips[j].ItemUID)
                        {
                            WB.UInt(PLAYER.Inventory.InventoryList[k].ItemID);
                            WB.Int(1);
                            WB.UInt(PLAYER.Inventory.InventoryList[k].ItemUID);
                            WB.Byte(PLAYER.Inventory.InventoryList[k].StrongLevel);
                            WB.Byte(PLAYER.Inventory.InventoryList[k].Grade);
                            WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                            break;
                        }
                    }
                }
                WB.Int(PLAYER.Characters.MyCharacters[i].CoordiEquips.Count);
                for (int j = 0; j < PLAYER.Characters.MyCharacters[i].CoordiEquips.Count; j++)
                {
                    WB.UInt(PLAYER.Characters.MyCharacters[i].CoordiEquips[j].ItemID);
                    WB.Int(1);
                    WB.UInt(PLAYER.Characters.MyCharacters[i].CoordiEquips[j].ItemUID);
                    WB.HexArray("00 02 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00");
                }
                KPetInfo(WB, PLAYER, i);

                WB.HexArray("00 00 00 01 00");
                WB.Int(0);
                WB.Int(255);
                WB.Int(160);
                WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02");
                WB.Byte((byte)PLAYER.Characters.MyCharacters[i].CharType);
                WB.HexArray("FF");
                WB.Int(PLAYER.Characters.MyCharacters[i].Skills.Count);
                for (int j = 0; j < PLAYER.Characters.MyCharacters[i].Skills.Count; j++)
                {
                    WB.Int(PLAYER.Characters.MyCharacters[i].Skills[j].SkillID);
                }
                WB.Byte((byte)PLAYER.Characters.MyCharacters[i].CharType);
                WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 2C 00 00 00 00 01 2C 00 00 01 2C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 07");
            }
        }

        internal static void KPetInfo(WriteBuffer writer, Session right,int obj)
        {
            writer.Int(1);//Pet is New           
                        
            writer.Int(right.Characters.MyCharacters[obj].Pet[0].m_dwUID);
            writer.Int(right.Characters.MyCharacters[obj].Pet[0].m_dwID);
            writer.String(right.Characters.MyCharacters[obj].Pet[0].m_strName);            
            writer.Int(right.Characters.MyCharacters[obj].Pet[0].m_mapInitExp);
            for (byte y = 0; y < right.Characters.MyCharacters[obj].Pet[0].m_mapInitExp; y += 1)
            {
                writer.Byte(y);
                writer.Int(100);
            }            
            writer.UInt(right.Characters.MyCharacters[obj].Pet[0].m_dwEXP);
            writer.Int(right.Characters.MyCharacters[obj].Pet[0].m_iLevel);
            writer.Byte(right.Characters.MyCharacters[obj].Pet[0].m_cPromotion);
            writer.Int(right.Characters.MyCharacters[obj].Pet[0].m_nHatchingID);            
            writer.Int(right.Characters.MyCharacters[obj].Pet[0].m_iInitSatiation);
            writer.Int(right.Characters.MyCharacters[obj].Pet[0].m_iSatiation);
            writer.Int(right.Characters.MyCharacters[obj].Pet[0].Slot1.Count);//00 00 00 01            
            for (int y = 0; y < right.Characters.MyCharacters[obj].Pet[0].Slot1.Count; y += 1)
            {
                writer.Int(right.Characters.MyCharacters[obj].Pet[0].Slot1[y].AtkID);
                writer.Int(1);
                writer.UInt(right.Characters.MyCharacters[obj].Pet[0].Slot1[y].AtkUID);
                writer.Byte(0);
            }
            writer.Int(right.Characters.MyCharacters[obj].Pet[0].Slot2.Count);//00 00 00 01
            for (int y = 0; y < right.Characters.MyCharacters[obj].Pet[0].Slot2.Count; y += 1)
            {
                writer.Int(right.Characters.MyCharacters[obj].Pet[0].Slot2[y].AtkID);
                writer.Int(1);
                writer.UInt(right.Characters.MyCharacters[obj].Pet[0].Slot2[y].AtkUID);
                writer.Byte(0);
            }
            writer.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 FF");
            writer.Byte((byte)right.Characters.MyCharacters[obj].CharType);    
        }

        internal static void Write_StagesInfo(WriteBuffer writer, Session player)
        {
            int Position = 0;
            Position = writer.Position;            
            int StageNum = 0;
            writer.Int(78);
            writer.Int(7);
            writer.HexArray("00 00 00");
            writer.Byte(1);
            writer.Byte(1);
            writer.Byte(1);
            writer.HexArray("00 00 00 00 00 00");
            for (int i = 8; i <= 95; i++)
            {
                StageNum = 0;
                for (int j = 0; j < player.StagesCount.StageList.Count; j++)
                {
                    if (player.StagesCount.StageList[j].StageID == i)
                    {
                        if (player.StagesCount.StageList[j].StageID == 28) continue;
                        if ((player.StagesCount.StageList[j].StageID > 30) && (player.StagesCount.StageList[j].StageID < 36)) continue;
                        if ((player.StagesCount.StageList[j].StageID == 37) || (player.StagesCount.StageList[j].StageID == 38)) continue;
                        if ((player.StagesCount.StageList[j].StageID == 65) || (player.StagesCount.StageList[j].StageID == 66)) continue;
                        if (player.StagesCount.StageList[j].StageID == 77) continue;

                        writer.Int(player.StagesCount.StageList[j].StageID);
                        writer.HexArray("00 00 00");
                        writer.Byte(player.StagesCount.StageList[j].DificutyLv1);
                        writer.Byte(7);
                        writer.Byte(player.StagesCount.StageList[j].DificutyLv3);
                        writer.HexArray("00 00 00 00 00 00");
                        StageNum = 1;
                        break;
                    }
                }
                if (StageNum == 0)
                {
                    if (i == 28) continue;
                    if ((i > 30) && (i < 36)) continue;
                    if ((i == 37) || (i == 38)) continue;
                    if ((i == 65) || (i == 66)) continue;
                    if (i == 77) continue;

                    writer.Int(i);
                    writer.HexArray("00 00 00 00 00 00 00 00 00 00 00");
                }
            }
        }

        internal static void Write_Quests(Session player, WriteBuffer WB)
        {
            try
            {
                WB.Int(player.userQuests.missions.Length);
                for (int i = 0; i < player.userQuests.missions.Length; i++)
                {
                    WB.Int(player.userQuests.missions[i].MissionID);
                    WB.Int(1);
                    WB.Int(player.userQuests.missions[i].MissionUID);
                    WB.Int(player.userQuests.missions[i].Progress);
                    WB.HexArray("58 2A 8A 98 58 29 39 18 00 00 00 00");
                }
            }
            catch
            {
                WB.Int(0);
            }
        }

        internal static void SendForAllPlayers(WriteBuffer Write, short Opcode)
        {
            for (int i = 0; i < GameServer.List_Users.Count; i++)
            {
                GameServer.List_Users[i].Session_Send(Write, Opcode);
            }
            foreach (ushort RoomPosition in GameServer.List_Rooms.Keys)
            {
                for (int i = 0; i < GameServer.List_Rooms[RoomPosition].MaxPlayers; i++)
                {
                    if (GameServer.List_Rooms[RoomPosition].Slots[i].Active == true)
                    {
                        GameServer.List_Rooms[RoomPosition].Slots[i].Player.Session_Send(Write, Opcode);
                    }
                }
            }
        }
    }
}
