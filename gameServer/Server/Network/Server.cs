using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.IO;
using Common;
using libcomservice.REQUEST;

namespace libcomservice
{
    public class InitServer
    {
        private TcpListener SERVER; 
        private int THREADS_AVAILABLES = 0;
        private int THREADS_RUNNING = 0;
        private int MAX_THREADS = 0;
        public void START_SERVER(string Address, int Port)
        {
            var LoadThreadsConfiguration = new TIniFile(string.Format(@"{0}\server_configurations.ini", Directory.GetCurrentDirectory()));
            MAX_THREADS = Convert.ToInt32(LoadThreadsConfiguration.Read("GameServer", "MaxPlayers"));
            THREADS_AVAILABLES = MAX_THREADS - 1;
            SERVER = new TcpListener(IPAddress.Parse(Address), Port);
            SERVER.Start();
            SERVER.Server.Listen(MAX_THREADS);
            try
            {
                ThreadPool.SetMaxThreads(MAX_THREADS, MAX_THREADS);
                SERVER.BeginAcceptTcpClient(ACCEPT_CONNECTION, 0);
            }
            catch (Exception ex)
            {
                Log.Write("{0} \n {1}", ex.Message, ex.StackTrace);
            }
        }

        public void ACCEPT_CONNECTION(IAsyncResult RESULT)
        {
            TcpClient CLIENT = SERVER.EndAcceptTcpClient(RESULT);
            try
            {
                if (THREADS_AVAILABLES <= 5)
                    return;
                THREADS_RUNNING += 1;
                THREADS_AVAILABLES -= 1;
                Session SESSIONS = new Session();
                SESSIONS.Config_Session(SERVER,CLIENT);
                ThreadPool.QueueUserWorkItem(SESSIONS.Session_Create);
                SERVER.BeginAcceptTcpClient(ACCEPT_CONNECTION, null);
            }
            catch
            {
                Log.Write("clog : KTRUser::KSkTRUser::OnClientFailedConnection(),{0}-{1}-{2}.", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);                
            }                            
        }

    }
}
