using libcomservice.REQUEST;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.Network
{
    internal static class SessionManager
    {
        internal static void Session_Destroy(Session player)
        {
            if (player.Account.CurrentRoom != null)
            {
                lobby.ProcessExit(player);
            }
            Log.Write("clog : KTRUserManager::Tick(), {0}-{1}-{2}. {3}:{4}:{5}, Delete User : {6}", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Second, DateTime.Now.Minute, DateTime.Now.Hour, player.Account.AccountID);
            GameServer.List_Users.Remove(player);            
        }
    }
}
