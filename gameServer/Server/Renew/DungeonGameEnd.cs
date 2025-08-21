using Common;
using libcomservice.Data;
using libcomservice.Game;
using libcomservice.Request.GameMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.Renew
{
    public class DungeonGameEnd
    {
        public void EndGame(Session player, ReadBuffer RB)
        {
            //System.IO.StreamWriter sw = new System.IO.StreamWriter("END_GAME.txt");
            //sw.Write(BitConverter.ToString(RB.GetBuffer()).Replace("-"," "));
            //sw.Close();

            if (player.Account.CurrentRoom.MatchMode == 2)
            {
                int StageID = 0;
                StageID = player.Account.CurrentRoom.GameMode;

                if (StageID != 7)
                {
                    Querys.VerifyGameClear(player, StageID, 1, 1, 1);

                    if (StageID == 18)
                    {
                        StageID = 39;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 39)
                    {
                        StageID = 40;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if(StageID == 41)
                    {
                        StageID = 43;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 46)
                    {
                        StageID = 19;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 27)
                    {
                        StageID = 30;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 30)
                    {
                        StageID = 36;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 36)
                    {
                        StageID = 42;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 42)
                    {
                        StageID = 47;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 50)
                    {
                        StageID = 55;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 57)
                    {
                        StageID = 59;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 59)
                    {
                        StageID = 78;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 80)
                    {
                        StageID = 58;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 58)
                    {
                        StageID = 60;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 61)
                    {
                        StageID = 64;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 64)
                    {
                        StageID = 73;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }
                    else if (StageID == 74)
                    {
                        StageID = 81;
                        Querys.VerifyGameClear(player, StageID, 1, 1, 1);
                    }

                    //Log.Write("Current Stage:{0}", player.Account.CurrentRoom.GameMode);
                    //Log.Write("Unlock Stage:{0}", StageID);
                }
            }

            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                    player.PlayerRequest.ServerTime(player.Account.CurrentRoom.Slots[i].Player);
            }

            WriteBuffer WB = new WriteBuffer();
            WB.Int(player.Account.CurrentRoom.FindLeader().Account.AccountID);
            WB.Int(player.Account.CurrentRoom.PlayersInRoom());
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == false)
                    continue;
                
                int CurrentCharacter = player.Account.CurrentRoom.Slots[i].Player.Characters.PositionCharacter(player.Account.CurrentRoom.Slots[i].Player.Account.CurrentCharacter);
                WB.UNIString(player.Account.CurrentRoom.Slots[i].Player.Account.Login);
                WB.Int(player.Account.CurrentRoom.Slots[i].Player.Account.AccountID);
                WB.Int(player.Account.CurrentRoom.Slots[i].Player.Account.GamePoints); // 00 00 20 67
                WB.Int(150); // m_iContPoint
                WB.Int(0); // 00 00 00 00
                WB.Int(4); // 00 00 00 04
                WB.Int(0); // 00 00 00 00
                WB.HexArray("00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 03 00 00 00 00 00 00 00 04 00 00 00 00 00 00 00 00 00 00 00 00");
                WB.Int(1);
                WB.Byte(player.Account.CurrentRoom.Slots[i].Player.Account.CurrentCharacter);
                WB.Int(player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].Win);
                WB.Int(1);
                WB.Byte(player.Account.CurrentRoom.Slots[i].Player.Account.CurrentCharacter);
                WB.Int(player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].Lose);
                WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00");                
                WB.Int(0);//00 00 00 01 00 01 18 8C 00 00 00 01 2C DD 78 9F 00 00 00 01 00 00 00 01 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00
                WB.HexArray("00 00 00 00");
                Serializables.Write_StagesInfo(WB, player);
                WB.Byte(0);
                WB.Int(0);//m_nScore
                WB.Int(1);
                WB.Byte((byte)player.Account.CurrentRoom.Slots[i].Player.Account.CurrentCharacter);
                WB.Byte((byte)player.Account.CurrentRoom.Slots[i].Player.Account.CurrentCharacter);
                WB.Long(player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].Exp);
                WB.Long(player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].Exp);                
                WB.Int(player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].Level);
                WB.Int(0);
                WB.Int(160);
                WB.Int(255);//00 00 00 00 //MaxSP 
                WB.Int(160);
                WB.HexArray("00 00 00 00 00 00 00 03 00 00 00 00 00 00 00 00 00 00 00 02 3F A0 00 00 00 00 00 03 00 00 00 00 00 00 00 03 00 00 00 00 00 00 00 00 00 00 00 02 3F A0 00 00 00 00 00 03 00 00 00 00 00 00 00 14 00 00 00 00 00 00 00 19 00 00 00 00 00 00 00 00 00 00 01 2C 00 00 00 00 00 00 00 00 00");

                Serializables.Write_Quests(player, WB);

                WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 84 00 00 78 6E 00 00 00 01 00 00 00 01 00 00 00 14 00 00 00 00 00 00 00 01 00 00 00 14 00 00 00 00 00 00 78 78 00 00 00 01 00 00 00 01 00 00 00 15 00 00 00 00 00 00 00 01 00 00 00 15 00 00 00 00 00 00 78 82 00 00 00 01 00 00 00 01 00 00 00 16 00 00 00 00 00 00 00 01 00 00 00 16 00 00 00 00 00 00 78 8C 00 00 00 01 00 00 00 01 00 00 00 17 00 00 00 00 00 00 00 01 00 00 00 17 00 00 00 00 00 00 78 96 00 00 00 01 00 00 00 01 00 00 00 18 00 00 00 00 00 00 00 01 00 00 00 18 00 00 00 00 00 00 78 A0 00 00 00 01 00 00 00 01 00 00 00 19 00 00 00 00 00 00 00 01 00 00 00 19 00 00 00 00 00 00 78 AA 00 00 00 01 00 00 00 01 00 00 00 1A 00 00 00 00 00 00 00 01 00 00 00 1A 00 00 00 00 00 00 78 B4 00 00 00 01 00 00 00 01 00 00 00 1B 00 00 00 00 00 00 00 01 00 00 00 1B 00 00 00 00 00 00 78 BE 00 00 00 01 00 00 00 01 00 00 00 1C 00 00 00 00 00 00 00 01 00 00 00 1C 00 00 00 00 00 00 78 C8 00 00 00 01 00 00 00 01 00 00 00 1D 00 00 00 00 00 00 00 01 00 00 00 1D 00 00 00 00 00 00 78 D2 00 00 00 01 00 00 00 01 00 00 00 1E 00 00 00 00 00 00 00 01 00 00 00 1E 00 00 00 00 00 00 78 DC 00 00 00 01 00 00 00 01 00 00 00 1F 00 00 00 00 00 00 00 01 00 00 00 1F 00 00 00 00 00 00 78 E6 00 00 00 01 00 00 00 01 00 00 00 20 00 00 00 00 00 00 00 01 00 00 00 20 00 00 00 00 00 00 78 F0 00 00 00 01 00 00 00 01 00 00 00 21 00 00 00 00 00 00 00 01 00 00 00 21 00 00 00 00 00 00 78 FA 00 00 00 01 00 00 00 01 00 00 00 22 00 00 00 00 00 00 00 01 00 00 00 22 00 00 00 00 00 00 79 04 00 00 00 01 00 00 00 01 00 00 00 23 00 00 00 00 00 00 00 01 00 00 00 23 00 00 00 00 00 00 79 0E 00 00 00 01 00 00 00 01 00 00 00 24 00 00 00 00 00 00 00 01 00 00 00 24 00 00 00 00 00 00 79 18 00 00 00 01 00 00 00 01 00 00 00 25 00 00 00 00 00 00 00 01 00 00 00 25 00 00 00 00 00 00 79 22 00 00 00 01 00 00 00 01 00 00 00 26 00 00 00 00 00 00 00 01 00 00 00 26 00 00 00 00 00 00 79 2C 00 00 00 01 00 00 00 01 00 00 00 28 00 00 00 00 00 00 00 01 00 00 00 28 00 00 00 00 00 00 79 36 00 00 00 01 00 00 00 01 00 00 00 2A 00 00 00 00 00 00 00 01 00 00 00 2A 00 00 00 00 00 00 79 40 00 00 00 01 00 00 00 01 00 00 00 2C 00 00 00 00 00 00 00 01 00 00 00 2C 00 00 00 00 00 00 79 4A 00 00 00 01 00 00 00 01 00 00 00 2E 00 00 00 00 00 00 00 01 00 00 00 2E 00 00 00 00 00 00 85 C0 00 00 00 01 00 00 00 01 00 00 00 30 00 00 00 00 00 00 00 01 00 00 00 30 00 00 00 00 00 00 85 CA 00 00 00 01 00 00 00 01 00 00 00 32 00 00 00 00 00 00 00 01 00 00 00 32 00 00 00 00 00 00 85 D4 00 00 00 01 00 00 00 01 00 00 00 42 00 00 00 00 00 00 00 01 00 00 00 42 00 00 00 00 00 00 85 DE 00 00 00 01 00 00 00 01 00 00 00 44 00 00 00 00 00 00 00 01 00 00 00 44 00 00 00 00 00 00 85 E8 00 00 00 01 00 00 00 01 00 00 00 46 00 00 00 00 00 00 00 01 00 00 00 46 00 00 00 00 00 00 85 F2 00 00 00 01 00 00 00 01 00 00 00 48 00 00 00 00 00 00 00 01 00 00 00 48 00 00 00 00 00 00 85 FC 00 00 00 01 00 00 00 01 00 00 00 4A 00 00 00 00 00 00 00 01 00 00 00 4A 00 00 00 00 00 00 86 06 00 00 00 01 00 00 00 01 00 00 00 4C 00 00 00 00 00 00 00 01 00 00 00 4C 00 00 00 00 00 00 86 10 00 00 00 01 00 00 00 01 00 00 00 50 00 00 00 00 00 00 00 01 00 00 00 50 00 00 00 00 00 00 86 1A 00 00 00 01 00 00 00 01 00 00 00 52 00 00 00 00 00 00 00 01 00 00 00 52 00 00 00 00 00 00 86 24 00 00 00 01 00 00 00 01 00 00 00 56 00 00 00 00 00 00 00 01 00 00 00 56 00 00 00 00 00 01 45 8C 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 01 45 96 00 00 00 01 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 01 45 A0 00 00 00 01 00 00 00 01 00 00 00 02 00 00 00 00 00 00 00 01 00 00 00 02 00 00 00 00 00 01 45 AA 00 00 00 01 00 00 00 01 00 00 00 03 00 00 00 00 00 00 00 01 00 00 00 03 00 00 00 00 00 01 45 B4 00 00 00 01 00 00 00 01 00 00 00 04 00 00 00 00 00 00 00 01 00 00 00 04 00 00 00 00 00 01 45 BE 00 00 00 01 00 00 00 01 00 00 00 05 00 00 00 00 00 00 00 01 00 00 00 05 00 00 00 00 00 01 45 C8 00 00 00 01 00 00 00 01 00 00 00 06 00 00 00 00 00 00 00 01 00 00 00 06 00 00 00 00 00 01 45 D2 00 00 00 01 00 00 00 01 00 00 00 07 00 00 00 00 00 00 00 01 00 00 00 07 00 00 00 00 00 01 45 DC 00 00 00 01 00 00 00 01 00 00 00 08 00 00 00 00 00 00 00 01 00 00 00 08 00 00 00 00 00 01 45 E6 00 00 00 01 00 00 00 01 00 00 00 09 00 00 00 00 00 00 00 01 00 00 00 09 00 00 00 00 00 01 45 F0 00 00 00 01 00 00 00 01 00 00 00 0A 00 00 00 00 00 00 00 01 00 00 00 0A 00 00 00 00 00 01 45 FA 00 00 00 01 00 00 00 01 00 00 00 0B 00 00 00 00 00 00 00 01 00 00 00 0B 00 00 00 00 00 01 46 04 00 00 00 01 00 00 00 01 00 00 00 0C 00 00 00 00 00 00 00 01 00 00 00 0C 00 00 00 00 00 01 46 0E 00 00 00 01 00 00 00 01 00 00 00 0D 00 00 00 00 00 00 00 01 00 00 00 0D 00 00 00 00 00 01 46 18 00 00 00 01 00 00 00 01 00 00 00 0E 00 00 00 00 00 00 00 01 00 00 00 0E 00 00 00 00 00 01 46 22 00 00 00 01 00 00 00 01 00 00 00 0F 00 00 00 00 00 00 00 01 00 00 00 0F 00 00 00 00 00 01 46 2C 00 00 00 01 00 00 00 01 00 00 00 10 00 00 00 00 00 00 00 01 00 00 00 10 00 00 00 00 00 01 46 36 00 00 00 01 00 00 00 01 00 00 00 11 00 00 00 00 00 00 00 01 00 00 00 11 00 00 00 00 00 01 46 40 00 00 00 01 00 00 00 01 00 00 00 12 00 00 00 00 00 00 00 01 00 00 00 12 00 00 00 00 00 01 46 4A 00 00 00 01 00 00 00 01 00 00 00 13 00 00 00 00 00 00 00 01 00 00 00 13 00 00 00 00 00 01 9B 18 00 00 00 01 00 00 00 01 00 00 00 27 00 00 00 00 00 00 00 01 00 00 00 27 00 00 00 00 00 01 FF 40 00 00 00 01 00 00 00 01 00 00 00 29 00 00 00 00 00 00 00 01 00 00 00 29 00 00 00 00 00 01 FF 4A 00 00 00 01 00 00 00 01 00 00 00 2B 00 00 00 00 00 00 00 01 00 00 00 2B 00 00 00 00 00 02 1E 9E 00 00 00 01 00 00 00 01 00 00 00 2D 00 00 00 00 00 00 00 01 00 00 00 2D 00 00 00 00 00 02 29 A2 00 00 00 01 00 00 00 01 00 00 00 2F 00 00 00 00 00 00 00 01 00 00 00 2F 00 00 00 00 00 02 41 08 00 00 00 01 00 00 00 01 00 00 00 31 00 00 00 00 00 00 00 01 00 00 00 31 00 00 00 00 00 02 CA 56 00 00 00 01 00 00 00 01 00 00 00 33 00 00 00 00 00 00 00 01 00 00 00 33 00 00 00 00 00 02 CA 60 00 00 00 01 00 00 00 01 00 00 00 34 00 00 00 00 00 00 00 01 00 00 00 34 00 00 00 00 00 02 CA 6A 00 00 00 01 00 00 00 01 00 00 00 35 00 00 00 00 00 00 00 01 00 00 00 35 00 00 00 00 00 02 CA 74 00 00 00 01 00 00 00 01 00 00 00 36 00 00 00 00 00 00 00 01 00 00 00 36 00 00 00 00 00 02 D1 2C 00 00 00 01 00 00 00 01 00 00 00 37 00 00 00 00 00 00 00 01 00 00 00 37 00 00 00 00 00 02 D1 36 00 00 00 01 00 00 00 01 00 00 00 38 00 00 00 00 00 00 00 01 00 00 00 38 00 00 00 00 00 02 D1 40 00 00 00 01 00 00 00 01 00 00 00 39 00 00 00 00 00 00 00 01 00 00 00 39 00 00 00 00 00 02 D1 4A 00 00 00 01 00 00 00 01 00 00 00 3A 00 00 00 00 00 00 00 01 00 00 00 3A 00 00 00 00 00 02 E0 54 00 00 00 01 00 00 00 01 00 00 00 3B 00 00 00 00 00 00 00 01 00 00 00 3B 00 00 00 00 00 02 E0 5E 00 00 00 01 00 00 00 01 00 00 00 3C 00 00 00 00 00 00 00 01 00 00 00 3C 00 00 00 00 00 02 E0 68 00 00 00 01 00 00 00 01 00 00 00 3D 00 00 00 00 00 00 00 01 00 00 00 3D 00 00 00 00 00 02 E0 72 00 00 00 01 00 00 00 01 00 00 00 3E 00 00 00 00 00 00 00 01 00 00 00 3E 00 00 00 00 00 02 E0 7C 00 00 00 01 00 00 00 01 00 00 00 3F 00 00 00 00 00 00 00 01 00 00 00 3F 00 00 00 00 00 02 E0 86 00 00 00 01 00 00 00 01 00 00 00 40 00 00 00 00 00 00 00 01 00 00 00 40 00 00 00 00 00 03 4A 76 00 00 00 01 00 00 00 01 00 00 00 41 00 00 00 00 00 00 00 01 00 00 00 41 00 00 00 00 00 03 4A 80 00 00 00 01 00 00 00 01 00 00 00 43 00 00 00 00 00 00 00 01 00 00 00 43 00 00 00 00 00 03 4A 8A 00 00 00 01 00 00 00 01 00 00 00 45 00 00 00 00 00 00 00 01 00 00 00 45 00 00 00 00 00 03 4A 94 00 00 00 01 00 00 00 01 00 00 00 47 00 00 00 00 00 00 00 01 00 00 00 47 00 00 00 00 00 04 89 86 00 00 00 01 00 00 00 01 00 00 00 49 00 00 00 00 00 00 00 01 00 00 00 49 00 00 00 00 00 04 89 90 00 00 00 01 00 00 00 01 00 00 00 4B 00 00 00 00 00 00 00 01 00 00 00 4B 00 00 00 00 00 05 0F 6E 00 00 00 01 00 00 00 01 00 00 00 4D 00 00 00 00 00 00 00 01 00 00 00 4D 00 00 00 00 00 05 0F 78 00 00 00 01 00 00 00 01 00 00 00 4E 00 00 00 00 00 00 00 01 00 00 00 4E 00 00 00 00 00 05 9A 42 00 00 00 01 00 00 00 01 00 00 00 4F 00 00 00 00 00 00 00 01 00 00 00 4F 00 00 00 00 00 06 E2 3A 00 00 00 01 00 00 00 01 00 00 00 51 00 00 00 00 00 00 00 01 00 00 00 51 00 00 00 00 00 08 33 1A 00 00 00 01 00 00 00 01 00 00 00 53 00 00 00 00 00 00 00 01 00 00 00 53 00 00 00 00 00 08 33 24 00 00 00 01 00 00 00 01 00 00 00 54 00 00 00 00 00 00 00 01 00 00 00 54 00 00 00 00 00 09 54 66 00 00 00 01 00 00 00 01 00 00 00 55 00 00 00 00 00 00 00 01 00 00 00 55 00 00 00 00 00 0A 1E 28 00 00 00 01 00 00 00 01 00 00 00 5F 00 00 00 00 00 00 00 01 00 00 00 5F 00 00 00 00 00 0A 1E 32 00 00 00 01 00 00 00 01 00 00 00 60 00 00 00 00 00 00 00 01 00 00 00 60 00 00 00 00 00 0C 55 08 00 00 00 01 00 00 00 01 00 00 00 61 00 00 00 00 00 00 00 01 00 00 00 61 00 00 00 00 00 0C 55 12 00 00 00 01 00 00 00 01 00 00 00 62 00 00 00 00 00 00 00 01 00 00 00 62 00 00 00 00 00 0D 72 94 00 00 00 01 00 00 00 01 00 00 00 63 00 00 00 00 00 00 00 01 00 00 00 63 00 00 00 00 00 0D 72 9E 00 00 00 01 00 00 00 01 00 00 00 64 00 00 00 00 00 00 00 01 00 00 00 64 00 00 00 00 00 0E E9 E4 00 00 00 01 00 00 00 01 00 00 00 65 00 00 00 00 00 00 00 01 00 00 00 65 00 00 00 00 00 0E E9 EE 00 00 00 01 00 00 00 01 00 00 00 66 00 00 00 00 00 00 00 01 00 00 00 66 00 00 00 00 00 0E E9 F8 00 00 00 01 00 00 00 01 00 00 00 67 00 00 00 00 00 00 00 01 00 00 00 67 00 00 00 00 00 0E EA 02 00 00 00 01 00 00 00 01 00 00 00 68 00 00 00 00 00 00 00 01 00 00 00 68 00 00 00 00 00 0E EA 0C 00 00 00 01 00 00 00 01 00 00 00 6B 00 00 00 00 00 00 00 01 00 00 00 6B 00 00 00 00 00 0E EA 16 00 00 00 01 00 00 00 01 00 00 00 6B 00 00 00 00 00 00 00 01 00 00 00 6B 00 00 00 00 00 0F 85 98 00 00 00 01 00 00 00 01 00 00 00 69 00 00 00 00 00 00 00 01 00 00 00 69 00 00 00 00 00 0F 85 A2 00 00 00 01 00 00 00 01 00 00 00 6A 00 00 00 00 00 00 00 01 00 00 00 6A 00 00 00 00 00 10 49 60 00 00 00 01 00 00 00 01 00 00 00 6C 00 00 00 00 00 00 00 01 00 00 00 6C 00 00 00 00 00 10 49 6A 00 00 00 01 00 00 00 01 00 00 00 6D 00 00 00 00 00 00 00 01 00 00 00 6D 00 00 00 00 00 10 6A 3A 00 00 00 01 00 00 00 01 00 00 00 6E 00 00 00 00 00 00 00 01 00 00 00 6E 00 00 00 00 00 10 6A 44 00 00 00 01 00 00 00 01 00 00 00 6F 00 00 00 00 00 00 00 01 00 00 00 6F 00 00 00 00 00 10 A5 18 00 00 00 01 00 00 00 01 00 00 00 70 00 00 00 00 00 00 00 01 00 00 00 70 00 00 00 00 00 10 A5 22 00 00 00 01 00 00 00 01 00 00 00 71 00 00 00 00 00 00 00 01 00 00 00 71 00 00 00 00 00 10 E6 E0 00 00 00 01 00 00 00 01 00 00 00 72 00 00 00 00 00 00 00 01 00 00 00 72 00 00 00 00 00 10 E6 EA 00 00 00 01 00 00 00 01 00 00 00 73 00 00 00 00 00 00 00 01 00 00 00 73 00 00 00 00 00 12 6A A6 00 00 00 01 00 00 00 01 00 00 00 74 00 00 00 00 00 00 00 01 00 00 00 74 00 00 00 00 00 12 6A B0 00 00 00 01 00 00 00 01 00 00 00 75 00 00 00 00 00 00 00 01 00 00 00 75 00 00 00 00 00 12 6A BA 00 00 00 01 00 00 00 01 00 00 00 76 00 00 00 00 00 00 00 01 00 00 00 76 00 00 00 00 00 12 6A C4 00 00 00 01 00 00 00 01 00 00 00 77 00 00 00 00 00 00 00 01 00 00 00 77 00 00 00 00 00 12 6A CE 00 00 00 01 00 00 00 01 00 00 00 78 00 00 00 00 00 00 00 01 00 00 00 78 00 00 00 00 00 12 6A D8 00 00 00 01 00 00 00 01 00 00 00 79 00 00 00 00 00 00 00 01 00 00 00 79 00 00 00 00 00 12 9F 26 00 00 00 01 00 00 00 01 00 00 00 7A 00 00 00 00 00 00 00 01 00 00 00 7A 00 00 00 00 00 12 9F 30 00 00 00 01 00 00 00 01 00 00 00 7B 00 00 00 00 00 00 00 01 00 00 00 7B 00 00 00 00 00 12 9F 3A 00 00 00 01 00 00 00 01 00 00 00 7C 00 00 00 00 00 00 00 01 00 00 00 7C 00 00 00 00 00 12 9F 44 00 00 00 01 00 00 00 01 00 00 00 7D 00 00 00 00 00 00 00 01 00 00 00 7D 00 00 00 00 00 12 9F 4E 00 00 00 01 00 00 00 01 00 00 00 7E 00 00 00 00 00 00 00 01 00 00 00 7E 00 00 00 00 00 13 8C 24 00 00 00 01 00 00 00 01 00 00 00 7F 00 00 00 00 00 00 00 01 00 00 00 7F 00 00 00 00 00 13 8C 2E 00 00 00 01 00 00 00 00 00 00 00 00 00 13 8C 38 00 00 00 01 00 00 00 01 00 00 00 80 00 00 00 00 00 00 00 01 00 00 00 80 00 00 00 00 00 13 8C 42 00 00 00 01 00 00 00 01 00 00 00 85 00 00 00 00 00 00 00 01 00 00 00 85 00 00 00 00 00 13 8C 4C 00 00 00 01 00 00 00 01 00 00 00 81 00 00 00 00 00 00 00 01 00 00 00 81 00 00 00 00 00 13 8C 56 00 00 00 01 00 00 00 01 00 00 00 86 00 00 00 00 00 00 00 01 00 00 00 86 00 00 00 00 00 13 8C 60 00 00 00 01 00 00 00 01 00 00 00 82 00 00 00 00 00 00 00 01 00 00 00 82 00 00 00 00 00 13 8C 6A 00 00 00 01 00 00 00 01 00 00 00 87 00 00 00 00 00 00 00 01 00 00 00 87 00 00 00 00 00 13 8C 74 00 00 00 01 00 00 00 01 00 00 00 83 00 00 00 00 00 00 00 01 00 00 00 83 00 00 00 00 00 13 8C 7E 00 00 00 01 00 00 00 01 00 00 00 88 00 00 00 00 00 00 00 01 00 00 00 88 00 00 00 00 00 13 8C 88 00 00 00 01 00 00 00 01 00 00 00 84 00 00 00 00 00 00 00 01 00 00 00 84 00 00 00 00 00 13 8C 92 00 00 00 01 00 00 00 01 00 00 00 89 00 00 00 00 00 00 00 01 00 00 00 89 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0F");

                WB.Int(1);
                WB.HexArray("00 00 00 00 00 00 00 00 14 00 00 00 00");
            }
            WB.HexArray("00 3E F2 00 00 00 00 56 00 06 02 D4 C0 18 05 00 00 00 00 00");//00 00 00 06 00 00 00 01 00 00 00 00 00 00 00 01 00 00 00 00 01 00 00 00 00");
            WB.Int(player.Account.CurrentRoom.MaxPlayers);
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    int CurrentCharacter = player.Account.CurrentRoom.Slots[i].Player.Characters.PositionCharacter(player.Account.CurrentRoom.Slots[i].Player.Account.CurrentCharacter);
                    WB.Byte((byte)player.Account.CurrentRoom.Slots[i].Win);
                    if (player.Account.CurrentRoom.MatchMode != 2)
                    {
                        if (player.Account.CurrentRoom.Slots[i].Win == 1)
                        {
                            player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].Win += 1;
                        }
                        else
                        {
                            player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].Lose += 1;
                        }
                        Querys.Execute_UpdateWinAndLose(player.Account.CurrentRoom.Slots[i].Player.Account.Login, player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].CharType, player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].Win, player.Account.CurrentRoom.Slots[i].Player.Characters.MyCharacters[CurrentCharacter].Lose);
                    }
                }
                else
                {
                    WB.Byte(0);
                }
            }
            if (player.Account.CurrentRoom.MaxPlayers == 4)
            {
                WB.Byte(0);
                WB.Byte(0);
            }
            WB.HexArray("00 00 00 00 00 01 00 00 00 00 01 00 00 00 00");

            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 895);
                    player.Account.CurrentRoom.Slots[i].Kills = 0;
                    player.Account.CurrentRoom.Slots[i].Deaths = 0;
                    player.Account.CurrentRoom.Slots[i].Win = 0;
                }
            }
            player.Account.CurrentRoom.Playing = false;
        }        
        
        private Boolean EventArenaShortItem()
        {
            Random random = new Random();
            int result = random.Next(15);
            if (result == 0)
                return true;
            if (result == 1)
                return true;
            if (result == 2)
                return true;
            if (result == 3)
                return false;
            if (result == 4)
                return false;
            if (result == 5)
                return true;
            if (result == 6)
                return false;
            if (result == 7)
                return false;
            if (result == 8)
                return true;
            if (result == 9)
                return false;
            if (result == 10)
                return true;
            if (result == 11)
                return false;
            if (result == 12)
                return true;
            if (result == 13)
                return false;
            if (result == 14)
                return true;
            if (result == 15)
                return false;
            return true;
        }

        private void ResultGame(Session player, bool isteam)
        {
            if (isteam == false)
            {
                for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
                {
                    if (player.Account.CurrentRoom.Slots[i].Active == false)
                        continue;

                    if (player.Account.CurrentRoom.Slots[i].Deaths == 3)
                    {
                        player.Account.CurrentRoom.Slots[i].isKilled = 1;
                        player.Account.CurrentRoom.Slots[i].Win = 0;
                    }
                    else if (player.Account.CurrentRoom.Slots[i].Deaths == 5)
                    {
                        player.Account.CurrentRoom.Slots[i].isKilled = 1;
                        player.Account.CurrentRoom.Slots[i].Win = 0;
                    }

                    else
                    {
                        player.Account.CurrentRoom.Slots[i].Win = 1;
                    }
                }
            }
            else
            {
                for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
                {
                    if (player.Account.CurrentRoom.Slots[i].Active == false)
                        continue;

                    if (player.Account.CurrentRoom.Slots[i].Deaths == 3)
                    {
                        player.Account.CurrentRoom.Slots[i].isKilled = 1;
                        player.Account.CurrentRoom.Slots[i].Win = 0;
                    }
                    else if (player.Account.CurrentRoom.Slots[i].Deaths == 5)
                    {
                        player.Account.CurrentRoom.Slots[i].isKilled = 1;
                        player.Account.CurrentRoom.Slots[i].Win = 0;
                    }

                    else
                    {
                        player.Account.CurrentRoom.Slots[i].Win = 1;
                    }
                }

                int playersKilledTeam1 = 0;
                int playersInTeam1 = 0;
                for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
                {
                    if (player.Account.CurrentRoom.Slots[i].Active == true && player.Account.CurrentRoom.Slots[i].Team == 0)
                    {
                        playersInTeam1 += 1;
                        if (player.Account.CurrentRoom.Slots[i].isKilled == 1)
                        {
                            playersKilledTeam1 += 1;
                        }
                    }
                }

                if (playersKilledTeam1 == playersInTeam1)
                {
                    for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
                    {
                        if (player.Account.CurrentRoom.Slots[i].Active == true && player.Account.CurrentRoom.Slots[i].Team == 0)
                        {
                            player.Account.CurrentRoom.Slots[i].Win = 0;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
                    {
                        if (player.Account.CurrentRoom.Slots[i].Active == true && player.Account.CurrentRoom.Slots[i].Team == 0)
                        {
                            player.Account.CurrentRoom.Slots[i].Win = 1;
                        }
                    }
                }

                int playersKilledTeam2 = 0;
                int playersInTeam2 = 0;
                for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
                {
                    if (player.Account.CurrentRoom.Slots[i].Active == true && player.Account.CurrentRoom.Slots[i].Team == 1)
                    {
                        playersInTeam2 += 1;
                        if (player.Account.CurrentRoom.Slots[i].isKilled == 1)
                        {
                            playersKilledTeam2 += 1;
                        }
                    }
                }

                if (playersKilledTeam2 == playersInTeam2)
                {
                    for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
                    {
                        if (player.Account.CurrentRoom.Slots[i].Active == true && player.Account.CurrentRoom.Slots[i].Team == 1)
                        {
                            player.Account.CurrentRoom.Slots[i].Win = 0;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
                    {
                        if (player.Account.CurrentRoom.Slots[i].Active == true && player.Account.CurrentRoom.Slots[i].Team == 1)
                        {
                            player.Account.CurrentRoom.Slots[i].Win = 1;
                        }
                    }
                }
            }
        }


    }
}
