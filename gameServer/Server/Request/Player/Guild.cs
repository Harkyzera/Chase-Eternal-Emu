using libcomservice.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.Request.Player
{
    internal struct PlayerGuild
    {
        public int guildidid;
        public string guildimage;
        public string guildname;
    }

    public class Guild
    {
        internal PlayerGuild userGuild = new PlayerGuild();

        public void LoadGuild(Session player)
        {
            Querys.Execute_GetGuildInfo(player);
        }
    }
}
