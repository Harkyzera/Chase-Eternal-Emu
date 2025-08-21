using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using libcomservice.REQUEST;
using System.IO;
using libcomservice.Request.Events;
using libcomservice.Data;
using libcomservice.GameInf;

namespace libcomservice
{
    public static class GameServer
    {        
        internal static Database Sql;
        internal static Dictionary<ushort, Rooms> List_Rooms;
        internal static List<Session> List_Users;
        internal static List<SquareInfo> SquaresList = new List<SquareInfo>();
        internal static List<GuildInfo> GuildList = new List<GuildInfo>();
        public static string IP = "10.65.61.2";
        public static short SecondPort = 9401;
        public const int ServerType = 0;
        public const string ServerName = "Grand Chase";
        public const string WelcomeMSG = "Ué";

        public static void ConfigServer()
        {            
            List_Rooms = new Dictionary<ushort, Rooms>();
            List_Users = new List<Session>();
            LoadConfigurations();
            LoadSquareList();
            LoadGuildList();
            Package_sInfo.LoadPackage_sInfo();
        }

        private static void LoadGuildList()
        {
            Querys.Execute_VerifyGuilds();
        }

        public static void AddGuild(int id, string mark, string name, string master, string create, int points, string url, string descryption)
        {
            GuildList.Add(
                new GuildInfo()
                {
                    Id = id,
                    Mark = mark,
                    Name = name,
                    Master = master,
                    Created = DateTime.Parse(create),
                    Points = points,
                    Url = url,
                    Descryption = descryption,
                    Members = new List<Member>()
                }
                );
            Querys.Execute_SelectMembersforGuilds(id);
        }

        public static void AddMember(int GuildPosition, string playerlogin, int playerid)
        {
            GuildList[GuildPosition].Members.Add
                (
                    new Member() 
                    { 
                        Nick = playerlogin,
                        PlayerID = playerid,
                        GuildId = GuildList[GuildPosition].Id
                    }
                );            
        }

        private static void LoadSquareList()
        {
            SquaresList.Add(
                new SquareInfo()
                {
                    ServerName = "Grand Chase",
                    ServerIP = GameServer.IP,
                    MaxPlayers = 50,
                    PlayersList = new List<Session>()
                }
                );

            SquaresList.Add(
                new SquareInfo()
                {
                    ServerName = "Grand Chase II",
                    ServerIP = GameServer.IP,
                    MaxPlayers = 50,
                    PlayersList = new List<Session>()
                }
                );
        }

        private static void LoadConfigurations()
        {
            try
            {
                var IniConfigurator = new TIniFile(string.Format(@"{0}\server_configurations.ini", Directory.GetCurrentDirectory()));
                IP = IniConfigurator.Read("GameServer", "IP");
                SecondPort = Convert.ToInt16(IniConfigurator.Read("GameServer", "Second_Port"));

                var Ini_DBConfigurator = new TIniFile(string.Format(@"{0}\odbc.dsn", Directory.GetCurrentDirectory()));
                Sql = new Database
                    (
                        Ini_DBConfigurator.Read("ODBC", "SERVER"),
                        Ini_DBConfigurator.Read("ODBC", "DATABASE"),
                        Ini_DBConfigurator.Read("ODBC", "UID"),
                        Ini_DBConfigurator.Read("ODBC", "PWD")
                    );
            }
            catch (Exception ex)
            {
                Console.WriteLine("{0}\n{1}", ex.Message, ex.Source);
            }
        }
    }
}
