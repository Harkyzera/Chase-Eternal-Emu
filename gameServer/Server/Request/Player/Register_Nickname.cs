using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using System.Data;

namespace libcomservice.REQUEST
{
    public class Nick_Manager
    {
        public void Register(Session PLAYER, ReadBuffer RB)
        {
            string userNickname = RB.UNIString();

            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT * FROM NickNames  WHERE nick = '{0}'", userNickname);
            if (Query.Tables[0].Rows.Count == 0)
            {
                WriteBuffer WB = new WriteBuffer();
                WB.Int(0);
                WB.String(userNickname);
                PLAYER.Session_Send(WB, 135);

                DataSet DBAcess = new DataSet();
                GameServer.Sql.Exec(DBAcess, "INSERT INTO NickNames(Login,nick) VALUES('{0}','{1}')", PLAYER.Account.Login, userNickname);
            }
            else
            {
                WriteBuffer WB = new WriteBuffer();
                WB.HexArray("FF FF FF FD 00 00 00 00");
                PLAYER.Session_Send(WB, 135);
            }
        }
    }
}
