using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using System.Data;
using libcomservice.Game;
using libcomservice.Data;
using libcomservice.Request.Player;
using System.Net.NetworkInformation;

namespace libcomservice.REQUEST
{
    public class Verify_Account
    {   
        public void Login(Session player,ReadBuffer reader)
        {
            string Login = reader.String();
            string Passwd = reader.String();
            try
            {
                Querys.Execute_VerifyAccount(player, Login, Passwd);
                if (player.Account.AuthLevel == -1)
                {
                    ifAccountBan(player);
                    return;
                }
                if (player.Account.Login != null)
                {
                    //Flags.Playerisonline(player.Account.AccountID, 1);

                    player.Account.IPAddress = player.Client.Client.LocalEndPoint.ToString();
                    player.Account.ms = (int)new Ping().Send(player.Account.IPAddress.Substring(0, player.Account.IPAddress.Length - 5)).RoundtripTime;

                    WriteBuffer WB = new WriteBuffer();
                    Log.Write("clog : KTRUser::KSkTRUser::OnClientLoginOK({0}), {1}-{2}-{3}.", Login, DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
                    player.Inventory.GetInventoryInfo(player);
                    Log.Write("clog : KTRUser::KSkTRUser::OnGetInventoryInfo.");
                    player.Characters.LoadCharacters(player.Account.Login, player.Account.AccountID);
                    Log.Write("clog : KTRUser::KSkTRUser::OnLoadCharacters.");
                    if (player.Characters.MyCharacters.Length == 0)
                    {
                        WB.UNIString(player.Account.Login);
                        WB.UNIString(player.Account.Nickname);
                        WB.Byte(1);
                        player.Session_Send(WB, 3);
                        return;
                    }
                    Log.Write("clog : KTRUser::KSkTRUser::OnCheckCharsLength.");

                    player.GuildInfo.LoadGuild(player);
                    Log.Write("clog : KTRUser::KSkTRUser::OnLoadGuild.");
                    player.StagesCount.LoadStages(player);
                    Log.Write("clog : KTRUser::KSkTRUser::OnLoadStage.");
                    //player.userQuests.LoadQuests(player);
                    player.userPet.LoadPets(player.Account.AccountID);
                    Log.Write("clog : KTRUser::KSkTRUser::OnLoadPets.");
                    //player.PLetter.LoadLetter(player.Account.AccountID);

                    player.PlayerRequest.exptable(player);
                    Log.Write("clog : KTRUser::KSkTRUser::OnExpTable");
                    player.Inventory.SendInventory(player);
                    Log.Write("clog : KTRUser::KSkTRUser::OnSendInventory");

                    WB.UNIString(player.Account.Login);
                    WB.UNIString(player.Account.Nickname);
                    WB.Byte(0);
                    WB.Int(player.Account.GamePoints);
                    WB.HexArray("00 00 00 00 48 00 00 00");
                    WB.Boolean(false);//m_bMale
                    WB.WriteIP(player.Account.IPAddress.Substring(0, player.Account.IPAddress.Length - 5));//User IP
                    WB.Int(0);//Player Account Id
                    WB.Int(0);
                    WB.Int(0);
                    WB.Int(0);//Player Guild Id
                    WB.Byte(255);
                    WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 64 00 00");

                    Serializables.Write_Verify_Characters(player, WB);

                    WB.Short(GameServer.SecondPort);
                    WB.Int(player.Account.AccountID);
                    WB.UNIString(GameServer.ServerName);

                    WB.Int(1);//m_iSessionInfo
                    WB.Int(1);//m_vecMsg
                    WB.UNIString(GameServer.WelcomeMSG);//m_dwMsg

                    Serializables.Write_StagesInfo(WB, player);

                    WB.HexArray("13 0B 75 8D");//m_nConnectType
                    Serializables.Write_Quests(player, WB);

                    WB.Int(GameServer.ServerType);
                    WB.HexArray("00 00 00 00 00 5A");//m_iRP
                    WB.HexArray("00 00 00 00");//m_iRPRank
                    WB.HexArray("00 80");//m_dwAuthType
                    WB.HexArray("00 00 00 00 00 00 00 00");

                    WB.UNIString("MsgServer_05");
                    WB.String(GameServer.IP);
                    WB.Short(9300);
                    WB.Int(292);
                    WB.Int(0);
                    WB.Int(0);
                    WB.Int(-1);
                    WB.Int(-1);
                    WB.String(GameServer.IP);
                    WB.HexArray("00 00 00 00");
                    WB.HexArray("00 00 00 00");
                    WB.HexArray("03 57 F1 73 AC 57 F1 73 AC 00 00 00 00");
                    WB.Int(player.userPet.Pets.Count);
                    for (int x = 0; x < player.userPet.Pets.Count; x++)
                    {
                        WB.Int(1);
                        WB.Int(player.userPet.Pets[x].PetUID);
                        WB.Int(1);
                        WB.Int(player.userPet.Pets[x].PetUID);
                        WB.Int(player.userPet.Pets[x].PetID);
                        WB.UNIString(player.userPet.Pets[x].PetName);
                        WB.HexArray("00 00 00 03 00 00 00 00 7F 01 00 00 00 64 02 00 00 00 64 00 00 00 7F 00 00 00 02 00 FF FF FF FF 00 00 03 BE 00 00 03 BE");
                        //00 00 00 01 00 0D DF 22 00 00 00 01 35 62 6E 90 00 00 00 00 01 00 0D DF 22 00 00 00 01 35 62 6E 90 00 
                        if (player.userPet.Pets[x].Atk0 > 0)
                        {
                            WB.Int(1);
                            WB.Int(player.userPet.Pets[x].Atk0);
                            WB.Int(1);
                            WB.Int(player.userPet.Pets[x].Atk0);
                            WB.Byte(0);
                        }
                        else
                        {
                            WB.Int(0);
                        }
                        if (player.userPet.Pets[x].Atk1 > 0)
                        {
                            WB.Int(1);
                            WB.Int(player.userPet.Pets[x].Atk1);
                            WB.Int(1);
                            WB.Int(player.userPet.Pets[x].Atk1);
                            WB.Byte(0);
                        }
                        else
                        {
                            WB.Int(0);
                        }
                        WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 FF FF");
                    }
                    WB.HexArray("00 00 00 00");
                    WB.Boolean(false);
                    WB.Int(player.Account.InventorySize);
                    WB.Int(0);
                    WB.Int(player.Account.LifeBonusPoints);
                    WB.HexArray("00 00 00 00 00 01 00 00 00 01 61 D0 B2 C0 00 64 7E EE E2 C0 07 E7 10 6B 7C 92 A0 00 00 00 00 A4 72 93 E0 57 EF 5E F0 00 00 00 00");
                    WB.Int(19);
                    for (int i = 0; i < 19; i++)
                    {
                        WB.Int(i);
                        WB.Int(i);
                        WB.HexArray("00 00 00 00 00 00 00 00 00 00");//Unk
                    }
                    WB.Int(player.userGacha.SRCount);

                    WB.Int(player.userGacha.SRLocation);
                    WB.UInt(player.userGacha.Pet);

                    //WB.Int(player.userGacha.SRLocation2);
                    //WB.UInt(player.userGacha.Pet2);

                    WB.Int(400);//Unk
                    WB.Byte(0);//player.Account.NewBie
                    player.Session_Send(WB, 3);

                    player.Shop.SendMyVirtualCash(player);
                    player.PlayerRequest.ServerTime(player);
                    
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
                            Write.Int(0);
                            Write.UInt(player.Characters.MyCharacters[i].CoordiEquips[j].ItemUID);
                            Write.HexArray("00 02 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                        }
                    }

                    player.Session_Send(Write, 862);
                    Log.Write("clog : KTRUser::KSkTRUser::OnVerifyAccount OK!");
                    //SendItemsBeta(player);
                }
                else
                {
                    WriteBuffer WB = new WriteBuffer();
                    Log.Write("clog : KTRUser::KSkTRUser::OnClientLoginFail().");
                    WB.UNIString(player.Account.Login);
                    WB.UNIString(player.Account.Nickname);
                    WB.Byte(1);
                    player.Session_Send(WB, 3);
                }
            }
            catch(Exception Ex)
            {
                Log.Write("{0} \n\n {1}",Ex.Message,Ex.StackTrace);
            }
        }

        public void ifAccountBan(Session Player)
        {
            WriteBuffer Write = new WriteBuffer();
            Write.Int(0);
            Write.UNIString(Player.Account.Login);
            Write.HexArray("00 00 00 00 05 00 11 3E 0F 28 04 1B 40 40 04 1B 77 01 31 5D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FD 00 00 00 64 01 7C 00 00 00 00 D1 C0 00 03 53 29 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 29 00 00 00 07 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 08 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 09 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 0A 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 0B 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 0C 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 0D 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 0E 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 0F 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 10 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 11 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 12 00 00 00 01 01 00 00 00 00 00 00 00 00 00 00 13 00 00 00 01 07 00 00 01 00 00 00 00 00 00 00 14 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 15 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 16 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 17 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 18 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 19 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 1A 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 1B 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 1E 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 24 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 27 00 00 00 01 03 00 00 00 00 00 00 00 00 00 00 28 00 00 00 01 03 00 00 00 00 01 00 00 00 00 00 29 00 00 00 01 03 00 00 00 00 01 00 00 00 00 00 2A 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 2B 00 00 00 01 03 00 00 00 00 01 00 00 00 00 00 2C 00 00 00 01 03 00 00 00 00 01 00 00 00 00 00 2D 00 00 00 01 03 00 00 00 00 01 00 00 00 00 00 2E 00 00 00 01 03 00 00 00 00 01 00 00 00 00 00 2F 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 30 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 31 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 32 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 33 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 34 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 35 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 36 00 00 00 01 07 00 00 01 00 02 00 00 00 00 00 38 00 00 00 01 06 00 00 00 00 02 00 00 00 00 00 3E 00 00 00 01 01 00 00 01 00 00 00 00 0F 3C 08 8D 00 00 00 00 EC 46 08 8D 40 64 02 52 A2 00 7E E0 00 00 00 80 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 56 AD 8F E4 56 D3 E8 74 00 00 00 00 00 00 00 00 00 00 00 00 01 11 40 7E EE 00 00 00 00 40 64 02 52 A2 3C 7E E0 01 01 00 00 00 01 61 D0 B2 C0 FF 08 FF FF FF BC 02 50 EF C4 08 8D 11 00 00 00 00 00 7E EE A2 00 00 00 00 C0 00 00 00 00 00 00 00 00 00 00 00 04 7E F4 BA 01 00 00 00 00 00 00 00 00 00 00 00 00 11 34 08 8D FD FD 00 59 44 DD 32 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 01 29 00 7C 90 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01");
            Player.Session_Send(Write, 3);
        }

        public void SendItemsBeta(Session Player)
        {
            if (Player.Account.iPlayedbeta == 1)
            {
                WriteBuffer Write = new WriteBuffer();
                Write.HexArray("00 00 00 00 00 00 00 00 00 06 DF BA 01");//00 00 00 02 00 05 06 CC 00 00 00 00 03 83 85 84 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 00 00 00 1E 00 00 00 00 00 00 00 00 5A 37 33 E0 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 0F 44 5C 00 00 00 00 03 83 85 85 00 00 00 05 00 00 00 05 00 02 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 07 D0");
                Write.Int(11);

                writepp(Player, Write, 102030, 200);
                writepp(Player, Write, 42410, -1);
                writepp(Player, Write, 169520, -1);
                writepp(Player, Write, 99600, -1);
                writepp(Player, Write, 1000570, -1);
                writepp(Player, Write, 779710, -1);
                writepp(Player, Write, 42220, -1);
                writepp(Player, Write, 82050, -1);
                writepp(Player, Write, 1196380, -1);
                writepp(Player, Write, 1522340, -1);
                writepp(Player, Write, 10599870, -1);

                Write.HexArray("00 00 00 00 00 00 07 D0");

                Player.Session_Send(Write, 1293);
               // Querys.Execute_NoBeta(Player.Account.AccountID);
                Player.Inventory.SendInventory(Player);
            }
        }

        private void writepp(Session Player, WriteBuffer Write, uint id, int quantity)
        {
            Write.UInt(id);
            Write.Int(0);
            Write.UInt(Player.Inventory.GetUID());
            Write.Int(quantity);
            Write.Int(quantity);
            Write.HexArray("00 00 00 00 00 00 00 00 00 1E 00 00 00 00 00 00 00 00 5A 37 33 E0 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00");

            Player.Inventory.AddItem(Player.Account.Login, id, quantity, Player.Inventory.GetUID());
        }

    }
}
