using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using libcomservice.Game;
using libcomservice.Data;

namespace libcomservice.REQUEST
{
    public class lobby
    {
        internal static Rooms GetRoom(ushort RoomID)
        {
            if (GameServer.List_Rooms.ContainsKey(RoomID))
                return GameServer.List_Rooms[RoomID];
            return null;
        }

        public void IDLEState(Session Player, ReadBuffer reader)
        {
            System.IO.StreamReader sr = new System.IO.StreamReader("IDLEState");
            sr.Close();
            reader.Jump(4);
            int state = reader.Int();

            WriteBuffer Write = new WriteBuffer();
            Write.Int(Player.Account.AccountID);
            Write.Int(state);
            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                    Player.Account.CurrentRoom.Slots[i].Player.Session_Send(Write, 836);
            }
        }

        public void AFKStatus(Session Player, ReadBuffer reader)
        {
            WriteBuffer wb = new WriteBuffer();
            wb.Int(Player.Account.CurrentRoom.PlayersInRoom());
            for(int x =0; x < Player.Account.CurrentRoom.MaxPlayers; x+=1)
            {
                if(Player.Account.CurrentRoom.Slots[x].Active)
                {
                    wb.Int(Player.Account.CurrentRoom.Slots[x].Player.Account.AccountID);
                    wb.Short(0);
                    wb.Byte(0);
                    wb.Boolean(Player.Account.CurrentRoom.Slots[x].AFK);
                }
            }
            Player.Session_Send(wb, 834);
        }

        public void UserList(Session Player, ReadBuffer reader)
        {
            WriteBuffer Write = new WriteBuffer();
            Write.Int(GameServer.List_Users.Count);
            for (int i = 0; i < GameServer.List_Users.Count; i++)
            {
                if (Player.Account.ChannelID != GameServer.List_Users[i].Account.ChannelID)
                    continue;
                Write.Int(GameServer.List_Users[i].Account.AccountID);
                Write.UNIString(GameServer.List_Users[i].Account.Nickname);
                Write.Byte(11);
                Write.Byte(0);
            }
            Player.Session_Send(ZLibManager.HalfCompress(Write.GetBuffer()), 19);
        }

        public void InviteNotification(Session Player, ReadBuffer reader)
        {
            try
            {
                int uid = reader.Int();
                int id = reader.Int();
                Session sendPlayer = null;

                for (int i = 0; i < GameServer.List_Users.Count; i++)
                {
                    if (GameServer.List_Users[i].Account.AccountID == id)
                    {
                        sendPlayer = GameServer.List_Users[i];
                        break;
                    }
                }

                if (sendPlayer == null)
                    return;

                WriteBuffer Write = new WriteBuffer();
                Write.Int(Player.Account.ChannelID);
                Write.Short((short)Player.Account.CurrentRoom.Id);
                Write.Int(Player.Account.CurrentRoom.GameMode);
                Write.Int(Player.Account.CurrentRoom.Map);
                Write.Int(Player.Account.AccountID);
                Write.UNIString(Player.Account.Nickname);
                Write.UNIString(Player.Account.CurrentRoom.Name);
                Write.Int(0);
                Write.Byte(0);
                sendPlayer.Session_Send(Write, 32);
            }
            catch (Exception ex)
            {
                Log.Write("\n{0}\n{1}", ex.Message, ex.StackTrace);
            }
        }

