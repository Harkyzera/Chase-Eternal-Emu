using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Common;
using libcomservice.Data;

namespace libcomservice.REQUEST
{
    public struct Servers
    {
        public int Id;
        public int UserNum;
        public string ServerIP;
        public short ServerPort;
        public int ServerPart;
        public string ServerName;
        public string ServerDesc;
        public int MaxNum;
        public int ExtraFlag;
        public int ServerType;
    }

    public class SERVER_LIST
    {
        public Servers[] List;

        public SERVER_LIST()
        {
            Querys.Execute_ListServers(this);
        }

        public void Send_List(Session PLAYER)
        {
            WRITE_BUFFER WB = new WRITE_BUFFER();
            WB.WRITE_BUFFER_INTEGER(List.Length);
            for (int i = 0; i < List.Length; i++)
            {
                WB.WRITE_BUFFER_INTEGER(i + 1);
                WB.WRITE_BUFFER_INTEGER(i + 1);
                WB.WRITE_BUFFER_UNICODE_STRING(List[i].ServerName);
                WB.WRITE_BUFFER_STRING(List[i].ServerIP);
                WB.WRITE_BUFFER_SHORT(List[i].ServerPort);
                WB.WRITE_BUFFER_INTEGER(List[i].UserNum);
                WB.WRITE_BUFFER_INTEGER(List[i].MaxNum);
                WB.WRITE_BUFFER_INTEGER(List[i].ExtraFlag);
                WB.WRITE_BUFFER_INTEGER(-1);
                WB.WRITE_BUFFER_INTEGER(-1);
                WB.WRITE_BUFFER_STRING(List[i].ServerIP);
                WB.WRITE_BUFFER_UNICODE_STRING(List[i].ServerDesc);
                WB.WRITE_BUFFER_INTEGER(List[i].ServerType);
            }
            PLAYER.SESSION_SEND(WB.GET_BUFFER(), 4);
        }
    }
}
