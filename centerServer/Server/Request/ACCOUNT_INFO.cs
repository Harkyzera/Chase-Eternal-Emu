using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace libcomservice.REQUEST
{
    public class ACCOUNT_INFO
    {
        public int AuthLevel = 0;
        public int LoginUID;
        public int isOnline = 0;
        public string Login;
        public string Passwd;
        public string IPAddress = "0.0.0.0";
    }
}
