using System;
using Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using libcomservice.Game;
using libcomservice.Request.GameMaster;
using libcomservice.Data;

namespace libcomservice.REQUEST
{
    public class cChat
    {
        public void LeagueOFArena(Session player,string text)
        {
            SendText(player, 1, text,"Servidor");
        }

        public void SendKillingSpree(Session player, string text)
        {
            Commands.Command_KillingSpree(player, text);
        }

        private void SendText(Session PLAYER, int ID , String Text, string Nick = null)
        {
            if (Text.Substring(0, 1) == "$")
            {
                GameMasterCommands(Text, PLAYER);
                return;
            }            
            WriteBuffer WB = new WriteBuffer();
            WB.Byte(1);
            if (Nick != null)
                WB.Int(0);
            else
                WB.Int(PLAYER.Account.AccountID);

            if (Nick != null)
                WB.UNIString(Nick);
            else
                WB.UNIString(PLAYER.Account.Nickname);

            WB.Int(0);
            WB.Int(0);
            WB.Int(-1);
            WB.UNIString(Text);
            WB.Int(0);
            WB.Int(0);

            if (ID == 0)
            {
                for (int i = 0; i < GameServer.List_Users.Count; i++)
                {
                    if (GameServer.List_Users[i].Account.ChannelID != PLAYER.Account.ChannelID)
                    {
                        continue;
                    }
                    GameServer.List_Users[i].Session_Send(WB, 7);
                }
            }

            if (ID == 1)
            {
                for (int i = 0; i < PLAYER.Account.CurrentRoom.MaxPlayers; i++)
                    if(PLAYER.Account.CurrentRoom.Slots[i].Active == true)
                        PLAYER.Account.CurrentRoom.Slots[i].Player.Session_Send(WB, 7);
            }
            if (ID == 2)
            {
                PLAYER.Session_Send(WB, 7);
            }
            if (ID == 4)
            {
                for (int i = 0; i < GameServer.SquaresList[PLAYER.Account.SquareID].PlayersList.Count; i++)
                {
                    GameServer.SquaresList[PLAYER.Account.SquareID].PlayersList[i].Session_Send(WB, 332);
                }
            }
            if (Text.Substring(0, 1) == "/")
            {
                PlayerCommands(Text, PLAYER);
            }
        }

        public void OnChat(Session PLAYER, ReadBuffer RB)
        {
            //0: Lobby
            //1: ROOM
            //2: GMCommand
            //3: Event
            //4: Square

            RB.Jump(1);
            RB.Jump(4);
            string ServerName = RB.UNIString();
            RB.Jump(4);
            RB.Jump(4);
            RB.Jump(4);
            string text = RB.UNIString();

            if (PLAYER.Account.PlayerStatus == "LOBBY")
                SendText(PLAYER, 0, text);
            if (PLAYER.Account.PlayerStatus == "ROOM")
                SendText(PLAYER, 1, text);
            if (PLAYER.Account.SquareID != -1)
                SendText(PLAYER, 4, text);
        }

