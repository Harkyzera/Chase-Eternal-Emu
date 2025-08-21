using System;
using System.Collections.Generic;
using Common;

namespace libcomservice.Request.Events
{
    public struct Member
    {
        public int GuildId;
        public int PlayerID;
        public string Nick;
    }

    public struct GuildInfo
    {
        public int Id;
        public int Points;
        public string Name;
        public string Mark;
        public string Url;
        public string Descryption;
        public string Master;        
        public DateTime Created;
        public List<Member> Members;
    }

    public struct SquareInfo
    {
        public string ServerName;// = "Grand Chase SkelletonX";
        public string ServerIP;// = "127.0.0.1";
        public int MaxPlayers;// = 50;
        public List<Session> PlayersList;
    }

    public class square
    {
        public void ListSquares(Session PLAYER, ReadBuffer RB)
        {
            WriteBuffer Write = new WriteBuffer();
            Write.Int(GameServer.SquaresList.Count);
            for (int i = 0; i < GameServer.SquaresList.Count; i++)
            {
                Write.Int(i + 1);
                Write.UNIString(GameServer.SquaresList[i].ServerName);
                Write.Int(GameServer.SquaresList[i].MaxPlayers);
                Write.Int(GameServer.SquaresList[i].PlayersList.Count);
                Write.Int(0);
                Write.WriteIP(GameServer.SquaresList[i].ServerIP);
                Write.UShort(9700);
                Write.HexArray("00 00 00 00 00 00 00 00 00 00 00 01");
                Write.UNIString(GameServer.SquaresList[i].ServerIP);
            }
            PLAYER.Session_Send(Write, 320);
        }

        public void LeaveSquare(Session player, ReadBuffer reader)
        {
            LeaveSquareInform(player);
            GameServer.SquaresList[player.Account.SquareID].PlayersList.Remove(player);
            player.Account.SquareID = -1;

            WriteBuffer write = new WriteBuffer();
            write.Int(0);
            player.Session_Send(write, 329);            
        }

        private void LeaveSquareInform(Session player)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.UNIString(player.Account.Login);
            WB.Int(0);
            WB.Int(player.Account.AccountID);
            WB.Int(3);
            for (int i = 0; i < GameServer.SquaresList[player.Account.SquareID].PlayersList.Count; i++)
            {
                GameServer.SquaresList[player.Account.SquareID].PlayersList[i].Session_Send(WB, 326);
            }
        }

        public void UpdatePosition(Session player, ReadBuffer reader)
        {
            WriteBuffer write = new WriteBuffer();
            write.Int(GameServer.SquaresList[player.Account.SquareID].PlayersList.Count);
            for (int i = 0; i < GameServer.SquaresList[player.Account.SquareID].PlayersList.Count; i++)
            {
                write.Int(GameServer.SquaresList[player.Account.SquareID].PlayersList[i].Account.AccountID);
            }
            for (int i = 0; i < GameServer.SquaresList[player.Account.SquareID].PlayersList.Count; i++)
            {
                GameServer.SquaresList[player.Account.SquareID].PlayersList[i].Session_Send(write, 327);
            }
        }

