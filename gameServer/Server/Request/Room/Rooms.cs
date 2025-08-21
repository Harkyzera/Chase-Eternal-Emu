using Common;
using libcomservice.Game;
using System;

namespace libcomservice.REQUEST
{
    internal struct Slot
    {
        internal bool Active;
        internal bool Open;
        internal bool Leader;
        internal bool AFK;
        internal byte Status;
        internal int Kills;
        internal int Deaths;
        internal byte Win;
        internal Session Player;
        internal int LoadPlayer;
        internal int isKilled;
        internal int Team;
        internal int PositionSlot;
    }

    internal class Rooms
    {
        internal ushort Id;
        internal string Pass;
        internal string Name;
        internal int MatchMode;
        internal int GameMode;
        internal int Map;
        internal int ItemMode;
        internal bool RandomMap;
        internal int Difficulty = 0;
        internal int MonstersCount = 0;
        internal int BossID = 0;
        internal byte RoutingMethod = 1;
        internal int TotalKicks = 3;
        internal bool Playing;
        internal short MaxPlayers = 6;
        internal Slot[] Slots = new Slot[6];

        internal int OpenSlots()
        {
            Int32 islot = 0;
            for (Int32 a = 0; a < MaxPlayers; a++)
                if (Slots[a].Open == true)
                    islot++;
            return islot;
        }

        internal int PlayersInRoom()
        {
            Int32 players = 0;
            for (int i = 0; i < MaxPlayers; i++)
                if (Slots[i].Active == true)
                    players++;
            return players;
        }

        internal int GetSlotIndex(Session user)
        {
            for (Int32 i = 0; i < MaxPlayers; i++)
            {
                if (Slots[i].Player == user && Slots[i].Active == true)
                    return i;
            }
            return 0;
        }

        internal Session FindLeader()
        {
            for (int a = 0; a < MaxPlayers; a++)
            {
                if (Slots[a].Leader == true)
                    return Slots[a].Player;
            }
            return null;
        }

        internal void ChangeModes(int matchmode, bool randommap, int gamemode, int itemmode, int map, int difficulty)
        {            
            MatchMode = matchmode;
            RandomMap = randommap;
            GameMode = gamemode;
            ItemMode = itemmode;
            Map = map;
            Difficulty = difficulty;
        }

        internal void ChangeSlot(int position, bool active, Session player, bool leader, bool open, byte state, bool afk, int deaths = 0,int kills =0, byte win =0)
        {
            Slots[position].Open = open;
            Slots[position].AFK = afk;
            Slots[position].Win = win;
            Slots[position].Kills = kills;
            Slots[position].Status = state;
            Slots[position].Deaths = deaths;
            Slots[position].PositionSlot = position;
            Slots[position].Active = active;
            Slots[position].Player = player;
            Slots[position].Leader = leader;
        }

        internal int GetPositionPlayer(Session user)
        {
            for (int i = 0; i < MaxPlayers; i++)
            {
                if (Slots[i].Active == true && Slots[i].Player == user)
                    return i;
            }
            return 0;
        }

        internal int GetTeam(Session user)
        {
            for (int i = 0; i < MaxPlayers; i++)
            {
                if (Slots[i].Active == true && Slots[i].Player == user)
                    return i / (MaxPlayers / 2);
            }
            return 0;
        }

        internal int PVPChangeSlot(Rooms room, int Team)
        {
            int new_position = 0;

            if (Team == 0)

                for (int i = 0; i < 3; i++)
                {

                    if (room.Slots[i].Active == false && room.Slots[i].Open == true)
                    {
                        new_position = i;
                        return new_position;
                    }

                }

            else

                for (int i = 3; i < 6; i++)
                {

                    if (room.Slots[i].Active == false && room.Slots[i].Open == true)
                    {
                        new_position = i;
                        return new_position;
                    }
                }

            return 0;
        }