        public static void ProcessExit(Session PLAYER)
        {
            if (PLAYER.Account.CurrentRoom.PlayersInRoom() >= 2)
            {
                int MySlot = PLAYER.Account.CurrentRoom.GetPositionPlayer(PLAYER);
                InformLeaveRoom(PLAYER);

                if (PLAYER.Account.CurrentRoom.Slots[MySlot].Leader == true)
                {
                    for (int i = 0; i < PLAYER.Account.CurrentRoom.MaxPlayers; i++)
                    {
                        if (PLAYER.Account.CurrentRoom.Slots[i].Active == true && PLAYER.Account.CurrentRoom.Slots[i].Player != PLAYER)
                        {
                            PLAYER.Account.CurrentRoom.Slots[i].Leader = true;
                            ChangeNewLeader(PLAYER, i);
                            break;
                        }
                    }
                }

                PLAYER.Account.CurrentRoom.Slots[MySlot].Active = false;
                PLAYER.Account.CurrentRoom.Slots[MySlot].Open = true;
                PLAYER.Account.CurrentRoom.Slots[MySlot].Player = null;
                PLAYER.Account.CurrentRoom.Slots[MySlot].Status = 0;
                PLAYER.Account.CurrentRoom.Slots[MySlot].AFK = false;
                PLAYER.Account.CurrentRoom.Slots[MySlot].Leader = false;
            }
            else
            {
                GameServer.List_Rooms.Remove(PLAYER.Account.CurrentRoom.Id);
            }

            GameServer.List_Users.Add(PLAYER);
            PLAYER.Account.CurrentRoom = null;
            PLAYER.Account.PlayerStatus = "LOBBY";
        }

