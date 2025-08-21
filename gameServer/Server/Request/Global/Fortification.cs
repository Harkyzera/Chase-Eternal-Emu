using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using System.Data;
using libcomservice.Data;
using libcomservice.Game;

namespace libcomservice.Request.Channel
{
    public class Fortification
    {
        public void ChangeNormalLook(Session Player, ReadBuffer Reader)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 00 00 00 00 01 00 05 7E 2C 00 00 00 01 35 7F 2C 83 00 00 00 00 00 00 00 00 00 02 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00");
            //00 00 00 01 00 13 14 B0 00 00 00 01 2D 49 7B 2D FF FF FF FF FF FF FF FF 00 01 00 00 00 00 FF FF FF FF 00 00 00 00 56 A9 DE 5B 00 00 00 00 00 00 00 01 00 00 00 00 00 02 00 00 00 02 00 03 01 43 5C 00 00 01 0C 01 3F 57 03 B0 01 00 00 00 00 00 00 00 00 00 00 00 12 00 00 00 00 00 00 00 00 00 05 7E 2C 00 00 00 01 35 7F 2C 83 00 00 00 00 00 00 00 01 00 02 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00");

            int IC = Reader.Int();
            WB.Int(IC);
            for (int z = 0; z < IC; z++)
            {
                int u = Reader.Int();
                int ii = Reader.Int();
                for (int i = 0; i < Player.Inventory.InventoryList.Count; i++)
                {
                    if (Player.Inventory.InventoryList[i].ItemUID == ii)
                    {
                        WB.UInt(Player.Inventory.InventoryList[i].ItemID);
                        WB.Int(1);
                        WB.UInt(Player.Inventory.InventoryList[i].ItemUID);
                        WB.Int(Player.Inventory.InventoryList[i].Quantity);
                        WB.Int(Player.Inventory.InventoryList[i].Quantity);
                        WB.Byte(Player.Inventory.InventoryList[i].StrongLevel);
                        if (Player.Inventory.InventoryList[i].RequiredLevel >= 50)
                            WB.Byte(3);
                        else
                            WB.Byte(0);
                        WB.Byte(0);
                        WB.Byte(Player.Inventory.InventoryList[i].RequiredLevel);
                        WB.Short(0);
                        WB.Int(-1);
                        WB.HexArray("00 00 00 00 57 A8 08 76");
                        if (Player.Inventory.InventoryList[i].Attribs.Count == 0 && Player.Inventory.InventoryList[i].Quantity != -1)
                        {
                            WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 00");
                        }
                        else
                        {
                            WB.HexArray("00 00 00 00 00 00 00 00");
                            WB.Int(Player.Inventory.InventoryList[i].Attribs.Count);
                            for (byte x = 0; x < Player.Inventory.InventoryList[i].Attribs.Count; x++)
                            {
                                WB.Byte(x);
                                WB.Byte(Player.Inventory.InventoryList[i].Attribs[x].attId);
                                WB.Byte(1);
                                WB.UShort((ushort)(15800 + (15 * Player.Inventory.InventoryList[i].Attribs[x].percent)));
                                WB.Short(0);
                            }
                        }
                        WB.HexArray("01 00 00 00 00 00 00 00 00 00 00 00 12 00 00 00 00 00 00 00 00 00 05 7E 2C 00 00 00 01 35 7F 2C 83 00 00 00 00 00 00 00 01 00 02 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00");
                        Querys.Execute_ChangeLook(Player.Account.Login, Player.Inventory.InventoryList[i].ItemID, 1, Player.Inventory.InventoryList[i].ItemUID);
                        break;
                    }
                }
            }            
            Player.Session_Send(WB, 855);
        }

