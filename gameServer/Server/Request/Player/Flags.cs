using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace libcomservice.Request.Player
{
    internal static class Flags
    {
        internal static void Playerisonline(int LoginUID, int Tipo)
        {
            DataSet Query = new DataSet();
            if (Tipo == 1)
            {
                DataSet q0 = new DataSet();
                GameServer.Sql.Exec(q0, "SELECT UserNum FROM ConnectStatusDB WHERE NO = '1'");

                DataSet q1 = new DataSet();
                GameServer.Sql.Exec(q1, "UPDATE   ConnectStatusDB SET  UserNum = '{0}' WHERE NO = '1'", Convert.ToInt32(q0.Tables[0].Rows[0]["UserNum"].ToString()) + 1);
            }
            else if (Tipo == 0)
            {
                DataSet q0 = new DataSet();
                GameServer.Sql.Exec(q0, "SELECT UserNum FROM ConnectStatusDB WHERE NO = '1'");

                DataSet q1 = new DataSet();
                GameServer.Sql.Exec(q1, "UPDATE   ConnectStatusDB SET  UserNum = '{0}' WHERE NO = '1'", Convert.ToInt32(q0.Tables[0].Rows[0]["UserNum"].ToString()) - 1);
            }            
        }
    }
}