        public void EnterRoom(Session player, ReadBuffer reader)
        {
            byte Team1 = 0, Team2 = 0;
            int EmptyPos1 = -1, EmptyPos2 = -1;
            for (int i = 0; i < 3; i++)
            {
                if (Slots[i].Active == true)
                    Team1++;
                if (EmptyPos1 == -1 && Slots[i].Open == true)
                    EmptyPos1 = i;
            }
            for (int i = 3; i < 6; i++)
            {
                if (Slots[i].Active == true)
                    Team2++;
                if (EmptyPos2 == -1 && Slots[i].Open == true)
                    EmptyPos2 = i;
            }

            int pos = EmptyPos1;
            if (Team1 >= Team2)
                pos = EmptyPos2;

            Slots[pos].Active = true;
            Slots[pos].Player = player;
            Slots[pos].Open = false;
            Slots[pos].Deaths = 0;
            Slots[pos].Kills = 0;
            Slots[pos].Win = 0;
            Slots[pos].Leader = false;
            Slots[pos].AFK = false;

            player.Account.CurrentRoom = this;

            WriteBuffer Write = new WriteBuffer();
            Write.UNIString(player.Account.Login);
            Write.Int(player.Account.AccountID);
            Write.UNIString(player.Account.Nickname);
            Write.Int(pos);
            Write.Byte((byte)player.Account.CurrentCharacter);
            Write.HexArray("00 FF 00 FF 00 FF 00 00 00 00");
            Write.Byte((byte)(pos / 3));
            Write.HexArray("01 00 00 00 0D 00 00 00 00 10 F4 00 00 00 00 00 4E 00 00 00 07 00 00 00 00 00 00 00 00 00 00 00 00 00 00 08 00 00 00 00 00 00 00 00 00 00 00 00 00 00 09 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 10 00 00 00 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00 00 00 00 00 00 00 12 00 00 00 00 00 00 00 00 00 00 00 00 00 00 13 00 00 00 00 00 00 00 00 00 00 00 00 00 00 14 00 00 00 00 00 00 00 00 00 00 00 00 00 00 15 00 00 00 00 00 00 00 00 00 00 00 00 00 00 16 00 00 00 00 00 00 00 00 00 00 00 00 00 00 17 00 00 00 00 00 00 00 00 00 00 00 00 00 00 18 00 00 00 00 00 00 00 00 00 00 00 00 00 00 19 00 00 00 00 00 00 00 00 00 00 00 00 00 00 1A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 1B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 1D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 1E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 24 00 00 00 00 00 00 00 00 00 00 00 00 00 00 27 00 00 00 00 00 00 00 00 00 00 00 00 00 00 28 00 00 00 00 00 00 00 00 00 00 00 00 00 00 29 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 30 00 00 00 00 00 00 00 00 00 00 00 00 00 00 31 00 00 00 00 00 00 00 00 00 00 00 00 00 00 32 00 00 00 00 00 00 00 00 00 00 00 00 00 00 33 00 00 00 00 00 00 00 00 00 00 00 00 00 00 34 00 00 00 00 00 00 00 00 00 00 00 00 00 00 35 00 00 00 00 00 00 00 00 00 00 00 00 00 00 36 00 00 00 00 00 00 00 00 00 00 00 00 00 00 37 00 00 00 00 00 00 00 00 00 00 00 00 00 00 38 00 00 00 00 00 00 00 00 00 00 00 00 00 00 39 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 40 00 00 00 00 00 00 00 00 00 00 00 00 00 00 43 00 00 00 00 00 00 00 00 00 00 00 00 00 00 44 00 00 00 00 00 00 00 00 00 00 00 00 00 00 45 00 00 00 00 00 00 00 00 00 00 00 00 00 00 46 00 00 00 00 00 00 00 00 00 00 00 00 00 00 47 00 00 00 00 00 00 00 00 00 00 00 00 00 00 48 00 00 00 00 00 00 00 00 00 00 00 00 00 00 49 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 50 00 00 00 00 00 00 00 00 00 00 00 00 00 00 51 00 00 00 00 00 00 00 00 00 00 00 00 00 00 52 00 00 00 00 00 00 00 00 00 00 00 00 00 00 53 00 00 00 00 00 00 00 00 00 00 00 00 00 00 54 00 00 00 00 00 00 00 00 00 00 00 00 00 00 55 00 00 00 00 00 00 00 00 00 00 00 00 00 00 56 00 00 00 00 00 00 00 00 00 00 00 00 00 00 57 00 00 00 00 00 00 00 00 00 00 00 00 00 00 58 00 00 00 00 00 00 00 00 00 00 00 00 00 00 59 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5F 00 00 00 00 00 00 00 00 00 00 00");
            if (FindLeader() == player)
                Write.Byte(1);
            else
                Write.Byte(0);
            Write.HexArray("01 00 00 00 00 00 00 00 00 00 00 00 00");

            Serializables.Write_Characters(player, Write);

            Write.HexArray("00 00 00 04 13 00 A8 C0 01 EC A8 C0 9B BA FE A9");
            Write.WriteIP(GameServer.IP);
            Write.HexArray("00 00 00 01 7E F6 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 E5 6A 00 00 00 01 2C BD 52 5A 00 00 00 00 01 00 00 E5 88 00 00 00 01 2C BD 52 5B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 56 86 32 00 56 87 6E D4 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");

            for (int i = 0; i < MaxPlayers; i++)
            {
                if (Slots[i].Active == true && Slots[i].Player != player)
                {
                    Slots[i].Player.Session_Send(Write, 22);
                }
            }

            WriteBuffer NewWrite = new WriteBuffer();
            NewWrite.UShort(Id);
            NewWrite.UNIString(Name);
            NewWrite.Byte(0);
            if (Pass.Length > 0)
                NewWrite.Byte(1);
            else
                NewWrite.Byte(0);

            NewWrite.UNIString(Pass);
            NewWrite.Short((short)PlayersInRoom());
            NewWrite.Short((short)OpenSlots());
            NewWrite.HexArray("00 0B");
            NewWrite.Byte((byte)MatchMode);
            NewWrite.Int(GameMode);
            NewWrite.Int(ItemMode);
            NewWrite.Boolean(RandomMap);
            NewWrite.Int(Map);
            NewWrite.HexArray("00 00 00 0C");
            for (int i = 0; i < MaxPlayers; i++)
                NewWrite.Boolean(Slots[i].Open);
            if (MaxPlayers == 4)
            {
                NewWrite.Boolean(false);
                NewWrite.Boolean(false);
            }

            NewWrite.HexArray("FF FF FF FF 00 00 00 00 00 00 00 00 01");
            NewWrite.WriteIP(GameServer.IP);
            NewWrite.Short(9600);
            NewWrite.WriteIP(GameServer.IP);
            NewWrite.Short(9700);

            NewWrite.HexArray("01 00 01 00 00 01 2C 00 00 00 14 00 02 4B 52 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 06 01 00 00 00 00");

            player.Session_Send(NewWrite, 1554);

            InfoDivide(player);
        }

