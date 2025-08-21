using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using System.Data;
using libcomservice.Data;
using libcomservice.Request;
using System.Security.Cryptography;
using System.IO;

namespace libcomservice.REQUEST
{
    public class VERIFY_ACCOUNT
    {
        //1 Nada só fecha
        //2 Wtf nao faz nada
        //3 Incorrect Login or Password
        //4 Failed Autorized Gash
        //5 Your Game Client has not been updated to the last version.
        //6 Failed Autorized Gash
        //7 Incorrect Login or Password
        //8 Failed Autorized Gash
        //9 Incorrect Login or Password
        //10 Incorrect Login or Password
        //11 Incorrect Login or Password
        //12 Incorrect Login or Password
        //13 [Notice] Grand Chase is designed for players ages 7  and up. Cannot connect to the game
        //14 Acess Bloqued 
        //15 Your Game Client has not been updated to the last version.
        //16 "Message Erro In Korean"
        //17 the Connection has timed out. The server is not responding.
        //18 게임 클라이언트를 닫으시고, Bean Fun통해서 접속해주세요.
        //19 게임 클라이언트를 닫으시고, Bean Fun통해서 접속해주세요.        
        private string MarksURL = "http://www.grandchasereborn.com/GuildMarks/";

        public void Login(Session PLAYER, READ_BUFFER RB)
        {
            try
            {
                PLAYER.ACC_INFO.Login = RB.String();
                PLAYER.ACC_INFO.Passwd = RB.String();

                WRITE_BUFFER WB = new WRITE_BUFFER();

                Log.Write("clog : KTRUser::KSkTRUser::CheckLogin::User {0} and Passwd {1}", PLAYER.ACC_INFO.Login, PLAYER.ACC_INFO.Passwd);
                int Login_Acess = Querys.Execute_VerifyAccount(PLAYER, PLAYER.ACC_INFO.Login, PLAYER.ACC_INFO.Passwd);
                if (Login_Acess == 0)
                {
                    SERVER_LIST Servers = new SERVER_LIST();
                    Servers.Send_List(PLAYER);
                    PLAYER.REQUEST.NewsFromChannel(PLAYER, RB);
                    PLAYER.REQUEST.HandlerClientContents(PLAYER, RB);
                    PLAYER.REQUEST.SocketTablesInfo(PLAYER, RB);
                    PLAYER.REQUEST.CashBack(PLAYER, RB);

                    Log.Write("clog : KTRUser::KSkTRUser::OnClientLoginOK(), {0}-{1}-{2}.", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
                }
                WB.WRITE_BUFFER_INTEGER(Login_Acess);
                WB.WRITE_BUFFER_UNICODE_STRING(PLAYER.ACC_INFO.Login);
                WB.WRITE_BUFFER_STRING(PLAYER.ACC_INFO.Passwd);
                WB.WRITE_BUFFER_HEX_ARRAY("00 00 00 00 00 14 00 8E A7 C5 01 00 00 00 00 00 00 02 4B 52 00 05 A3 BD 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 03 00 00 00 00 00 00 00 00 00 00 00 00");
                WB.WRITE_BUFFER_UNICODE_STRING(MarksURL);
                WB.WRITE_BUFFER_HEX_ARRAY("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 03 00 00 00 00 00 00 00 00 64 01 00 00 00 00 00 00 00 64 02 00 00 00 00 00 00 00 64 01 BF 80 00 00 FC 04 97 FF 00 00 00 00 00 00 00 00 00 00 00 00 00");

                PLAYER.SESSION_SEND(WB.GET_BUFFER(), 3);
            }
            catch (Exception Ex)
            {
                Log.Write("{0} \n\n {1}", Ex.Message, Ex.StackTrace);
            }
        }

        private string CalculateMD5(string entrada)
        {
            MD5 md5 = System.Security.Cryptography.MD5.Create();

            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(entrada);

            byte[] hash = md5.ComputeHash(inputBytes);

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < hash.Length; i++)
            {

                sb.Append(hash[i].ToString("X2"));

            }

            return sb.ToString();
        }

    }
}