        private static void ChangeNewLeader(Session player, int NewLeaderPosition)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.Int(player.Account.CurrentRoom.Slots[NewLeaderPosition].Player.Account.AccountID);
            WB.Byte(1);
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 128);
                }
            }
        }

        private static void InformLeaveRoom(Session player)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.UNIString(player.Account.Login);
            WB.Int(0);
            WB.Int(player.Account.AccountID);
            WB.Int(3);
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 129);
                }
            }
        }

        public void CreateRoom(Session player, ReadBuffer RB)
        {
            try
            {
                //Log.Write("\n\n\n{0}\n",BitConverter.ToString(RB).Replace("-"," "));
                Rooms Room = new Rooms();

                RB.Jump(2);//00 00
                Room.Name = RB.UNIString();//52 00 61 00 70 00 69 00 64 00 6F 00 20 00 72 00 61 00 70 00 69 00 64 00 6F 00 21 00 21 00
                RB.Jump(1);//01
                Byte Guild = RB.Byte();//00
                Room.Pass = RB.UNIString();//00 00 00 00
                RB.Jump(2);//00 00
                Room.MaxPlayers = RB.Short();//00 04
                RB.Jump(1);//00 // Playing
                Room.Playing = false;
                RB.Jump(1);//00
                Room.MatchMode = RB.Byte();//02
                Room.GameMode = RB.Int();//00 00 00 0F
                Room.ItemMode = RB.Int();//00 00 00 02
                Room.RandomMap = RB.Boolean();//00
                Room.Map = RB.Int();//00 00 00 08

                RB.Jump(10);
                Room.BossID = RB.Int();
                Room.MonstersCount = RB.Int();
                Room.Difficulty = RB.Int();
                Room.RoutingMethod = RB.Byte();
                RB.Jump(78);

                //RB.Jump(101);
                player.Account.Login = RB.UNIString();
                player.Account.AccountID = RB.Int();
                player.Account.Nickname = RB.UNIString();
                int Leader_INDEX = RB.Int();
                player.Account.CurrentCharacter = RB.Byte();

                ushort GET_INDEX_NULL = 0;
                for (ushort i = 1; i < 500; i++)
                {
                    if (GameServer.List_Rooms.ContainsKey(i))
                        continue;
                    GET_INDEX_NULL = i;
                    break;
                }
                Room.Id = GET_INDEX_NULL;

                Room.Slots[0].Active = true;
                Room.Slots[0].Player = player;
                Room.Slots[0].Leader = true;
                Room.Slots[0].Open = false;
                Room.Slots[0].Status = 0;
                Room.Slots[0].AFK = false;
                Room.Slots[0].Team = 0;

                for (int i = 1; i < 6; i++)
                {
                    Room.Slots[i].Active = false;
                    Room.Slots[i].Player = null;
                    Room.Slots[i].Leader = false;
                    Room.Slots[i].Open = true;
                    Room.Slots[i].Status = 0;
                    Room.Slots[i].AFK = false;
                    Room.Slots[i].Team = 0;
                }

                player.Account.CurrentRoom = Room;

                WriteBuffer WB = new WriteBuffer();
                WB.Int(0);
                WB.UNIString(player.Account.Login);
                WB.Int(player.Account.AccountID);
                WB.UNIString(player.Account.Nickname);

                WB.Int(Leader_INDEX);
                WB.Byte((byte)player.Account.CurrentCharacter);

                WB.HexArray("00 FF 00 FF 00 FF 00 00 00 00 00 01 00 00 00 64 00 00");
                WB.Int(player.Account.GamePoints);
                WB.Short(0);

                Serializables.Write_StagesInfo(WB, player);

                WB.Byte(1);
                WB.Byte(1);
                WB.Int(player.GuildInfo.userGuild.guildidid);
                WB.UNIString(player.GuildInfo.userGuild.guildimage);
                WB.UNIString(player.GuildInfo.userGuild.guildname);

                Serializables.Write_Characters(player, WB);

                WB.HexArray("00 00 00 03 01 58 A8 C0 01 8E A8 C0");
                WB.WriteIP(GameServer.IP);
                WB.HexArray("00 00 00 01 7E FE 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 E5 6A 00 00 00 01 31 7F 24 36 00 00 00 00 01 00 00 E5 88 00 00 00 01 31 7F 24 37 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 01 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                WB.Int(Room.Id);
                WB.UNIString(Room.Name);
                WB.Short(1);
                WB.UNIString(Room.Pass);
                WB.Short((short)Room.PlayersInRoom());
                WB.Short(Room.MaxPlayers);
                WB.Short(6);
                WB.Byte((byte)Room.MatchMode);
                WB.Int(Room.GameMode);
                WB.Int(Room.ItemMode);
                WB.Boolean(Room.RandomMap);
                WB.Int(Room.Map);
                WB.Int(12);
                for (int i = 0; i < Room.MaxPlayers; i++)
                {
                    WB.Boolean(Room.Slots[i].Open);
                }
                if (Room.MaxPlayers == 4)
                {
                    WB.Boolean(false);
                    WB.Boolean(false);
                }

                WB.Int(player.Account.CurrentRoom.BossID);//BossID
                WB.Int(player.Account.CurrentRoom.MonstersCount);//MonsterCount
                WB.Int(player.Account.CurrentRoom.Difficulty);
                WB.Byte(player.Account.CurrentRoom.RoutingMethod);

                WB.WriteIP(GameServer.IP);
                WB.Short(9600);
                WB.WriteIP(GameServer.IP);
                WB.Short(9700);
                WB.HexArray("01 00 01 00 00 01 2C 00 00 00 14 00 00 0B BF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                WB.Int(Room.MaxPlayers);//00 00 00 06
                for (int i = 1; i < Room.MaxPlayers; i++)//01 00 00 00 00
                {
                    if (Room.Slots[i].Active == true)
                    {
                        WB.Byte(1);
                    }
                    else
                    {
                        WB.Byte(0);
                    }
                }

                GameServer.List_Rooms.Add(GET_INDEX_NULL, Room);
                player.Session_Send(WB, 25);
                GameServer.List_Users.Remove(player);
                player.Account.PlayerStatus = "ROOM";
            }
            catch (Exception e)
            {
                Log.Write("\n{0}\n\n", e.ToString());
                WriteBuffer wb = new WriteBuffer();
                wb.Int(1);
                player.Session_Send(wb, 25);
            }
        }

        public void ListRooms(Session PLAYER, ReadBuffer RB)
        {
            byte RoomType = RB.Byte();
            byte RoomMode = RB.Byte();

            int RoomsCount = 0;
            foreach (ushort i in GameServer.List_Rooms.Keys)
            {
                if (PLAYER.Account.ChannelID == 1)
                {
                    if (RoomMode != GameServer.List_Rooms[i].GameMode)
                        continue;
                }
                else
                {
                    if (GameServer.List_Rooms[i].MatchMode == 2)
                        continue;
                }

                if (RoomType == 1)
                    if (GameServer.List_Rooms[i].Playing == true || GameServer.List_Rooms[i].OpenSlots() == 0)
                        continue;

                RoomsCount++;
            }

            WriteBuffer WB = new WriteBuffer();
            WB.Int(RoomsCount);
            foreach (ushort RoomPosition in GameServer.List_Rooms.Keys)
            {
                if (PLAYER.Account.ChannelID == 1)
                {
                    if (RoomMode != GameServer.List_Rooms[RoomPosition].GameMode)
                        continue;
                }
                else
                {
                    if (GameServer.List_Rooms[RoomPosition].MatchMode == 2)
                        continue;
                }

                if (RoomType == 1)
                    if (GameServer.List_Rooms[RoomPosition].Playing == true || GameServer.List_Rooms[RoomPosition].OpenSlots() == 0)
                        continue;

                WB.UShort(GameServer.List_Rooms[RoomPosition].Id);
                WB.UNIString(GameServer.List_Rooms[RoomPosition].Name);

                if (GameServer.List_Rooms[RoomPosition].Pass.Length > 0)
                    WB.Boolean(false);
                else
                    WB.Boolean(true);

                WB.Byte(0);
                WB.UNIString(GameServer.List_Rooms[RoomPosition].Pass);
                WB.Short((short)(GameServer.List_Rooms[RoomPosition].OpenSlots() + 1));
                WB.Short((short)GameServer.List_Rooms[RoomPosition].PlayersInRoom());
                WB.Boolean(GameServer.List_Rooms[RoomPosition].Playing);
                WB.HexArray("2E 02 1B 25 01 00 00 00 00 01 6B F9 38 77 00 00 00 0C 00 00 00 00 00 00 00 01");
                WB.UNIString(GameServer.List_Rooms[RoomPosition].FindLeader().Account.Nickname);
                WB.HexArray("0B 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 01");
            }
            PLAYER.Session_Send(ZLibManager.HalfCompress(WB.GetBuffer()), 17);
        }

        public void JoinInRoom(Session User, ReadBuffer RB)
        {
            RB.Jump(4);
            ushort RoomID = RB.UShort();
            string Password = RB.UNIString();
            RB.Jump(5);
            string userLogin = RB.UNIString();
            RB.Jump(4);
            string userNick = RB.UNIString();
            RB.Jump(4);
            User.Account.CurrentCharacter = RB.Byte();

            Rooms Room = GetRoom(RoomID);

            if (Room == null)
            {
                WriteBuffer WB2 = new WriteBuffer();
                WB2.Int(1);
                WB2.Int(0);
                User.Session_Send(WB2, 1468);
                return;
            }
            else if (Room.OpenSlots() == 0)
            {
                return;
            }
            else if (Room.Playing == true)
            {
                return;
            }
            else if (Room.Pass != Password)
            {
                return;
            }
            int slotOpen = -1;
            for (int i = 0; i < Room.MaxPlayers; i++)
            {
                if (slotOpen == -1 && Room.Slots[i].Open == true)
                {
                    slotOpen = i;
                    break;
                }
            }

            Room.Slots[slotOpen].Active = true;
            Room.Slots[slotOpen].Player = User;
            Room.Slots[slotOpen].Open = false;
            Room.Slots[slotOpen].AFK = false;
            Room.Slots[slotOpen].Deaths = 0;
            Room.Slots[slotOpen].Kills = 0;
            Room.Slots[slotOpen].Win = 0;
            Room.Slots[slotOpen].PositionSlot = 0;
            Room.Slots[slotOpen].Leader = false;

            WriteBuffer WB = new WriteBuffer();

            WB.UNIString(User.Account.Login);
            WB.Int(User.Account.AccountID);
            WB.UNIString(User.Account.Nickname);
            WB.Int(slotOpen);
            WB.Byte((byte)User.Account.CurrentCharacter);
            WB.HexArray("00 FF 00 FF 00 FF 00 00 00 00");
            WB.Byte((byte)(slotOpen / (Room.MaxPlayers / 3)));
            WB.HexArray("01 00 00 00 0D 00 00 00 00 10 F4 00 00");
            Serializables.Write_StagesInfo(WB, User);

            if (Room.FindLeader() == User)
                WB.Boolean(true);
            else
                WB.Boolean(false);

            WB.HexArray("01 00 00 00 00 00 00 00 00 00 00 00 00");

            Serializables.Write_Characters(User, WB);

            WB.HexArray("00 00 00 04 13 00 A8 C0 01 EC A8 C0 9B BA FE A9");
            WB.WriteIP(GameServer.IP);
            WB.HexArray("00 00 00 01 7E F6 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 E5 6A 00 00 00 01 2C BD 52 5A 00 00 00 00 01 00 00 E5 88 00 00 00 01 2C BD 52 5B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 56 86 32 00 56 87 6E D4 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");

            for (int j = 0; j < Room.MaxPlayers; j++)
            {
                if (Room.Slots[j].Active == true && Room.Slots[j].Player != User)
                {
                    Room.Slots[j].Player.Session_Send(WB, 22);
                }
            }
            User.Account.CurrentRoom = Room;
            User.Account.PlayerStatus = "ROOM";
            GameServer.List_Users.Remove(User);
            JoinRoomInfo(User, Room);
        }

        private void JoinRoomInfo(Session PLAYER, Rooms Room)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.UShort(Room.Id);
            WB.UNIString(Room.Name);
            WB.Byte(0);

            if (Room.Pass.Length > 0)
                WB.Boolean(true);
            else
                WB.Boolean(false);

            WB.UNIString(Room.Pass);
            WB.Short((short)Room.PlayersInRoom());
            WB.Short((short)Room.OpenSlots());
            WB.Short(11);//3
            WB.Byte((byte)Room.MatchMode);
            WB.Int(Room.GameMode);
            WB.Int(Room.ItemMode);
            WB.Boolean(Room.RandomMap);
            WB.Int(Room.Map);
            WB.Int(12);
            for (int j = 0; j < Room.MaxPlayers; j++)
                WB.Boolean(Room.Slots[j].Open);

            if (Room.MaxPlayers == 4)
            {
                WB.Boolean(false);
                WB.Boolean(false);
            }
            WB.HexArray("FF FF FF FF 00 00 00 00 00 00 00 00 01");
            WB.WriteIP(GameServer.IP);
            WB.Short((short)9600);
            WB.WriteIP(GameServer.IP);
            WB.Short((short)9700);
            WB.HexArray("01 00 01 00 00 01 2C 00 00 00 14 00 02 4B 52 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 06 01 00 00 00 00");

            PLAYER.Session_Send(WB, 1554);
            RoomInfoDivide(PLAYER);
        }

        private void RoomInfoDivide(Session player)
        {
            Rooms Room = player.Account.CurrentRoom;
            try
            {
                int SlotCount = 0;
                for (int i = 0; i < Room.MaxPlayers; i++)
                {
                    if (Room.Slots[i].Active == false)
                        continue;

                    WriteBuffer WB = new WriteBuffer();

                    WB.Int(0);
                    WB.Int(Room.PlayersInRoom());
                    WB.Int(SlotCount);
                    WB.UNIString(Room.Slots[i].Player.Account.Login);
                    WB.Int(Room.Slots[i].Player.Account.AccountID);
                    WB.UNIString(Room.Slots[i].Player.Account.Nickname);
                    WB.Int(i);
                    WB.Byte((byte)Room.Slots[i].Player.Account.CurrentCharacter);
                    WB.HexArray("00 FF 00 FF 00 FF 00 00 00 00");
                    WB.Byte((byte)Room.GetTeam(Room.Slots[i].Player));
                    WB.HexArray("01 00 00 00 0D 00 00 00 00 10 F4 00 00");
                    Serializables.Write_StagesInfo(WB, player);
                    if (Room.FindLeader() == Room.Slots[i].Player)
                        WB.Boolean(true);
                    else
                        WB.Boolean(false);
                    WB.HexArray("01 00 00 00 00 00 00 00 00 00 00 00 00");

                    Serializables.Write_Characters(Room.Slots[i].Player, WB);

                    WB.HexArray("00 00 00 04 13 00 A8 C0 01 EC A8 C0 9B BA FE A9");
                    WB.WriteIP(GameServer.IP);
                    WB.HexArray("00 00 00 01 7E F5 00 00 00");
                    WB.Byte(Room.Slots[i].Status);
                    WB.HexArray("00 00 00 00 00 00 00 02 00 00 00 00 00 00 E5 6A 00 00 00 01 2C BD 52 5A 00 00 00 00 01 00 00 E5 88 00 00 00 01 2C BD 52 5B 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 56 86 32 00 56 87 6E D4 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");

                    player.Session_Send(WB, 1468);
                    SlotCount++;
                }
            }
            catch (Exception ex)
            {
                Log.Write("{0}\n{1}\n", ex.Message, ex.StackTrace);
                Log.Write("KUser::Join_Room error.");
            }
        }

        public void LeaveRoom(Session PLAYER, ReadBuffer RB)
        {
            ProcessExit(PLAYER);
            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);
            PLAYER.Session_Send(WB, 34);
        }

        public void StartGame(Session Player, ReadBuffer RB)
        {
            SendStartGame(Player);
        }

        public static void SendStartGame(Session Player)
        {
            int mypos = Player.Account.CurrentRoom.GetPositionPlayer(Player);

            if (Player.Account.CurrentRoom.Slots[mypos].Leader == false)
                return;

            int NeedReady = Player.Account.CurrentRoom.PlayersInRoom() - 1;
            int NowReady = 0;
            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
                if (Player.Account.CurrentRoom.Slots[i].Status == 1 && Player.Account.CurrentRoom.Slots[i].Active == true)
                    NowReady++;

            if (NeedReady < NowReady)
                return;

            Player.Account.CurrentRoom.Playing = true;

            WriteBuffer Write = new WriteBuffer();

            //Write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
            Write.Long(1495061228);
            Write.Int(0);
            Write.Int(0);
            Write.Int(3);//00 00 00 03
            Write.Int(15459220);//00 EB E3 94
            Write.Int(Player.Account.AccountID);//342673
            Write.Int(30);
            Write.Int(1);
            Write.Byte(2);
            Write.Int(58770);//00 00 E5 92
            Write.Int(1);
            Write.Int(-1);
            Write.Int(-1);
            Write.Int(1022739087);
            Write.Int(-1);
            Write.HexArray("08 50 50 0A");
            Write.Int(Player.Account.AccountID);//342673
            Write.HexArray("00 00 00 2B 00 00 00 03 02 00 00 30 CA 00 00 00 01 FF FF FF FF FF FF FF FF 3F 80 00 00 FF FF FF FF 0C D6 D5 1F");
            Write.Int(Player.Account.AccountID);//342673
            Write.HexArray("00 00 00 2B 00 00 00 03 02 00 0A 89 BC FF FF FF FF FF FF FF FF FF FF FF FF 3E 2A AA AD FF FF FF FF 00 00 00 00 00 00 00 18 11 8B 6B 19 00 00 00 00 00 00 00 1D 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 17 70 71 BE 00 00 00 00 00 00 00 1D 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 27 B3 9B 2A 00 00 00 00 00 00 00 1E 00 00 00 01 00 00 00 00 02 00 00 00 34 00 00 00 00 FF FF FF FF 3F 80 00 00 FF FF FF FF 2A 4F A2 5D 00 00 00 00 00 00 00 1E 00 00 00 01 00 00 00 00 02 00 00 00 34 00 00 00 00 FF FF FF FF 3F 80 00 00 FF FF FF FF 30 6D 76 21 00 00 00 00 00 00 00 1E 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 30 EA 30 4C 00 00 00 00 00 00 00 1E 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 3D AC 5E 7F 00 00 00 00 00 00 00 1E 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 41 83 B9 74 00 00 00 00 00 00 00 1E 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 4A 17 74 05 00 00 00 00 00 00 00 1F 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 65 37 DC 1F 00 00 00 00 00 00 00 1F 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 68 87 02 CE 00 00 00 00 00 00 00 20 00 00 00 01 00 00 00 00 02 00 00 00 34 00 00 00 00 FF FF FF FF 3F 80 00 00 FF FF FF FF 6C C8 FE 80 00 00 00 00 00 00 00 20 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 80 A2 43 59 00 00 00 00 00 00 00 20 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF 90 F3 25 1A 00 00 00 00 00 00 00 20 00 00 00 01 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF A6 86 CB DC 00 00 00 00 00 00 00 21 00 00 00 00 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF B5 9A 6F 97 00 00 00 00 00 00 00 21 00 00 00 00 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF C3 29 B0 78 00 00 00 00 00 00 00 24 00 00 00 04 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF C7 9C 43 3C 00 00 00 00 00 00 00 24 00 00 00 04 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF CA B9 B8 D0 00 00 00 00 00 00 00 24 00 00 00 04 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF CB 9D AF BE 00 00 00 00 00 00 00 24 00 00 00 04 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF CB CA 6C D3 00 00 00 00 00 00 00 24 00 00 00 04 00 00 00 00 01 00 00 00 34 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF CC 8E FD 9B 00 00 00 00 00 00 00 2B 00 00 00 03 00 00 00 00 01 00 00 00 9C 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF D9 05 85 43 00 00 00 00 00 00 00 2B 00 00 00 03 00 00 00 00 01 00 00 00 9C 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF F1 D0 8D 70 00 00 00 00 00 00 00 2B 00 00 00 03 00 00 00 00 01 00 00 00 9C 00 00 00 00 FF FF FF FF 3E 4C CC CD FF FF FF FF");
            Write.Int(Player.Account.CurrentRoom.PlayersInRoom());

            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                    Write.Int(Player.Account.CurrentRoom.Slots[i].Player.Account.AccountID);

            Write.HexArray("00 02 46 FE");
            Write.Int(Player.Account.CurrentRoom.PlayersInRoom());
            for (int i = 0; i < 6; i++)
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    Write.Int(Player.Account.CurrentRoom.Slots[i].Player.Account.AccountID);
                    Write.HexArray("00 00 01 04 00 00 00 6A");
                }
            Write.Int(0);

            Write.Int(Player.Account.CurrentRoom.FindLeader().Account.AccountID);
            Write.HexArray("00 00 00 00 00 00 00");

            Write.Byte((byte)Player.Account.CurrentRoom.MatchMode);
            Write.Int(Player.Account.CurrentRoom.GameMode);
            Write.Int(Player.Account.CurrentRoom.ItemMode);
            Write.Boolean(Player.Account.CurrentRoom.RandomMap);
            Write.Int(Player.Account.CurrentRoom.Map);
            Write.HexArray("00 00 00 00 FF FF FF FF 00 00 00 01 00 00 00");
            Write.Short((short)Player.Account.CurrentRoom.PlayersInRoom());
            Write.Short((short)Player.Account.CurrentRoom.OpenSlots());

            for (int i = 0; i < 6; i++)
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                    Write.Boolean(Player.Account.CurrentRoom.Slots[i].Open);

            Write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
            Write.Int(Player.Account.CurrentRoom.PlayersInRoom());

            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    Write.Int(Player.Account.CurrentRoom.Slots[i].Player.Account.AccountID);
                    Write.Byte((byte)Player.Account.CurrentRoom.Slots[i].Player.Account.CurrentCharacter);
                    Write.HexArray("00 00 03 E8");
                }
            }
            Write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");

            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    Player.Account.CurrentRoom.Slots[i].Player.Session_Send(Write, 38);
                }
            }
        }

    }
}
