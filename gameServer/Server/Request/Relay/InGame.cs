using Common;
using libcomservice.Data;
using libcomservice.Game;
using libcomservice.Renew;
using libcomservice.Request.GameMaster;
using libcomservice.REQUEST;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;

namespace libcomservice.Request
{
    public class InGame
    {
        public void PVPRewardEXPGP(Session player, ReadBuffer reader)
        {
            int Id1 = reader.Int();
            byte exp1 = reader.Byte();
            int Id2 = reader.Int();
            byte exp2 = reader.Byte();

            string Nick1 = "";
            string Nick2 = "";
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true && player.Account.CurrentRoom.Slots[i].Player.Account.AccountID == Id1)
                {
                    Nick1 = player.Account.CurrentRoom.Slots[i].Player.Account.Nickname;
                    player.Account.CurrentRoom.Slots[i].Kills += 1;
                    break;
                }
            }

            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true && player.Account.CurrentRoom.Slots[i].Player.Account.AccountID == Id2)
                {
                    Nick2 = player.Account.CurrentRoom.Slots[i].Player.Account.Nickname;
                    player.Account.CurrentRoom.Slots[i].Deaths += 1;
                    break;
                }
            }

            WriteBuffer write = new WriteBuffer();
            write.HexArray("00 00 00 01 0E 00 00 00 00 00 00 02 2B 00 00 00 00 00 01 01 AB 00 00 00 02 00 00 00 1E 41 84 00 00 00 00 00 06 00 00 00 A0 00 00 00 02 01 00 00 00 00 00 00 01 58 00 00 00 00 00 00 01 58 00 00 00 02 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 00");
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(write, 923);
                }
            }
            string Spree = "";
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    if (player.Account.CurrentRoom.Slots[i].Kills == 3)
                        Spree = " e está em uma Killing Spree";
                    if (player.Account.CurrentRoom.Slots[i].Kills == 4)
                        Spree = " e está Enfurecido";
                    if (player.Account.CurrentRoom.Slots[i].Kills == 5)
                        Spree = " e está Implacável";
                    if (player.Account.CurrentRoom.Slots[i].Kills == 6)
                        Spree = " e está Dominando";
                    if (player.Account.CurrentRoom.Slots[i].Kills == 7)
                        Spree = " e está Invencível";
                    if (player.Account.CurrentRoom.Slots[i].Kills >= 8)
                        Spree = " e está Lendário";
                }
            }
            if (player.Account.CurrentRoom.MatchMode == 8)
            {
                player.Chat.LeagueOFArena(player, string.Format("O Player {0} Matou {1}{2}", Nick1, Nick2, Spree));
                if (Spree == " e está Implacável")
                {
                    player.Chat.SendKillingSpree(player, string.Format("O Player {0} está Implacável.", Nick1));
                }
                else if (Spree == " e está Lendário")
                {
                    player.Chat.SendKillingSpree(player, string.Format("O Player {0} está Lendário.", Nick1));
                }
                else if (Spree == " e está Dominando")
                {
                    player.Chat.SendKillingSpree(player, string.Format("O Player {0} está Dominando.", Nick1));
                }
            }
        }

        public void UseBonusLife(Session player, ReadBuffer reader)
        {
            player.Account.LifeBonusPoints -= 1;
            Querys.Execute_UpdateLifeBonus(player.Account.AccountID, player.Account.LifeBonusPoints);
            WriteBuffer Write = new WriteBuffer();
            Write.Int(0);
            Write.Int(player.Account.LifeBonusPoints);
            Write.Int(0);
            player.Session_Send(Write, 308);
        }

        public void EndGame(Session player, ReadBuffer RB)
        {
            //Log.Write("\n\n{0}\n", BitConverter.ToString(RB.GetBuffer()).Replace("-", " "));
            EndGameNotification(player);
            PremiumNotification(player);
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.PlayerRequest.ServerTime(player.Account.CurrentRoom.Slots[i].Player);
                }
            }

            if (player.Account.CurrentRoom.MatchMode == 2)
            {
                DungeonGameEnd Dungeon = new DungeonGameEnd();
                Dungeon.EndGame(player, RB);
            }
            else
            {
                PVPGameEnd Arena = new PVPGameEnd();
                Arena.EndGame(player, RB);
            }
        }


        private void EndGameNotification(Session player)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.Int(32233);
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 401);
                }
            }
        }

        private void PremiumNotification(Session player)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.Int(player.Account.CurrentRoom.PlayersInRoom());
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    WB.Int(player.Account.CurrentRoom.Slots[i].Player.Account.AccountID);
                    WB.Int(0);
                }
            }
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 301);
                }
            }
        }



        public void LeaveGame(Session PLAYER, ReadBuffer RB)
        {
            lobby.ProcessExit(PLAYER);
            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);
            PLAYER.Session_Send(WB, 45);
        }

        public void RelayServerStatus(Session player, ReadBuffer RB)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 1613);
                }
            }
        }

        public void SpecialReward(Session player, ReadBuffer RB)
        {
            Random random = new Random();
            short selectSlot = 0;
            int currentitem = 0;
            uint[] ItemBox = new uint[4];

            WriteBuffer WB = new WriteBuffer();
            WB.Int(player.Account.CurrentRoom.PlayersInRoom());
            for (int i = 0; i < player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (player.Account.CurrentRoom.Slots[i].Active == true && player.Account.CurrentRoom.Slots[i].Player == player)
                {
                    RB.Jump(4);
                    RB.Jump(1);
                    RB.Jump(8);
                    selectSlot = RB.Short();

                    WB.Int(player.Account.CurrentRoom.Slots[i].Player.Account.AccountID);
                    WB.Byte((byte)player.Account.CurrentRoom.Slots[i].Player.Account.CurrentCharacter);

                    for (int j = 0; j < 4; j++)
                    {
                        currentitem = random.Next(RewardItems.Items.Length);
                        ItemBox[j] = RewardItems.Items[currentitem];
                    }
                    WB.Int(1);
                    WB.Short(selectSlot);
                    WB.HexArray("00 00 00 00");
                    WB.Int(player.Account.CurrentRoom.Slots[i].Player.Account.GamePoints);
                    if (ItemBox[selectSlot] != 0)
                    {
                        Random rnd = new Random();
                        uint itemid = ItemBox[selectSlot];
                        uint itemuid = player.Inventory.GetUID();
                        int quantity = -1;
                        int attribsCount = rnd.Next(6);
                        byte[] attrib = new byte[attribsCount];
                        for (int x = 0; x < attribsCount; x++)
                        {
                            attrib[x] = (byte)rnd.Next(40);
                        }

                        if (player.Inventory.CheckItemExists(itemid, player) && quantity != -1)
                        {
                            sItem currentItem = player.Inventory.ItemExists(itemid, player);
                            itemuid = currentItem.ItemUID;
                            quantity += currentItem.Quantity;
                            player.Inventory.UpdateItem(player.Account.Login, itemid, quantity, itemuid);
                            player.Inventory.InventoryList.Remove(currentItem);
                        }
                        else
                        {
                            itemuid = player.Inventory.GetUID();
                            player.Inventory.AddItem(player.Account.Login, itemid, quantity, itemuid);
                        }
                        for (int x = 0; x < attribsCount; x++)
                        {
                            Querys.Execute_InsertAttribute(player.Account.Login, itemuid, attrib[x], player.Account.CurrentRoom.GameMode);
                        }

                        WB.Int(1);
                        WB.UInt(ItemBox[selectSlot]);
                        WB.Int(1);
                        WB.UInt(itemuid);
                        WB.Int(quantity);
                        WB.Int(quantity);
                        WB.HexArray("00 00 00 00 00 00 FF FF FF FF 00 00 00 00 58 A9 BF 1C 00 00 00 00 00 00 00 00");
                        WB.Int(0);//Attribs
                        WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 04");
                    }
                    else
                    {
                        WB.HexArray("00 00 00 00 00 00 FF FF FF FF 00 00 00 00 58 A9 BF 1C 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 04");
                    }
                    for (short Slot = 0; Slot < 4; Slot++)
                    {
                        WB.Short((short)(4 - Slot));
                        WB.UInt(ItemBox[Slot]);
                        WB.Int(1);
                        WB.HexArray("FF FF FF FF 00 FF 00 00 00 00 00 00");
                    }
                    for (int j = 0; j < player.Account.CurrentRoom.MaxPlayers; j++)
                    {
                        if (player.Account.CurrentRoom.Slots[j].Active == true)
                        {
                            player.Account.CurrentRoom.Slots[j].Player.Session_Send(WB, 915);
                        }
                    }
                    break;
                }
            }
        }

        public void LoadComplete(Session Player, ReadBuffer RB)
        {
            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)

                if (Player.Account.CurrentRoom.Slots[i].Active == true)

                    if (Player.Account.CurrentRoom.Slots[i].LoadPlayer < 17)

                        if (Player.Account.CurrentRoom.PlayersInRoom() >= 2)
                            return;

            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);

            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                    Player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 841);
        }

        public void LoadStageComplete(Session Player, ReadBuffer RB)
        {
            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)

                if (Player.Account.CurrentRoom.Slots[i].Active == true)

                    if (Player.Account.CurrentRoom.Slots[i].LoadPlayer < 17)

                        if (Player.Account.CurrentRoom.PlayersInRoom() >= 2)
                            return;

            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);

            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                    Player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 928);
        }

        public void LoadState(Session Player, ReadBuffer RB)
        {
            int LoginUID = RB.Int();
            int Percent = RB.Int();

            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
                if (Player.Account.CurrentRoom.Slots[i].Active == true && Player.Account.CurrentRoom.Slots[i].Player == Player)
                    Player.Account.CurrentRoom.Slots[i].LoadPlayer = Percent;

            WriteBuffer WB = new WriteBuffer();
            WB.Int(LoginUID);
            WB.Int(Percent);

            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                    Player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 842);
        }

        public void RoomMemberPing(Session Player, ReadBuffer RB)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.Int(Player.Account.CurrentRoom.PlayersInRoom());
            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                {
                    Player.Account.CurrentRoom.Slots[i].Player.Account.ms = (int)new Ping().Send(Player.Account.CurrentRoom.Slots[i].Player.Account.IPAddress.Substring(0, Player.Account.CurrentRoom.Slots[i].Player.Account.IPAddress.Length - 5)).RoundtripTime;

                    WB.Int(Player.Account.CurrentRoom.Slots[i].Player.Account.AccountID);
                    WB.Int(Player.Account.CurrentRoom.Slots[i].Player.Account.ms);//Ping //255
                }
            }
            for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
            {
                if (Player.Account.CurrentRoom.Slots[i].Active == true)
                    Player.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 838);
            }
        }
    }
}
