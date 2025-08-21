using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace libcomservice.Request
{
    public static class OnlinePlayers
    {
        public static void Playerisonline(int LoginUID, int Tipo)
        {
            DataSet Query = new DataSet();
            if (Tipo == 1)
            {
                Ultilize.DATA.Exec(Query, "UPDATE `accounts` SET `PlayerOnline` = '{0}' WHERE `LoginUID` = '{1}'", 1, LoginUID);
                Log.Write("LoginUID: {0} Online is server", LoginUID);
            }
            else if (Tipo == 0)
            {
                Ultilize.DATA.Exec(Query, "UPDATE `accounts` SET `PlayerOnline` = '{0}' WHERE `LoginUID` = '{1}'", 0, LoginUID);
                Log.Write("LoginUID: {0} offline is server", LoginUID);
            }
        }
    }
}
