using libcomservice.Request.Channel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace libcomservice.Data
{
    public static class Querys
    {
        internal static void Execute_VerifyAccount(Session PLAYER, string Login, string Passwd)
        {
            DataSet DBAcess = new DataSet();
            GameServer.Sql.Exec(DBAcess, "SELECT * FROM  users WHERE Login = '{0}' AND passwd = '{1}'", Login, Passwd);
            if (DBAcess.Tables[0].Rows.Count > 0)
            {
                PLAYER.Account.Login = DBAcess.Tables[0].Rows[0]["Login"].ToString();
                PLAYER.Account.Passwd = DBAcess.Tables[0].Rows[0]["passwd"].ToString();
                PLAYER.Account.AccountID = Convert.ToInt32(DBAcess.Tables[0].Rows[0]["LoginUID"].ToString());
                PLAYER.Account.GamePoints = Convert.ToInt32(DBAcess.Tables[0].Rows[0]["gamePoint"].ToString());
                PLAYER.Account.CashPoints = Convert.ToInt32(DBAcess.Tables[0].Rows[0]["cashpoint"].ToString());
                Get_Authlevel(PLAYER, PLAYER.Account.AccountID);
                Get_UserNick(PLAYER, Login);
                Get_InvetoryInfo(PLAYER, PLAYER.Account.AccountID);
                //PLAYER.Account.NewBie = Convert.ToInt32(DBAcess.Tables[0].Rows[0]["newbie"].ToString());
                //PLAYER.Account.LifeBonusPoints = Convert.ToInt32(DBAcess.Tables[0].Rows[0]["LifeBonusPoint"].ToString());
                //PLAYER.Account.Online = Convert.ToInt32(DBAcess.Tables[0].Rows[0]["Online"].ToString());
                //PLAYER.Account.iPlayedbeta = Convert.ToInt32(DBAcess.Tables[0].Rows[0]["iPlayedBeta"].ToString());
            }
        }

        private static void Get_InvetoryInfo(Session p, int dwID)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT Size FROM GInventoryInfo  WHERE LoginUID = '{0}'", dwID);
            if (query.Tables[0].Rows.Count > 0)
            {
                p.Account.InventorySize = Convert.ToInt32(query.Tables[0].Rows[0]["Size"].ToString());
            }
        }

        private static void Get_Authlevel(Session p, int dwID)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT AuthLevel FROM UAGUserAuth  WHERE LoginUID = '{0}'", dwID);
            if (query.Tables[0].Rows.Count > 0)
            {
                p.Account.AuthLevel = Convert.ToInt32(query.Tables[0].Rows[0]["AuthLevel"].ToString());
            }
        }

        private static void Get_UserNick(Session PLAYER, string Login)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "SELECT nick FROM NickNames  WHERE Login = '{0}'", Login);
            if (query.Tables[0].Rows.Count > 0)
            {
                PLAYER.Account.Nickname = query.Tables[0].Rows[0]["nick"].ToString();
            }
        }

        public static void Execute_ClearST(int userId, byte charType)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "DELETE FROM STGSkillTreeSet WHERE LoginUID = '{0}' AND CharType = '{1}'", userId, charType);
        }

        public static void Execute_InsertSP(int userId, byte charType, long exp)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "INSERT INTO STGSkillTreeSP (LoginUID,CharType,SPExp,SPLv)  VALUES ('{0}','{1}','{2}','0')", userId, charType, exp);
        }

        public static void Execute_InsertST(int userId, byte charType, byte promotion, int stId, int groupId)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "INSERT INTO STGSkillTreeSet (LoginUID,CharType,Promotion,SetID,SkillID)  VALUES ('{0}','{1}','{2}','{3}','{4}')", userId, charType, promotion, groupId, stId);
        }

        public static void Execute_InsertItem(string Login, uint itemuid, uint itemid, int quantity, int period, byte islook,byte gradeid)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "INSERT INTO GoodsObjectlist (OwnerLogin,BuyerLogin,ItemID,RegDate,StartDate,EndDate,Quantity,Period,ItemUID,isLook,Grade)  VALUES ('{0}','{1}','{2}','00:00:00','00:00:00','00:00:00','{3}','{4}','{5}','{6}','{7}')", Login, Login, itemid, quantity, period, itemuid, islook,gradeid);
        }

        public static void Execute_RemoveItem(string login, uint itemuid)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "DELETE FROM GoodsObjectlist WHERE BuyerLogin = '{0}' AND ItemUID = '{1}'", login, itemuid);
        }

        public static void Execute_InsertAttribute(string login, uint itemid,int attrib,int percent)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "INSERT INTO attributesinfo (Login, itemid, attId, ipercent) VALUES  ('{0}', '{1}', '{2}','{3}');", login, itemid, attrib, percent);
        }

        public static void Execute_UpgradeItem(string login, uint index, byte upgrade, uint itemuid)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE GoodsObjectlist SET  StrongLevel = '{0}' WHERE OwnerLogin = '{1}' AND ItemID = '{2}' AND ItemUID = '{3}'", upgrade, login, index, itemuid);
        }

        public static void Execute_ChangeLook(string login, uint index, int status, uint itemuid)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE GoodsObjectlist SET  islook = '{0}' WHERE OwnerLogin = '{1}' AND ItemID = '{2}' AND ItemUID = '{3}'", 1, login, index, itemuid);
        }

        public static void Execute_DeleteItem(string login, int itemid, int itemuid)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "DELETE FROM GoodsObjectlist WHERE OwnerLogin = '{0}' AND ItemID = '{1}' AND ItemUID = '{1}' ", login, itemid, itemuid);
        }

        public static void Execute_BanMember(string Login)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE  users SET AuthLevel = '-1' WHERE Login = '{0}'", Login);
        }


        public static void Execute_UpdateWinAndLose(string login, int CharacterID, int Win, int Lose)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE characters SET Win = '{0}',  Lose = '{1}' WHERE Login = '{2}'   AND CharType = '{3}'", Win, Lose, login, CharacterID);
        }

        public static void Execute_UpdateGP(int loginid, int newGP)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE users SET gamePoint = '{0}' WHERE LoginUID = '{1}'", newGP, loginid);
        }

        public static void Execute_UpdateVP(int loginid, int newVP)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE VCGAVirtualCash SET VCPoint = '{0}' WHERE LoginUID = '{1}'", newVP, loginid);
        }

        public static void Execute_UpdateItem(string login, uint item, uint itemuid, int quantity)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE GoodsObjectlist SET Quantity = '{0}' WHERE BuyerLogin = '{1}' AND ItemID = '{2}' AND ItemUID = '{3}'", quantity, login, item, itemuid);
        }

        public static int CheckItemExist(string login, int value)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT   Quantity FROM  GoodsObjectlist WHERE OwnerLogin = '{0}' AND  ItemID = '{1}'", login, value);
            if (Query.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(Query.Tables[0].Rows[0]["Quantity"].ToString());
            }
            else
            {
                return 0;
            }
        }

        public static int CheckItemExistGacha(string login, uint value)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT   Quantity FROM  GoodsObjectlist WHERE OwnerLogin = '{0}' AND  ItemID = '{1}'", login, value);
            if (Query.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(Query.Tables[0].Rows[0]["Quantity"].ToString());
            }
            else
            {
                return 0;
            }
        }


        public static int CheckItemExistGetUID(string Login, int value)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT   ItemUID  FROM  GoodsObjectlist WHERE OwnerLogin = '{0}' AND  ItemID = '{1}'", Login, value);
            if (Query.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(Query.Tables[0].Rows[0]["ItemUID"].ToString());
            }
            else
            {
                return 0;
            }
        }

        public static void Execute_UpdateQuantity(string Login, int value, int quantity, uint itemuid)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE GoodsObjectlist SET  Quantity = '{0}' WHERE OwnerLogin = '{1}' AND ItemID = '{2}' AND ItemUID = '{3}'", quantity, Login, value, itemuid);
        }

        public static void Execute_UpdateQuantityGacha(string Login, uint value, int quantity, uint itemuid)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE GoodsObjectlist SET  Quantity = '{0}' WHERE OwnerLogin = '{1}' AND ItemID = '{2}' AND ItemUID = '{3}'", quantity, Login, value, itemuid);
        }

        public static void Execute_UpdateLifeBonus(int loginid, int value)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "UPDATE   users SET LifeBonusPoint = '{0}' WHERE LoginUID = '{1}'", value, loginid);
        }

        public static int Execute_SelectVirtualPoint(int loginid)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT VCPoint  FROM  VCGAVirtualCash WHERE LoginUID = '{0}'", loginid);
            if (Query.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(Query.Tables[0].Rows[0]["VCPoint"].ToString());
            }
            return 0;
        }

        public static int Execute_SelectPriceByItemID(int ItemID)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT Price  FROM  goodsinfolist WHERE GoodsID = '{0}'", ItemID);
            if (Query.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(Query.Tables[0].Rows[0]["Price"].ToString());
            }
            return 0;
        }

        public static int Execute_SelectKindByItemID(int ItemID)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT Kind  FROM  goodsinfolist WHERE GoodsID = '{0}'", ItemID);
            if (Query.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(Query.Tables[0].Rows[0]["Kind"].ToString());
            }
            return 0;
        }

        public static void Execute_VerifyGuilds()
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT *  FROM  DelGuildInfo");
            for (int i = 0; i < Query.Tables[0].Rows.Count; i++)
            {
                GameServer.AddGuild
                    (
                        Convert.ToInt32(Query.Tables[0].Rows[i]["guildId"].ToString()),
                        "defaultmark.dds",//Query.Tables[0].Rows[i]["Mark"].ToString(),
                        Query.Tables[0].Rows[i]["guildName"].ToString(),
                        "hiro",//Query.Tables[0].Rows[i]["Master"].ToString(),
                        "00:00:00",//Query.Tables[0].Rows[i]["Created"].ToString(),
                        Convert.ToInt32(Query.Tables[0].Rows[i]["Point"].ToString()),
                        "",//Query.Tables[0].Rows[i]["Url"].ToString(),
                        ""//Query.Tables[0].Rows[i]["Descryption"].ToString()
                    );
            }
        }

        public static void Execute_SelectMembersforGuilds(int guildID)
        {
            int GuildPosition = -1;
            for (int i = 0; i < GameServer.GuildList.Count; i++)
                if (GameServer.GuildList[i].Id == guildID)
                    GuildPosition = i;

            if (GuildPosition == -1)
                return;

            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT *  FROM  membersGuilds WHERE GuildID = '{0}'", guildID);
            for (int i = 0; i < Query.Tables[0].Rows.Count; i++)
            {
                GameServer.AddMember(
                    GuildPosition,
                    Query.Tables[0].Rows[i]["nick"].ToString(),
                    Convert.ToInt32(Query.Tables[0].Rows[i]["playerId"].ToString())
                    );
            }
        }

        public static void Execute_GetGuildInfo(Session player)
        {
            player.GuildInfo.userGuild.guildidid = 0;
            player.GuildInfo.userGuild.guildimage = "defaultmark.dds";
            player.GuildInfo.userGuild.guildname = "HiroTest";

            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT guildID  FROM  DelGuildUser WHERE login = '{0}'", player.Account.Login);
            if (Query.Tables[0].Rows.Count > 0)
            {
                player.GuildInfo.userGuild.guildidid = Convert.ToInt32(Query.Tables[0].Rows[0]["guildID"].ToString());
                DataSet Query0 = new DataSet();
                GameServer.Sql.Exec(Query0, "SELECT *  FROM  DelGuildInfo WHERE Id = '{0}'", player.GuildInfo.userGuild.guildidid);
                if (Query0.Tables[0].Rows.Count > 0)
                {
                    player.GuildInfo.userGuild.guildname = Query0.Tables[0].Rows[0]["guildName"].ToString();
                    //player.GuildInfo.userGuild.guildimage = Query0.Tables[0].Rows[0]["Mark"].ToString();
                }
            }
            player.GuildInfo.userGuild.guildidid = 0;
            player.GuildInfo.userGuild.guildimage = "defaultmark.dds";
            player.GuildInfo.userGuild.guildname = "HiroTest";
        }

        internal static void Execute_VerifyStages(Session player)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT * FROM  UGGAUserGameClear WHERE LoginUID = '{0}' ORDER BY ModeID ASC", player.Account.AccountID);
            if (Query.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < Query.Tables[0].Rows.Count; i++)
                {
                    player.StagesCount.ChargeStages(Convert.ToInt32(Query.Tables[0].Rows[i]["ModeID"].ToString()), Convert.ToByte(Query.Tables[0].Rows[i]["DificutyLV1"].ToString()), Convert.ToByte(Query.Tables[0].Rows[i]["DificutyLV2"].ToString()), Convert.ToByte(Query.Tables[0].Rows[i]["DificutyLV3"].ToString()));
                }
            }
            else
            {
                player.StagesCount.ChargeStages(7, 1, 1, 1);
            }
        }


        internal static void VerifyGameClear(Session player, int StageID, byte Lv1, byte Lv2, byte Lv3)
        {
            DataSet NewQuery0 = new DataSet();
            GameServer.Sql.Exec(NewQuery0, "SELECT * FROM UGGAUserGameClear WHERE ModeID = '{0}' AND LoginUID ='{1}'", StageID, player.Account.AccountID);
            if (NewQuery0.Tables[0].Rows.Count == 0)
            {
                DataSet NewQuery = new DataSet();
                GameServer.Sql.Exec(NewQuery, "INSERT INTO UGGAUserGameClear (  LoginUID,  ModeID,  DificutyLV1,  DificutyLV2,  DificutyLV3) VALUES  (    '{0}',    '{1}',    '{2}',    '{3}',    '{4}'  )", player.Account.AccountID, StageID, Lv1, Lv2, Lv3);
                player.StagesCount.AddStage(player.Account.AccountID, StageID, Lv1, Lv2, Lv3);
            }
        }

        internal static void InsertPet(int playerid, uint PetID, uint PetUID, string PetName)
        {
            DataSet NewQuery = new DataSet();
            GameServer.Sql.Exec(NewQuery, "INSERT INTO GPet (PetUID,LoginUID,PetID,PetName) VALUES ('{0}', '{1}', '{2}', '{3}')", PetUID, playerid, PetID, PetName);
        }

        internal static void SetCharacterPet(Session player, int PetID, int PetUID, string PetName, int CharacterID)
        {
            DataSet UpdateQuery = new DataSet();
            GameServer.Sql.Exec(UpdateQuery, "UPDATE  characters SET  PetID = '{0}' WHERE Login = '{1}'  AND CharType = '{2}'", PetUID, player.Account.Login, CharacterID);
        }

        internal static void RemovePet0(Session player, int CharacterID)
        {
            DataSet UpdateQuery = new DataSet();
            GameServer.Sql.Exec(UpdateQuery, "UPDATE  characters SET  PetID = '0' WHERE Login = '{0}'   AND CharType = '{1}'", player.Account.Login, CharacterID);
        }

        public static void Execute_SelectCalendar(Session user, ushort year,byte month)
        {
            DataSet Query = new DataSet();
            GameServer.Sql.Exec(Query, "SELECT * FROM  calendar WHERE id = '{0}' AND year = '{1}' AND month = '{2}' ORDER BY day ASC", user.Account.AccountID, year,month);
            if (Query.Tables[0].Rows.Count > 0)
            {
                for (int x = 0; x < Query.Tables[0].Rows.Count; x++)
                {
                    user.Account.AttendancePoints.Add
                        (
                            new sCalendar()
                            {
                                Day = Convert.ToInt32(Query.Tables[0].Rows[x]["day"].ToString()),
                                Month = Convert.ToInt32(Query.Tables[0].Rows[x]["month"].ToString()),
                                type = Convert.ToInt32(Query.Tables[0].Rows[x]["type"].ToString()),
                            }
                        );
                }
            }
        }

        public static void Update_DiaryPoint(Session player, ushort year, byte month, byte day, byte type)
        {
            DataSet UpdateQuery = new DataSet();
            GameServer.Sql.Exec(UpdateQuery, "UPDATE   calendar SET  type = '{0}' WHERE id = '{1}' AND year = '{2}' AND month = '{3}' AND day = '{4}'", type, player.Account.AccountID, year, month, day);
        }

        public static void Insert_DiaryPoint(Session player, ushort year, byte month, byte day, byte type)
        {
            DataSet query = new DataSet();
            GameServer.Sql.Exec(query, "INSERT INTO calendar (id, year, month, day, type) VALUES  ('{0}', '{1}', '{2}', '{3}', '{4}') ", player.Account.AccountID, year, month, day, type);
        }
    }
}