        private void PlayerCommands(string Text, Session Player)
        {
            if (Text == "/obter pings")
            {
                if (Player.Account.PlayerStatus == "ROOM")
                {
                    SendText(Player, 1, " Listando Pings dos Jogadores.", "Servidor");
                    for (int i = 0; i < Player.Account.CurrentRoom.MaxPlayers; i++)
                    {
                        if (Player.Account.CurrentRoom.Slots[i].Active == true)
                        {                            
                            SendText(Player, 1, string.Format("\n {0} / {1}ms.", Player.Account.CurrentRoom.Slots[i].Player.Account.Nickname, Player.Account.CurrentRoom.Slots[i].Player.Account.ms+5), "Servidor");
                        }
                    }                    
                }
            }
            if (Text == "/Mod pumpkin")
            {
                if (Player.Account.PlayerStatus == "ROOM")
                {
                    if (Player.Account.CurrentRoom.MatchMode == 0)
                    {
                        if (Player.Account.CurrentRoom.FindLeader() == Player)
                        {
                            Commands.Command_ChangeMode(Player, 10, 37, 0);
                            SendText(Player, 1, " Voce entrou no modo Quebre a Abobora, divirta-se!", "Servidor");
                        }
                    }
                }
            }
            if (Text == "/Expedicao")
            {
                if (Player.Account.PlayerStatus == "ROOM")
                {
                    if (Player.Account.CurrentRoom.FindLeader() == Player)
                    {
                        Commands.Command_ChangeMode(Player, 6, 28, 0);
                        SendText(Player, 1, " Voce Entrou no Modo Expediçao!", "Servidor");
                    }
                }

            }
            if (Text == "/Time")
            {
                Player.PlayerRequest.ServerTime(Player);
            }
            if (Text == "/Bonecos")
            {
                if (Player.Account.PlayerStatus == "ROOM")
                {
                    if (Player.Account.CurrentRoom.FindLeader() == Player)
                    {
                        Commands.Command_ChangeMode(Player, 7, 29, 0);
                        SendText(Player, 1, " Destrua os Bonecos!", "Servidor");
                    }

                }
            }
            if (Text == "/Minigame")
            {
                if (Player.Account.PlayerStatus == "ROOM")
                {
                    if (Player.Account.CurrentRoom.FindLeader() == Player)
                    {
                        Commands.Command_ChangeMode(Player, 9, 35, 0);
                        SendText(Player, 1, " Minigame BUTTERFRY!", "Servidor");
                    }
                }
            }
            if (Text == "/Coliseu")
            {
                //MATH = 7
                //GM = 29
                if (Player.Account.PlayerStatus == "ROOM")
                {
                    if (Player.Account.CurrentRoom.FindLeader() == Player)
                    {
                        Commands.Command_ChangeMode(Player, 3, 6, 7);
                        SendText(Player, 1, " Voce Entrou no Modo Coliseu! se Prepare!", "Servidor");
                    }
                }
            }
            if (Text == "/Next Mod")
            {
                if (Player.Account.PlayerStatus == "ROOM")
                {
                    if (Player.Account.CurrentRoom.FindLeader() == Player)
                    {
                        int newMatch = Player.Account.CurrentRoom.MatchMode+1;
                        Commands.Command_ChangeMode(Player, newMatch, 1, 0);
                        SendText(Player, 1, string.Format(" Next Mod! id{0}",newMatch), "Servidor");
                    }
                }
            }
            if (Text == "/Clear Mod")
            {
                if (Player.Account.PlayerStatus == "ROOM")
                {
                    if (Player.Account.CurrentRoom.FindLeader() == Player)
                    {
                        Commands.Command_ChangeMode(Player, 0, 1, 0);
                    }
                }
            }
        }

        private void GameMasterCommands(string Text, Session Player)
        {
            //Checa se o Player é Moderador
            if (Player.Account.AuthLevel == 3)
            {
                if (Text == "$forcestart")
                {
                    lobby.SendStartGame(Player);
                }
                if (Text == string.Format("$addgp{0}", Commands.StringDivide(Text, 6)))
                {
                    Player.Account.GamePoints += Convert.ToInt32(Commands.StringDivide(Text, 6));
                }
                if (Text == string.Format("$ban {0}", Commands.StringDivide(Text, 5)))
                {
                    Querys.Execute_BanMember(Commands.StringDivide(Text, 5));
                }
                if (Text == string.Format("$!{0}", Commands.StringDivide(Text, 2)))
                {
                    Commands.Command_SignBoard(Player, string.Format("{0}:{1}", Player.Account.Nickname, Commands.StringDivide(Text, 2)));
                }
                if (Text == string.Format("$additem {0}", Commands.StringDivide(Text, 9)))
                {
                    Commands.Command_AddItem(Player, Commands.StringDivide(Text, 9));
                }

            }
        }
    }
}