        public void InfoDivide(Session player)
        {
            int TempCount = -1;
            for (int i = 0; i < 6; i++)
            {
                if (Slots[i].Active == false)
                    continue;

                TempCount++;

                WriteBuffer Write = new WriteBuffer();
                Write.Int(0);
                Write.Int(PlayersInRoom());
                Write.Int(TempCount);
                Write.UNIString(Slots[i].Player.Account.Login);
                Write.Int(Slots[i].Player.Account.AccountID);
                Write.UNIString(Slots[i].Player.Account.Nickname);
                Write.Int(i);
                Write.Byte((byte)Slots[i].Player.Account.CurrentCharacter);
                Write.HexArray("00 FF 00 FF 00 FF 00 00 00 00");
                Write.Byte((byte)GetTeam(Slots[i].Player));
                Write.HexArray("01 00 00 00 0D 00 00 00 00 10 F4 00 00 00 00 00 4E 00 00 00 07 00 00 00 00 00 00 00 00 00 00 00 00 00 00 08 00 00 00 00 00 00 00 00 00 00 00 00 00 00 09 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 10 00 00 00 00 00 00 00 00 00 00 00 00 00 00 11 00 00 00 00 00 00 00 00 00 00 00 00 00 00 12 00 00 00 00 00 00 00 00 00 00 00 00 00 00 13 00 00 00 00 00 00 00 00 00 00 00 00 00 00 14 00 00 00 00 00 00 00 00 00 00 00 00 00 00 15 00 00 00 00 00 00 00 00 00 00 00 00 00 00 16 00 00 00 00 00 00 00 00 00 00 00 00 00 00 17 00 00 00 00 00 00 00 00 00 00 00 00 00 00 18 00 00 00 00 00 00 00 00 00 00 00 00 00 00 19 00 00 00 00 00 00 00 00 00 00 00 00 00 00 1A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 1B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 1D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 1E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 24 00 00 00 00 00 00 00 00 00 00 00 00 00 00 27 00 00 00 00 00 00 00 00 00 00 00 00 00 00 28 00 00 00 00 00 00 00 00 00 00 00 00 00 00 29 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 2F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 30 00 00 00 00 00 00 00 00 00 00 00 00 00 00 31 00 00 00 00 00 00 00 00 00 00 00 00 00 00 32 00 00 00 00 00 00 00 00 00 00 00 00 00 00 33 00 00 00 00 00 00 00 00 00 00 00 00 00 00 34 00 00 00 00 00 00 00 00 00 00 00 00 00 00 35 00 00 00 00 00 00 00 00 00 00 00 00 00 00 36 00 00 00 00 00 00 00 00 00 00 00 00 00 00 37 00 00 00 00 00 00 00 00 00 00 00 00 00 00 38 00 00 00 00 00 00 00 00 00 00 00 00 00 00 39 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 40 00 00 00 00 00 00 00 00 00 00 00 00 00 00 43 00 00 00 00 00 00 00 00 00 00 00 00 00 00 44 00 00 00 00 00 00 00 00 00 00 00 00 00 00 45 00 00 00 00 00 00 00 00 00 00 00 00 00 00 46 00 00 00 00 00 00 00 00 00 00 00 00 00 00 47 00 00 00 00 00 00 00 00 00 00 00 00 00 00 48 00 00 00 00 00 00 00 00 00 00 00 00 00 00 49 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 4F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 50 00 00 00 00 00 00 00 00 00 00 00 00 00 00 51 00 00 00 00 00 00 00 00 00 00 00 00 00 00 52 00 00 00 00 00 00 00 00 00 00 00 00 00 00 53 00 00 00 00 00 00 00 00 00 00 00 00 00 00 54 00 00 00 00 00 00 00 00 00 00 00 00 00 00 55 00 00 00 00 00 00 00 00 00 00 00 00 00 00 56 00 00 00 00 00 00 00 00 00 00 00 00 00 00 57 00 00 00 00 00 00 00 00 00 00 00 00 00 00 58 00 00 00 00 00 00 00 00 00 00 00 00 00 00 59 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5A 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5F 00 00 00 00 00 00 00 00 00 00 00");
                if (FindLeader() == Slots[i].Player)
                    Write.Byte(1);
                else
                    Write.Byte(0);
                Write.HexArray("01 00 00 00 00 00 00 00 00 00 00 00 00");

                Serializables.Write_Characters(Slots[i].Player, Write);

                Write.HexArray("00 00 00 04 13 00 A8 C0 01 EC A8 C0 9B BA FE A9");
                Write.WriteIP(GameServer.IP);
                Write.HexArray("00 00 00 01 7E F5 00 00 00");
                Write.Byte(Slots[i].Status);
                Write.HexArray("00 00 00 00 00 00 00 02 00 00 00 00 00 00 E5 6A 00 00 00 01 2C BD 52 5A 00 00 00 00 01 00 00 E5 88 00 00 00 01 2C BD 52 5B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 56 86 32 00 56 87 6E D4 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");

                player.Session_Send(Write, 1468);
            }
        }
    }
}
