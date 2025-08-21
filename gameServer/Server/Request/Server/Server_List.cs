using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Common;

namespace libcomservice.REQUEST
{
    public struct Servers
    {
        public int Id;
        public int UserNum;
        public string ServerIP;
        public ushort ServerPort;
        public int ServerPart;
        public string ServerName;
        public int MaxNum;
        public int ExtraFlag;
        public string ServerDesc;
        public int ServerType;
        public static string UDPRelayIP;
        public static short UDPRelayPort;
        public static string TCPRelayIP;
        public static short TCPRelayPort;
    }    

    public static class Server_List
    {
        public static Servers[] List;
        public static void LoadServerList()
        {
            DataSet db_Acess = new DataSet();
             GameServer.Sql.Exec(db_Acess, "SELECT * FROM ConnectStatusDB");
            List = new Servers[db_Acess.Tables[0].Rows.Count];
            for (int i = 0; i < db_Acess.Tables[0].Rows.Count; i++)
            {
                List[i].Id = Convert.ToInt32(db_Acess.Tables[0].Rows[i]["NO"].ToString());
                List[i].UserNum = Convert.ToInt32(db_Acess.Tables[0].Rows[i]["UserNum"].ToString());
                List[i].ServerIP = db_Acess.Tables[0].Rows[i]["ServerIP"].ToString();
                List[i].ServerPort = Convert.ToUInt16(db_Acess.Tables[0].Rows[i]["ServerPort"].ToString());
                List[i].ServerPart = Convert.ToInt32(db_Acess.Tables[0].Rows[i]["ServerPart"].ToString());
                List[i].ExtraFlag = Convert.ToInt32(db_Acess.Tables[0].Rows[i]["ExtraFlag"].ToString());
                List[i].MaxNum = Convert.ToInt32(db_Acess.Tables[0].Rows[i]["MaxNum"].ToString());
                List[i].ServerName = db_Acess.Tables[0].Rows[i]["ServerName"].ToString();
                List[i].ServerDesc = "GremoryServer Test";//db_Acess.Tables[0].Rows[i]["Desc"].ToString();
                List[i].ServerType = Convert.ToInt32(db_Acess.Tables[0].Rows[i]["ServerCode"].ToString());
            }
        }
    }
}
