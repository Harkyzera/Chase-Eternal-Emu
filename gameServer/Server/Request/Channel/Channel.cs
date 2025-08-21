using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using libcomservice.Request.Server;
using System.Globalization;
using libcomservice.Request.Channel;

namespace libcomservice.REQUEST
{
    public class channel
    {
        public void ChannelList(Session PLAYER, ReadBuffer RB)
        {
            string[] channelName = new string[15];
            short[] channelType = new short[15];

            channelName[0] = "DUNGEON";
            channelName[1] = "GUILD";
            channelName[2] = "INDIGO";
            channelName[3] = "UNLIMITED";
            channelName[4] = "BEGINNER";
            channelName[5] = "ROOKIE";
            channelName[6] = "EXPERT";
            channelName[7] = "MASTER";
            channelName[8] = "SQUARE";
            channelName[9] = "GUILD_UNLIMITED";
            channelName[10] = "GUILD_MASTER";
            channelName[11] = "GUILD_EXPERT";
            channelName[12] = "GUILD_ROOKIE";
            channelName[13] = "GUILD_BEGINNER";
            channelName[14] = "AGIT";
            //channelName[15] = "AUTOMATCH";

            channelType[0] = 0;
            channelType[1] = 1;
            channelType[2] = 2;
            channelType[3] = 3;
            channelType[4] = 4;
            channelType[5] = 5;
            channelType[6] = 6;
            channelType[7] = 7;
            channelType[8] = 8;
            channelType[9] = 9;
            channelType[10] = 10;
            channelType[11] = 14;
            channelType[12] = 18;
            channelType[13] = 20;
            channelType[14] = 21;
            //channelType[15] = 22;

            WriteBuffer write = new WriteBuffer();
            write.Int(channelName.Length);
            for (int i = 0; i < channelName.Length; i++)
            {
                write.Int(i + 1);
                write.UNIString(channelName[i]);
                write.Short(300);
                write.Byte(0);
                write.Short(channelType[i]);
                write.Byte(0);
            }
            PLAYER.Session_Send(ZLibManager.EnterChannelCompress(write.GetBuffer()), 15);
        }

        public void CharSelectJoin(Session player, ReadBuffer reader)
        {
            HeroDungeon.MaterialInfo(player);
            userCalendar.WeeklyReward(player);
            userCalendar.MonthlyrewardList(player);
            userCalendar.MatchRankReward(player);
            userCalendar.LoadPoints(player);
            HeroDungeon.HeroDungeonInfo(player);

            player.PlayerRequest.NewCharCardInfo(player);
            player.PlayerRequest.VirtualCashRatioLimit(player);
            player.PlayerRequest.BadUserInfo(player);
            player.PlayerRequest.CollectionMission(player);
            player.PlayerRequest.HellTicketFreeMode(player);
            player.PlayerRequest.VipItemList(player);
            player.PlayerRequest.MissionPackList(player);
            //
            player.PlayerRequest.ItemTrade(player);
            player.PlayerRequest.ItemLevelPromotion(player);
            player.PlayerRequest.GPAttributesList(player);
            player.PlayerRequest.GPAttributesRandomList(player);
            player.PlayerRequest.ItemAttributeList(player);
            //

            //Events
            Events.EventoArcoIris(player);

            player.PlayerRequest.ServerTime(player);
        }

        public void EnterChannel(Session PLAYER, ReadBuffer RB)
        {
            PLAYER.Account.ChannelID = RB.Int();
            WriteBuffer WB = new WriteBuffer();

            WB.HexArray("00 00 00 00 00 59 23 DD F0 59 25 2F 6F");
            PLAYER.Session_Send(WB, 13);
            
            GameServer.List_Users.Add(PLAYER);
            PLAYER.Account.PlayerStatus = "LOBBY";
        }

        public void LeaveChannel(Session PLAYER, ReadBuffer RB)
        {            
            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);
            PLAYER.Session_Send(WB, 26);

            GameServer.List_Users.Remove(PLAYER);
            PLAYER.Account.PlayerStatus = "...";
        }

    }
}
