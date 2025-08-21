using Common;
using libcomservice.REQUEST;
using System;

namespace libcomservice.Request
{
    public class RoomManager
    {
        public void HandleKickUserInRooom(Session player, ReadBuffer reader)
        {
            if (player.Account.CurrentRoom.FindLeader() != player)
                    return;
            if (player.Account.CurrentRoom.Playing == true)
                return;

            int getkicks = reader.Int();
            string getlogin = reader.UNIString();

            int SlotID = 0;
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    if (player.Account.CurrentRoom.Slots[i].Player.Account.Login == getlogin)
                    {
                        SlotID = i;
                        break;
                    }
                }
            }
            WriteBuffer Write = new WriteBuffer();

            Write.UNIString(player.Account.CurrentRoom.Slots[SlotID].Player.Account.Login);
            Write.Int(getkicks);
            Write.Int(player.Account.CurrentRoom.Slots[SlotID].Player.Account.AccountID);
            Write.Int(player.Account.CurrentRoom.TotalKicks);

            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++ )
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(Write, 129);
                }
            }

            lobby.ProcessExit(player.Account.CurrentRoom.Slots[SlotID].Player);
            player.Account.CurrentRoom.TotalKicks -= 1;
        }

        public void ChangeSettingsRoom(Session player, ReadBuffer reader)
        {
            if (player.Account.CurrentRoom.FindLeader() != player)
                return;

            reader.Jump(4);
            player.Account.CurrentRoom.Name = reader.UNIString();
            player.Account.CurrentRoom.Pass = reader.UNIString();
            int unk1 = reader.Int();
            int unk2 = reader.Int();
            byte unk3 = reader.Byte();
            byte unk4 = reader.Byte();

            WriteBuffer Write = new WriteBuffer();
            Write.Int(0);
            Write.UNIString(player.Account.CurrentRoom.Name);
            Write.UNIString(player.Account.CurrentRoom.Pass);
            Write.Int(unk1);
            Write.Int(unk2);
            Write.Byte(unk3);
            Write.Byte(unk4);
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(Write, 281);
                }
            }            
        }

        public void ChangeRoomUserInfo(Session player, ReadBuffer reader)
        {
            reader.Jump(4);//00 00 00 00
            reader.Jump(4);//00 00 00 01 - Id

            byte check = reader.Byte();
            //1: ChangeSlot
            //
            string username = reader.UNIString();
            int team = reader.Int();
            int unk1 = reader.Int();
            byte charID = reader.Byte();
            byte unk = reader.Byte();
            byte unk2 = reader.Byte();
            byte checkChar = reader.Byte();
            byte unk3 = reader.Byte();
            byte unk4 = reader.Byte();            
            int unk5 = reader.Int();
            byte state = reader.Byte();
            reader.Jump(4);

            if (username != player.Account.Login)
                return;

            if (player.Account.CurrentRoom.MatchMode == 3)
            {
                player.Account.CurrentCharacter = 0;
            }
            if (check == 0 && checkChar == 255 && unk4 == 255 && player.Account.CurrentRoom.MatchMode != 3)
                player.Account.CurrentCharacter = charID;

            int MyPositionSlot = player.Account.CurrentRoom.GetSlotIndex(player);
            if (player.Account.CurrentRoom.GetTeam(player) != team && check == 1 && state == 0)
            {
                //New position
                player.Account.CurrentRoom.ChangeSlot(
                    PVPChangeSlot(player.Account.CurrentRoom, team),
                    player.Account.CurrentRoom.Slots[MyPositionSlot].Active,
                    player.Account.CurrentRoom.Slots[MyPositionSlot].Player,
                    player.Account.CurrentRoom.Slots[MyPositionSlot].Leader,
                    player.Account.CurrentRoom.Slots[MyPositionSlot].Open,
                    player.Account.CurrentRoom.Slots[MyPositionSlot].Status,
                    player.Account.CurrentRoom.Slots[MyPositionSlot].AFK,
                    player.Account.CurrentRoom.Slots[MyPositionSlot].Deaths,
                    player.Account.CurrentRoom.Slots[MyPositionSlot].Kills,
                    player.Account.CurrentRoom.Slots[MyPositionSlot].Win
                    );

                //Old position
                player.Account.CurrentRoom.ChangeSlot(MyPositionSlot, false, null, false, true, 0, false);
                MyPositionSlot = player.Account.CurrentRoom.GetSlotIndex(player);
                player.Account.CurrentRoom.Slots[MyPositionSlot].Team = team;                
            }

            if (check == 4)
                player.Account.CurrentRoom.Slots[MyPositionSlot].Status = state;

            WriteBuffer Write = new WriteBuffer();

            Write.Int(0);
            Write.Int(player.Account.AccountID);
            Write.Byte(check);//0
            Write.UNIString(player.Account.Login);
            Write.Int(player.Account.CurrentRoom.Slots[MyPositionSlot].Team);
            Write.Int(MyPositionSlot);
            Write.Byte((byte)player.Account.CurrentCharacter);
            Write.Byte(unk);
            Write.HexArray("00 FF 00 FF 00 00 00 00");
            Write.Byte((byte)player.Account.CurrentRoom.Slots[MyPositionSlot].Status);
            Write.Int(0);            

            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(Write, 41);
                }
            }
        }


        public void PressState(Session player, ReadBuffer reader)
        {
            byte[] data = reader.ArrayBytes(15);
            WriteBuffer wb = new WriteBuffer();
            wb.ArrayBytes(data);
            player.Session_Send(wb, 830);
        }

        public void ChangeGame(Session player, ReadBuffer RB)
        {
            if (player.Account.AuthLevel != 3)
            {
                if (player.Account.CurrentRoom.FindLeader() != player)
                    return;
            }

            int changemodescount = RB.Int();

            RB.Jump(3);

            int matchmode = RB.Byte();

            int gamemode = RB.Int();

            int itemmode = RB.Int();

            bool randommap = RB.Boolean();

            int map = RB.Int();

            int difficulty = RB.Int();

            RB.Jump(24);

            byte changeslotcount = RB.Byte();

            if (changeslotcount > 0)
            {
                for (int i = 0; i < changeslotcount; i++)
                {
                    byte Slot = RB.Byte();
                    bool Open = RB.Boolean();
                    player.Account.CurrentRoom.Slots[Slot].Open = Open;
                }
            }

            if (changemodescount == 0)
            {
                player.Account.CurrentRoom.ChangeModes(matchmode, randommap, gamemode, itemmode, map, difficulty);
            }

            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);
            WB.Byte(0);
            WB.Short(0);

            WB.Byte((byte)player.Account.CurrentRoom.MatchMode);
            WB.Int(player.Account.CurrentRoom.GameMode);
            WB.Int(player.Account.CurrentRoom.ItemMode);
            WB.Boolean(player.Account.CurrentRoom.RandomMap);
            WB.Int(player.Account.CurrentRoom.Map);

            WB.Int(difficulty);
            WB.HexArray("FF FF FF FF 00 00 00 00 00 00 00");

            WB.Short((short)player.Account.CurrentRoom.PlayersInRoom());
            WB.Short((short)player.Account.CurrentRoom.OpenSlots());

            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                WB.Boolean(player.Account.CurrentRoom.Slots[i].Open);
            }
            if (player.Account.CurrentRoom.MaxPlayers == 4)
            {
                WB.Boolean(false);
                WB.Boolean(false);
            }

            WB.Int(changeslotcount);
            WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");

            if (changeslotcount == 1)
            {
                WB.Short(0);
                WB.Short(1);
                WB.Short(0);
            }

            else if (changeslotcount == 2)
            {
                WB.Short(1);
                WB.Short(0);
                WB.Short(0);

            }
            else
            {
                WB.Short(0);
                WB.Short(0);
                WB.Short(1);
            }

            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 29);
                }
            }
        }

        private static int PVPChangeSlot(Rooms room, int Team)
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

    }
}
