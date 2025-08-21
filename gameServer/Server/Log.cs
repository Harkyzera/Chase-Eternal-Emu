using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Diagnostics;

namespace libcomservice
{
    public static class Log
    {
        public static bool Islog = false;
        public static void Start()
        {
            if (GameServer.Sql.Connected)
            {
                Console.WriteLine(@"DriverConnect() success. m_strDSN : FILEDSN={0}\odbc_stat.dsn", Directory.GetCurrentDirectory());
                Console.WriteLine("KSubThread::Run(), thread start.");
                Console.WriteLine("KSubThread::Run(), thread start.");
                Console.WriteLine("KSubThread::Run(), thread start.");
                Console.WriteLine("-- Feed Table Clear --");
                Console.WriteLine("Current Size : 0");
                Console.WriteLine("-- Print Feed Table --");
                Console.WriteLine("Item ID : 8880 , Feed Factor : 200");
                Console.WriteLine("Item ID : 12490 , Feed Factor : 150");
                Console.WriteLine("Item ID : 12520 , Feed Factor : 100");
                Console.WriteLine("Item ID : 38850 , Feed Factor : 3000");
                Console.WriteLine("Item ID : 38860 , Feed Factor : 6000");
                    Console.WriteLine("Feed Table size : 5");
                Console.WriteLine("--- Feed Table End ---");
                Console.WriteLine("-- Decrese Table Clear --");
                Console.WriteLine("Current Size : 0");
                Console.WriteLine("-- Print Decrese Satiation Table --");
                 Console.WriteLine("PlayTime : 5 , Decrese Factor : -10");
                 Console.WriteLine("PlayTime : 6 , Decrese Factor : -12");
                 Console.WriteLine("PlayTime : 7 , Decrese Factor : -14");
                 Console.WriteLine("PlayTime : 8 , Decrese Factor : -16");
                 Console.WriteLine("PlayTime : 9 , Decrese Factor : -18");
                 Console.WriteLine("PlayTime : 10 , Decrese Factor : -20");
                 Console.WriteLine("Minimum Decrese Minute : 5");
                Console.WriteLine("Maximum Decrese Minute : 10");
                Console.WriteLine("    Decrese Table size : 6");
                Console.WriteLine("--- Decrese Satiation Table End ---");
                 Console.WriteLine("MaxFeed Change from 0 to 6.000");
                Console.WriteLine("-- Panalty Table Clear --");
                Console.WriteLine("Current Size : 0");
                Console.WriteLine("-- Print Panalty Table --");
                 Console.WriteLine("Feed : 0 , Panalty Factor : 0");
                 Console.WriteLine("Feed : 200 , Panalty Factor : 0.5");
                 Console.WriteLine("Feed : 6000 , Panalty Factor : 1");
                    Console.WriteLine("Panalty size : 3");
                Console.WriteLine("--- Panalty Table End ---");
                Console.WriteLine("-- Assist Table Clear --");
                Console.WriteLine("Current Size : 0");
                Console.WriteLine("-- Print Assist Item Table --");
                 Console.WriteLine("Item ID : 8880 , Exp Factor : 1.3");
                 Console.WriteLine("Item ID : 38870 , Exp Factor : 1.5");
                Console.WriteLine(" Item ID : 38880 , Exp Factor : 1.5");
                Console.WriteLine("Assist Item size : 3");
                Console.WriteLine("--- Assist Item Table End ---");
                Console.WriteLine("-- PrintPromotionPanaltyTable --");
                Console.WriteLine("Promotion : 0, Panalty : 1");
                Console.WriteLine("Promotion : 1, Panalty : 0,8");
                Console.WriteLine("Promotion : 2, Panalty : 0,7");
                Console.WriteLine("--- Hatching Info --");
                Console.WriteLine("Egg ID : 43.510, Lv : 7, Hatching ID : 42.360");
                Console.WriteLine("Egg ID : 43.520, Lv : 7, Hatching ID : 38.820");
                Console.WriteLine("Egg ID : 43.530, Lv : 7, Hatching ID : 38.830");
                Console.WriteLine("Egg ID : 43.540, Lv : 7, Hatching ID : 43.120");
                Console.WriteLine("Egg ID : 78.500, Lv : 7, Hatching ID : 79.050\n\n\n");
                Console.WriteLine("checksum is added.");
                Console.WriteLine("checksum is added.\n\n");
                Console.WriteLine("Starting Lua Interpreter : ( Ctrl + z, Return ) To Terminate.");
                Console.WriteLine("");
                Console.WriteLine("Lua 5.0.2  Copyright (C) 1994-2004 Tecgraf, PUC-Rio");

            }
            else
            {
                Console.WriteLine(@"DriverConnect() Failed. m_strDSN : FILEDSN={0}\odbc_main.dsn", Directory.GetCurrentDirectory());
                Process.GetCurrentProcess().CloseMainWindow();
            }
        }

        public static void CheckLog(string LogStates)
        {
            if (LogStates == ">log(0)" | LogStates == "log(0)" | LogStates == ">>log(0)")
            {
                Console.WriteLine("Change LogLevel (from 0 to 2 ).");
                Log.Islog = true;
                Console.Write(">");
                CheckLog(Console.ReadLine());
            }
            else if (LogStates == ">^Z" | LogStates == "^Z" | LogStates == ">>^Z")
            {
                Process.GetCurrentProcess().CloseMainWindow();
            }
        }

        public static void Write(string text,params object[] args)
        {
            if (Log.Islog)
            {
                Console.WriteLine(text,args);
            }
        }

    }
}