        public void EnchantGema(Session Player, ReadBuffer Reader)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 09 00 00 00 01 00 00 00 01 00 00 00 02 00 00 00 02 00 00 00 03 00 00 00 02 00 00 00 04 00 00 00 02 00 00 00 05 00 00 00 02 00 00 00 06 00 00 00 03 00 00 00 07 00 00 00 03 00 00 00 08 00 00 00 03 00 00 00 09 00 00 00 03");
            Player.Session_Send(WB, 186);
        }

        public void AcessoriesUpgrade(Session Player, ReadBuffer Reader)
        {
            uint item = Reader.UInt();
            Reader.Jump(4);
            uint itemui = Reader.UInt();
            sItem currentItem = Player.Inventory.GetCurrentItem(itemui);

            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 00 00 00 00 02");
            WB.UInt(item);
            WB.Int(1);
            WB.UInt(itemui);
            WB.HexArray("FF FF FF FF FF FF FF FF");
            WB.Byte(0);
            WB.HexArray("00 00 00 00 00 FF FF FF FF 00 00 00 00 59 E3 46 6D 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 12 00 00 00 00 00 00 00 00 00 00 22 B0 00 00 00 00 03 45 86 18 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 59 E4 31 B9 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 01");
            WB.UInt(item);
            WB.Int(1);
            WB.UInt(itemui);
            WB.HexArray("FF FF FF FF FF FF FF FF");
            WB.Byte(0);
            WB.HexArray("00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
            Player.Session_Send(WB, 49);
            //DataSet parameter = new DataSet();
            //GameServer.Sql.Exec(parameter, "UPDATE GoodsObjectlist SET  StrongLevel = '{0}' WHERE OwnerLogin = '{1}' AND ItemID = '{2}' AND ItemUID = '{3}'", currentItem.StrongLevel + 1, Player.Account.Login, item,itemui); 
        }

        /*
         +0 Stone Reinfoce: 627270;
         Pacote +5 Stone Reinfoce: 642690;
         Pacote +3 Stone Reinfoce: 650440;
         Pacote +6 Stone Reinfoce: 650410;         
        */

        public void NormalUpgrade(Session Player, ReadBuffer Reader)
        {
            Random random = new Random(1);
            WriteBuffer write = new WriteBuffer();
            int vecItens = Reader.Int();
            for (int x = 0; x < vecItens; x++ )
            {
                int sucess = random.Next(1);
                uint itemuid = Reader.UInt();
                Reader.Int();
                uint subitemid = Reader.UInt();
                int dwUnk = Reader.Int();
                Reader.Jump(146);
                write.Int(0);
                for (int i = 0; i < Player.Inventory.InventoryList.Count; i++ )
                {
                    if (Player.Inventory.InventoryList[i].ItemUID == subitemid)
                    {
                        byte strongLevel = Player.Inventory.InventoryList[i].StrongLevel;
                        if (strongLevel != 0)
                        {
                            if (sucess == 1)
                                strongLevel += 1;
                            else
                                strongLevel -= 1;
                        }
                        else
                        {
                            strongLevel += 1;
                        }
                        Log.Write("1º id:{0}", strongLevel);

                        sItem currentItem = new 
                            sItem() 
                            {
                                ItemID = Player.Inventory.InventoryList[i].ItemID,
                                ItemUID = Player.Inventory.InventoryList[i].ItemUID,
                                ItemName = Player.Inventory.InventoryList[i].ItemName,
                                ItemType = Player.Inventory.InventoryList[i].ItemType,
                                Grade = Player.Inventory.InventoryList[i].Grade,
                                Period = Player.Inventory.InventoryList[i].Period,
                                Quantity = Player.Inventory.InventoryList[i].Quantity,
                                StrongLevel = strongLevel,
                                RequiredLevel = Player.Inventory.InventoryList[i].RequiredLevel,
                                Attribs = Player.Inventory.InventoryList[i].Attribs
                            };
                        write.UInt(currentItem.ItemID);
                        write.Int(1);
                        write.UInt(currentItem.ItemUID);
                        write.Int(currentItem.Quantity);
                        write.Int(currentItem.Quantity);
                        write.Byte(currentItem.StrongLevel);
                        write.Byte(currentItem.Grade);
                        write.HexArray("00 00 00 00 FF FF FF FF 00 00 00 00 58 1E BB FE 00 00 00 00 00 00 00 02 00 00 00 00 00 02 00 00 00 00 01 02");
                        write.Int(currentItem.Attribs.Count);
                        for (byte y = 0; y < currentItem.Attribs.Count; y++)
                        {
                            write.Byte(y);
                            write.Byte(currentItem.Attribs[y].attId);
                            write.Byte(1);
                            write.UShort((ushort)(15800 + (15 * currentItem.Attribs[y].percent)));
                            write.Short(0);
                        }
                        write.Byte(0);//não sei
                        write.Int(0);//slot de cartas vazios 0: sim , 1: não
                        write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                        write.HexArray("00 09 92 46 00 00 00 01 35 36 67 76 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 59 21 A0 66 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 32 1C 84 8B 00 00 00 FF 00 00 00 00 00 00 00 00");
                        Querys.Execute_UpgradeItem(Player.Account.Login, currentItem.ItemID, currentItem.StrongLevel, currentItem.ItemUID);
                        Player.Inventory.InventoryList.Remove(Player.Inventory.InventoryList[i]);
                        Player.Inventory.InventoryList.Add(currentItem);
                        break;
                    }
                }
            }
            Player.Session_Send(write, 1087);
        }

        public void Upgrade(Session Player, ReadBuffer Reader)
        {
            //627270
            int Mee = Reader.Int();
            int stoneIndex = Reader.Int();
            Reader.Jump(12);
            int unkIndex = Reader.Int();
            Log.Write("\nUpgrade:\n{0}\n\n", BitConverter.ToString(Reader.GetBuffer()).Replace("-", " "));
            WriteBuffer write = new WriteBuffer();
            //write.HexArray("00 00 00 00 00 00 00 00 00 00 00 01 00 09 92 46 00 00 00 01 35 36 67 76 FF FF FF FF FF FF FF FF 01 00 00 00 00 00 FF FF FF FF 00 00 00 00 59 21 A0 66 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 32 1C 84 8B 00 00 00 FF 00 00 00 00 00 00 00 00 00 06 52 CA 00 00 00 01 32 1C 84 8B FF FF FF FF FF FF FF FF 01 02 00 00 00 00 FF FF FF FF 00 00 00 00 58 1E BB FE 00 00 00 00 00 00 00 02 00 00 00 00 00 02 00 00 00 00 01 02 00 00 00 03 00 07 01 3F 00 00 00 01 0C 01 3D 23 6E 2F 02 02 01 41 00 00 00 00 00 00 00 01 35 36 67 76 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 05 63 60 00 00 00 01 33 F5 2B 63 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 58 A2 E3 50 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0A 00 00 00 00 00 00 00 00 00 00 00 01 00 00 22 B0 00 00 00 01 30 B2 5C A2 00 00 00 04 00 00 00 06 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 57 AD 34 74 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 33 F5 2B 63 00 00 00 02");
            write.HexArray("00 00 00 00 00 00 00 00 00 00 00 01");
            //write Stone
            write.HexArray("00 09 92 46 00 00 00 01 35 36 67 76 FF FF FF FF FF FF FF FF 01 00 00 00 00 00 FF FF FF FF 00 00 00 00 59 21 A0 66 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 32 1C 84 8B 00 00 00 FF 00 00 00 00 00 00 00 00");
            //00 09 92 46 00 00 00 01 35 36 67 76 FF FF FF FF FF FF FF FF 01 00 00 00 00 00 FF FF FF FF 00 00 00 00 59 21 A0 66 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 32 1C 84 8B 00 00 00 FF 00 00 00 00 00 00 00 00
            write.HexArray("00 06 52 CA 00 00 00 01 32 1C 84 8B FF FF FF FF FF FF FF FF 01 02 00 00 00 00 FF FF FF FF 00 00 00 00 58 1E BB FE 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 32 1C 84 8B 00 00 00 FF 00 00 00 00 00 00 00 00");
            write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
            write.HexArray("00 05 63 60 00 00 00 01 33 F5 2B 63 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 58 A2 E3 50 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0A 00 00 00 00 00 00 00 00 00 00 00 01 00 00 22 B0 00 00 00 01 30 B2 5C A2 00 00 00 04 00 00 00 06 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 57 AD 34 74 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 33 F5 2B 63 00 00 00 02");
            //00 06 52 CA 00 00 00 01 32 1C 84 8B FF FF FF FF FF FF FF FF 01 02 00 00 00 00 FF FF FF FF 00 00 00 00 58 1E BB FE 00 00 00 00 00 00 00 02 00 00 00 00 00 02 00 00 00 00 01 02 00 00 00 03 00 07 01 3F 00 00 00 01 0C 01 3D 23 6E 2F 02 02 01 41 00 00 00 00 00 00 00 01 35 36 67 76 00 00 00 00 00
            //00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00. 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00
            //00 05 63 60 00 00 00 01 33 F5 2B 63 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 58 A2 E3 50 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0A 00 00 00 00 00 00 00 00 00 00 00 01 00 00 22 B0 00 00 00 01 30 B2 5C A2 00 00 00 04 00 00 00 06 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 57 AD 34 74 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 33 F5 2B 63 00 00 00 02
            Player.Session_Send(write, 1089);
            /*
            int Mee = Reader.Int();
            int stoneIndex = Reader.Int();
            Reader.Jump(12);
            int unkIndex = Reader.Int();

            ItemInfo Stone = new ItemInfo();
            for (int x = 0; x < Player.Inventory.ItemsList.Count; x++)
            {
                if (Player.Inventory.ItemsList[x].ItemID == 627270)
                {
                    Stone = Player.Inventory.ItemsList[x];
                    break;
                }
            }

            WriteBuffer write = new WriteBuffer();
            write.HexArray("00 00 00 00 00 00 00 00 00 00 00 01");
            write.Int(Stone.ItemID);
            write.Int(1);
            write.Int(Stone.ItemUID);
            write.HexArray("FF FF FF FF FF FF FF FF 01 00 00 00 00 00 FF FF FF FF 00 00 00 00 59 21 A0 66 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 32 1C 84 8B 00 00 00 FF 00 00 00 00 00 00 00 00 00 06 52 CA 00 00 00 01 32 1C 84 8B FF FF FF FF FF FF FF FF 01 02 00 00 00 00 FF FF FF FF 00 00 00 00 58 1E BB FE 00 00 00 00 00 00 00 02 00 00 00 00 00 02 00 00 00 00 01 02 00 00 00 03 00 07 01 3F 00 00 00 01 0C 01 3D 23 6E 2F 02 02 01 41 00 00 00 00 00 00 00 01 35 36 67 76 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 05 63 60 00 00 00 01 33 F5 2B 63 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 58 A2 E3 50 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0A 00 00 00 00 00 00 00 00 00 00 00 01 00 00 22 B0 00 00 00 01 30 B2 5C A2 00 00 00 04 00 00 00 06 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 57 AD 34 74 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01");
            write.Int(unkIndex);
            write.Int(2);
            Player.Session_Send(write, 1089);
            */
        }
    }
}
