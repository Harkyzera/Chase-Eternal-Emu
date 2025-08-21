using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;


namespace libcomservice.Request.Channel
{


    public struct ItemLetter
    {
        public uint ItemID;
        public uint ItemUID;
        public int Quantity;
        public int Period;
    }

    public struct Letter
    {
        public int letterId;
        public string Message;
        public List<ItemLetter> Itens;
    }

    public class LetterBox
    {
        public Letter[] LetterInfo;

        public void LoadLetter(int accountid)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT * FROM [dbo].[UEGALetterInfo] WHERE LoginUID = '{0}'", accountid);
            LetterInfo = new Letter[query.Tables.Count];
            for (int x = 0; x < query.Tables[0].Rows.Count; x++)
            {
                LetterInfo[x].letterId = Convert.ToInt32(query.Tables[0].Rows[x]["LetterID"].ToString());
                LetterInfo[x].Message = query.Tables[0].Rows[x]["Message"].ToString();
                LetterInfo[x].Itens = new List<ItemLetter>();
                DataSet _query = new DataSet();
                GameServer.Sql.Exec(_query, "SELECT * FROM [dbo].[UEGALetterItens] WHERE LoginUID = '{0}' AND LetterID = '{1}'", accountid, LetterInfo[x].letterId);
                for (int x2 = 0; x2 < _query.Tables[0].Rows.Count; x2++)
                {
                    LetterInfo[x].Itens.Add(
                        new ItemLetter()
                        {
                            ItemID = Convert.ToUInt32(_query.Tables[0].Rows[x2]["ItemID"].ToString()),
                            ItemUID = Convert.ToUInt32(_query.Tables[0].Rows[x2]["ItemUID"].ToString()),
                            Quantity = Convert.ToInt32(_query.Tables[0].Rows[x2]["Quantity"].ToString()),
                            Period = Convert.ToInt32(_query.Tables[0].Rows[x2]["Period"].ToString())
                        });
                }
            }
        }

        public void GetPostLetterList(Session p, ReadBuffer r)
        {
            try
            {
                WriteBuffer pw = new WriteBuffer();
                pw.Int(0);
                pw.Int(1);
                pw.Int(1);
                pw.Int(p.PLetter.LetterInfo.Length);
                for (int x = 0; x < p.PLetter.LetterInfo.Length; x++)
                {
                    pw.Int(x);
                    pw.Int(p.PLetter.LetterInfo[x].letterId);
                    pw.Byte(0);
                    pw.Int(p.PLetter.LetterInfo[x].Itens.Count);
                    for (int x2 = 0; x2 < p.PLetter.LetterInfo[x].Itens.Count; x2++)
                    {
                        pw.UInt(p.PLetter.LetterInfo[x].Itens[x2].ItemID);
                    }
                    pw.Int(0);
                    pw.HexArray("5A 35 55 AD");
                    pw.Int(0);
                    pw.UNIString(p.PLetter.LetterInfo[x].Message);
                    pw.Int(0);
                    pw.Byte(15);
                    pw.Byte(2);
                    pw.Int(0);
                }

                p.Session_Send(pw, 1283);
            }
            catch (Exception ex)
            {
                Log.Write("{0}\n{1}", ex.Message, ex.StackTrace);
            }
        }

        public void ReadLetter(Session p, ReadBuffer r)
        {
            int letterposition = r.Int();
            int letterid = r.Int();
            WriteBuffer pw = new WriteBuffer();
            pw.Int(0);
            pw.Int(letterposition);
            pw.Int(letterid);
            pw.HexArray("00 00 00 00 00 00 00 00 01 00 00 00 00");
            pw.Int(p.PLetter.LetterInfo[letterposition].Itens.Count);
            for (int x = 0; x < p.PLetter.LetterInfo[letterposition].Itens.Count; x++)
            {
                pw.UInt(p.PLetter.LetterInfo[letterposition].Itens[x].ItemID);
                pw.Int(0);
                pw.UInt(p.PLetter.LetterInfo[letterposition].Itens[x].ItemUID);
                pw.Int(p.PLetter.LetterInfo[letterposition].Itens[x].Quantity);
                pw.Int(p.PLetter.LetterInfo[letterposition].Itens[x].Quantity);
                pw.HexArray("00 00 00 00 00 00 00 00 1E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
            }
            pw.HexArray("5A 35 55 AD 00 00 00 00");
            pw.UNIString(p.PLetter.LetterInfo[letterposition].Message);
            pw.UNIString(p.PLetter.LetterInfo[letterposition].Message);
            pw.HexArray("01 00 00 00 00 1E FF 00 00 00 00 00");
            p.Session_Send(pw, 1290);
        }

        public void GetItemfromLetter(Session p, ReadBuffer r)
        {
            int letterposition = r.Int();
            int letterid = r.Int();
            WriteBuffer pw = new WriteBuffer();
            pw.Int(0);
            pw.Int(letterposition);
            pw.Int(letterid);
            pw.Byte(1);
            pw.Int(p.PLetter.LetterInfo[letterposition].Itens.Count);
            for (int x = 0; x < p.PLetter.LetterInfo[letterposition].Itens.Count; x++)
            {
                pw.UInt(p.PLetter.LetterInfo[letterposition].Itens[x].ItemID);
                pw.Int(0);
                pw.UInt(p.PLetter.LetterInfo[letterposition].Itens[x].ItemUID);
                pw.Int(p.PLetter.LetterInfo[letterposition].Itens[x].Quantity);
                pw.Int(p.PLetter.LetterInfo[letterposition].Itens[x].Quantity);
                pw.HexArray("00 00 00 00 00 00 00 00 1E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                //p.Inventory.AddItem(p.Account.AccountID, p.PLetter.LetterInfo[letterposition].Itens[x].ItemID, p.PLetter.LetterInfo[letterposition].Itens[x].Quantity, p.PLetter.LetterInfo[letterposition].Itens[x].ItemUID, p.PLetter.LetterInfo[letterposition].Itens[x].Period);
            }
            pw.Int(0);
            pw.Int(p.Account.GamePoints);
            p.Session_Send(pw, 1293);

            DataSet _query = new DataSet();
            GameServer.Sql.Exec(_query, "DELETE FROM UEGALetterItens WHERE LoginUID = '{0}' AND LetterID = '{1}'", p.Account.AccountID, letterid);
        }
    }
}