        public void EnterSquare(Session player, ReadBuffer reader)
        {
            player.Account.CurrentCharacter = reader.Byte();
            int SquareId = (reader.Int()) - 1;
            GameServer.SquaresList[SquareId].PlayersList.Add(player);
            player.Account.SquareID = SquareId;

            WriteBuffer write = new WriteBuffer();
            write.Int(0);
            write.Int(GameServer.SquaresList[SquareId].PlayersList.Count);
            for (int i = 0; i < GameServer.SquaresList[SquareId].PlayersList.Count; i++ )
            {
                write.Int(1);
                write.Int(1);
                write.Int(GameServer.SquaresList[SquareId].PlayersList[i].GuildInfo.userGuild.guildidid);
                write.UNIString(GameServer.SquaresList[SquareId].PlayersList[i].GuildInfo.userGuild.guildimage);
                write.UNIString(GameServer.SquaresList[SquareId].PlayersList[i].GuildInfo.userGuild.guildname);
                write.Int(GameServer.SquaresList[SquareId].PlayersList[i].Account.AccountID);
                write.UNIString(GameServer.SquaresList[SquareId].PlayersList[i].Account.Nickname);
                write.Byte((byte)GameServer.SquaresList[SquareId].PlayersList[i].Account.CurrentCharacter);
                int CharacterPosition = GameServer.SquaresList[SquareId].PlayersList[i].Characters.PositionCharacter(GameServer.SquaresList[SquareId].PlayersList[i].Account.CurrentCharacter);
                write.Int(GameServer.SquaresList[SquareId].PlayersList[i].Characters.MyCharacters[CharacterPosition].Level);
                write.Int(GameServer.SquaresList[SquareId].PlayersList[i].Characters.MyCharacters[CharacterPosition].Equips.Count);
                for (int j = 0; j < GameServer.SquaresList[SquareId].PlayersList[i].Characters.MyCharacters[CharacterPosition].Equips.Count; j++)
                {
                    write.UInt(GameServer.SquaresList[SquareId].PlayersList[i].Characters.MyCharacters[CharacterPosition].Equips[j].ItemID);
                }
                write.HexArray("00 00 00 04 00 00 00 00 00 00 00 01 41 2F 33 33 3E 8A 3D 71 01 00 00 00 00 00 00 00 00 00 00 00 00 00 09 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 E5 6A 00 00 E5 88 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
            }
            write.WriteIP(GameServer.SquaresList[SquareId].ServerIP);
            write.UShort(9700);
            write.HexArray("00 00 00 00 00 00 00 01 41 2F 33 33 3E 8A 3D 71");

            player.Session_Send(write, 322);
            MinigameInfo(player);
        }

        public void MinigameInfo(Session player)
        {
            WriteBuffer write = new WriteBuffer();
            write.HexArray("00 00 00 02 72 3A 40 00 FF FF FF FF");
            write.Int(player.Account.AccountID);
            write.HexArray("00 00 00 00 00 00 00 01 00 97 00 00 00 00 00 00 00 00 B0 1D 82 00 72 3A 40 00 FF FF FF FF 00 08 19 C6 00 00 00 00 00 00 00 01 01 97 00 00 00 00 00 00 00 00 B0 1D 82 01");
            player.Session_Send(write, 412);
        }

        public void LoadComplete(Session player,ReadBuffer reader)
        {
            WriteBuffer write = new WriteBuffer();
            write.HexArray("00 00 00 00 00 00 00 01");
            write.Int(1);
            write.Int(1);
            write.Int(player.GuildInfo.userGuild.guildidid);
            write.UNIString(player.GuildInfo.userGuild.guildimage);
            write.UNIString(player.GuildInfo.userGuild.guildname);
            write.Int(player.Account.AccountID);
            write.UNIString(player.Account.Nickname);
            write.Byte((byte)player.Account.CurrentCharacter);
            int CharacterPosition = player.Characters.PositionCharacter(player.Account.CurrentCharacter);
            write.Int(player.Characters.MyCharacters[CharacterPosition].Level);
            write.Int(player.Characters.MyCharacters[CharacterPosition].Equips.Count);
            for (int j = 0; j < player.Characters.MyCharacters[CharacterPosition].Equips.Count; j++)
            {
                write.UInt(player.Characters.MyCharacters[CharacterPosition].Equips[j].ItemID);
            }
            for (int i = 0; i < GameServer.SquaresList[player.Account.SquareID].PlayersList.Count; i++)
            {
                GameServer.SquaresList[player.Account.SquareID].PlayersList[i].Session_Send(write, 324);
            }
            NewUserIntSquare(player);
        }

        public void NewUserIntSquare(Session player)
        {
            WriteBuffer write = new WriteBuffer();
            write.Int(1);
            write.Int(1);            
            write.Int(player.GuildInfo.userGuild.guildidid);
            write.UNIString(player.GuildInfo.userGuild.guildimage);
            write.UNIString(player.GuildInfo.userGuild.guildname);            
            write.Int(player.Account.AccountID);
            write.UNIString(player.Account.Nickname);
            write.Byte((byte)player.Account.CurrentCharacter);
            int CharacterPosition = player.Characters.PositionCharacter(player.Account.CurrentCharacter);
            write.Int(player.Characters.MyCharacters[CharacterPosition].Level);
            write.Int(player.Characters.MyCharacters[CharacterPosition].Equips.Count);
            for (int j = 0; j < player.Characters.MyCharacters[CharacterPosition].Equips.Count; j++)
            {
                write.UInt(player.Characters.MyCharacters[CharacterPosition].Equips[j].ItemID);
            }
            write.HexArray("00 00 00 04 00 00 00 00 00 00 00 01 41 2F 33 33 3E 8A 3D 71 01 00 00 00 00 00 00 00 00 00 00 00 00 00 09 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 E5 6A 00 00 E5 88 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
            for (int i = 0; i < GameServer.SquaresList[player.Account.SquareID].PlayersList.Count; i++)
            {
                GameServer.SquaresList[player.Account.SquareID].PlayersList[i].Session_Send(write, 325);
            }
        }

        public void ListGuilds(Session player, ReadBuffer reader)
        {
            WriteBuffer write = new WriteBuffer();            
            write.Int(GameServer.GuildList.Count);
            for (int i = 0; i < GameServer.GuildList.Count; i++)
            {
                write.Int(GameServer.GuildList[i].Id);
                write.UNIString(GameServer.GuildList[i].Name);
                write.Byte(1);
                write.Int(GameServer.GuildList.Count - i);
                write.UNIString(GameServer.GuildList[i].Mark);
                write.UNIString(GameServer.GuildList[i].Descryption);
                write.Byte(2);
                write.UShort((ushort)GameServer.GuildList[i].Created.Year);
                write.Byte((byte)GameServer.GuildList[i].Created.Month);
                write.Byte((byte)GameServer.GuildList[i].Created.Day);
                write.Byte(0);
                write.UNIString(GameServer.GuildList[i].Master);
                write.Long(0);
                write.Int(GameServer.GuildList[i].Points);
                write.Int(GameServer.GuildList[i].Members.Count);
                write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 03 00 00 03 E8");
            }
            player.Session_Send(ZLibManager.HalfCompress(write.GetBuffer()), 688);
        }

    }
}