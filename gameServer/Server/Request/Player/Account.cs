using libcomservice.Request.Channel;
using libcomservice.Request.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.REQUEST
{
    internal class Account_Info
    {
        internal string Login;
        internal string Nickname = "";
        internal string Passwd;
        internal string IPAddress = "0.0.0.0";
        internal int ms = 0;//Player Ping
        internal string PlayerStatus = "...";
        internal int AccountID = 0;
        internal int NewBie = 0;
        internal int Online = 0;
        internal int ChannelID = 0;
        internal int AuthLevel = 0;
        internal int CashPoints = 0;
        internal int GamePoints = 0;
        internal int VirtualPoints = 0;
        internal int DiaryPoints = 1500;
        internal int LifeBonusPoints = 3;
        internal int InventorySize = 500;
        internal byte CurrentCharacter = 0;
        internal int iPlayedbeta = 0;
        internal Rooms CurrentRoom = null;
        internal int SquareID = -1;
        internal List<sCalendar> AttendancePoints = new List<sCalendar>();
    }
}
