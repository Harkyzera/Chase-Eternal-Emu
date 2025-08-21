using System;
using Common;
using libcomservice.Game;
using libcomservice.REQUEST;
using System.Collections.Generic;
using libcomservice.Data;
using System.Data;

namespace libcomservice.Request.Events
{
    public struct GachaRewardList
    {
        public uint Helm;//Helm
        public uint UpperArmor;//Upper Armor
        public uint UpperArmorID;//Upper Armor
        public uint LowerArmor;//Lower Armor
        public uint LowerArmorID;//Lower Armor
        public uint Gloves;//Gloves
        public uint GlovesID;//Gloves
        public uint Shoes;//Shoes
        public uint ShoesID;//Shoes
        public uint Cloak;//Cloak
        public uint CloakID;//Cloak
        public uint Circlet;//Circlet
        public uint CircletID;//Circlet
        public uint Wings;//Wings
        public uint WingsID;//Wings
        public uint Stompers;//Stompers
        public uint StompersID;//Stompers
        public uint Shields;//Shields
        public uint ShieldsID;//Shields
        public uint Mask;//Mask
        public uint MaskID;//Mask
        public uint[] Weapon;// = new uint[4];
    }

    public class Gacha
    {
        private uint Gem;
        private int System;
        private int Level = 80;
        public int SRCount = 1;
        public uint Pet = 1084020;//547540; 
        public int SRLocation = 30;
        public uint Pet2 = 1084020;//547540; 
        public int SRLocation2 = 31;

        private UInt32[] Set1 = new uint[8];
        private UInt32[] Set2 = new uint[7];

        private GachaRewardList[] GachaRewards = new GachaRewardList[19];

        public Gacha()
        {
            //Elesis 
            GachaRewards[0].Weapon = new uint[4];//total de Armas
            GachaRewards[0].Weapon[0] = 1087770;//Arma 1º Classe
            GachaRewards[0].Weapon[1] = 1087780;//Arma 2º Classe
            GachaRewards[0].Weapon[2] = 1087790;//Arma 3º Classe
            GachaRewards[0].Weapon[3] = 1087800;//Arma 4º Classe

            GachaRewards[0].Helm = 1086590;//Helm
            GachaRewards[0].UpperArmor = 1086600;//Upper Armor
            GachaRewards[0].LowerArmor = 1086610;//Lower Armor
            GachaRewards[0].Gloves = 1086620;//Gloves
            GachaRewards[0].Shoes = 1086630;//Shoes
            GachaRewards[0].Cloak = 1086640;//Cloak
            GachaRewards[0].Circlet = 1088240;//Circlet
            GachaRewards[0].Wings = 1088250;//Wings
            GachaRewards[0].Stompers = 1085750;//Stompers
            GachaRewards[0].Shields = 1088270;//Shields
            GachaRewards[0].Mask = 1088920;//Mask            

            //Lire
            GachaRewards[1].Weapon = new uint[4];//total de Armas
            GachaRewards[1].Weapon[0] = 1087810;//Arma 1º Classe
            GachaRewards[1].Weapon[1] = 1087820;//Arma 2º Classe
            GachaRewards[1].Weapon[2] = 1087830;//Arma 3º Classe
            GachaRewards[1].Weapon[3] = 1087840;//Arma 4º Classe

            GachaRewards[1].Helm = 1086660;//Helm
            GachaRewards[1].UpperArmor = 1086670;//Upper Armor
            GachaRewards[1].LowerArmor = 1086680;//Lower Armor
            GachaRewards[1].Gloves = 1086690;//Gloves
            GachaRewards[1].Shoes = 1086700;//Shoes
            GachaRewards[1].Cloak = 1086710;//Cloak
            GachaRewards[1].Circlet = 1088280;//Circlet
            GachaRewards[1].Wings = 1088290;//Wings
            GachaRewards[1].Stompers = 1088300;//Stompers
            GachaRewards[1].Shields = 1088310;//Shields
            GachaRewards[1].Mask = 1088930;//Mask     

            //Arme
            GachaRewards[2].Weapon = new uint[4];//total de Armas
            GachaRewards[2].Weapon[0] = 1087850;//Arma 1º Classe
            GachaRewards[2].Weapon[1] = 1087860;//Arma 2º Classe
            GachaRewards[2].Weapon[2] = 1087870;//Arma 3º Classe
            GachaRewards[2].Weapon[3] = 1087880;//Arma 4º Classe

            GachaRewards[2].Helm = 1086730;//Helm
            GachaRewards[2].UpperArmor = 1086740;//Upper Armor
            GachaRewards[2].LowerArmor = 1086750;//Lower Armor
            GachaRewards[2].Gloves = 1086760;//Gloves
            GachaRewards[2].Shoes = 1086770;//Shoes
            GachaRewards[2].Cloak = 1086780;//Cloak
            GachaRewards[2].Circlet = 1088320;//Circlet
            GachaRewards[2].Wings = 1088330;//Wings
            GachaRewards[2].Stompers = 1088340;//Stompers
            GachaRewards[2].Shields = 1088350;//Shields
            GachaRewards[2].Mask = 1088940;//Mask  

            //Lass
            GachaRewards[3].Weapon = new uint[4];//total de Armas
            GachaRewards[3].Weapon[0] = 1087890;//Arma 1º Classe
            GachaRewards[3].Weapon[1] = 1087900;//Arma 2º Classe
            GachaRewards[3].Weapon[2] = 1087910;//Arma 3º Classe
            GachaRewards[3].Weapon[3] = 1087920;//Arma 4º Classe

            GachaRewards[3].Helm = 1086800;//Helm
            GachaRewards[3].UpperArmor = 1086810;//Upper Armor
            GachaRewards[3].LowerArmor = 1086820;//Lower Armor
            GachaRewards[3].Gloves = 1086830;//Gloves
            GachaRewards[3].Shoes = 1086840;//Shoes
            GachaRewards[3].Cloak = 1086850;//Cloak
            GachaRewards[3].Circlet = 1088360;//Circlet
            GachaRewards[3].Wings = 1088370;//Wings
            GachaRewards[3].Stompers = 1088380;//Stompers
            GachaRewards[3].Shields = 1088390;//Shields
            GachaRewards[3].Mask = 1088950;//Mask  

            //Ryan
            GachaRewards[4].Weapon = new uint[4];//total de Armas
            GachaRewards[4].Weapon[0] = 1087930;//Arma 1º Classe
            GachaRewards[4].Weapon[1] = 1087940;//Arma 2º Classe
            GachaRewards[4].Weapon[2] = 1087950;//Arma 3º Classe
            GachaRewards[4].Weapon[3] = 1087960;//Arma 4º Classe

            GachaRewards[4].Helm = 1086870;//Helm
            GachaRewards[4].UpperArmor = 1086880;//Upper Armor
            GachaRewards[4].LowerArmor = 1086890;//Lower Armor
            GachaRewards[4].Gloves = 1086900;//Gloves
            GachaRewards[4].Shoes = 1086910;//Shoes
            GachaRewards[4].Cloak = 1086920;//Cloak
            GachaRewards[4].Circlet = 1088400;//Circlet
            GachaRewards[4].Wings = 1088410;//Wings
            GachaRewards[4].Stompers = 1088420;//Stompers
            GachaRewards[4].Shields = 1088430;//Shields
            GachaRewards[4].Mask = 1088960;//Mask  

            //Ronan
            GachaRewards[5].Weapon = new uint[4];//total de Armas
            GachaRewards[5].Weapon[0] = 1087970;//Arma 1º Classe
            GachaRewards[5].Weapon[1] = 1087980;//Arma 2º Classe
            GachaRewards[5].Weapon[2] = 1087990;//Arma 3º Classe
            GachaRewards[5].Weapon[3] = 1088000;//Arma 4º Classe

            GachaRewards[5].Helm = 1086940;//Helm
            GachaRewards[5].UpperArmor = 1086950;//Upper Armor
            GachaRewards[5].LowerArmor = 1086960;//Lower Armor
            GachaRewards[5].Gloves = 1086970;//Gloves
            GachaRewards[5].Shoes = 1086980;//Shoes
            GachaRewards[5].Cloak = 1086990;//Cloak
            GachaRewards[5].Circlet = 1088440;//Circlet
            GachaRewards[5].Wings = 1088450;//Wings
            GachaRewards[5].Stompers = 1088460;//Stompers
            GachaRewards[5].Shields = 1088470;//Shields
            GachaRewards[5].Mask = 1088970;//Mask  

            //Amy
            GachaRewards[6].Weapon = new uint[4];//total de Armas
            GachaRewards[6].Weapon[0] = 1088010;//Arma 1º Classe
            GachaRewards[6].Weapon[1] = 1088020;//Arma 2º Classe
            GachaRewards[6].Weapon[2] = 1088030;//Arma 3º Classe
            GachaRewards[6].Weapon[3] = 1088040;//Arma 4º Classe

            GachaRewards[6].Helm = 1087010;//Helm
            GachaRewards[6].UpperArmor = 1087020;//Upper Armor
            GachaRewards[6].LowerArmor = 1087030;//Lower Armor
            GachaRewards[6].Gloves = 1087040;//Gloves
            GachaRewards[6].Shoes = 1087050;//Shoes
            GachaRewards[6].Cloak = 1087060;//Cloak
            GachaRewards[6].Circlet = 1088480;//Circlet
            GachaRewards[6].Wings = 1088490;//Wings
            GachaRewards[6].Stompers = 1088500;//Stompers
            GachaRewards[6].Shields = 1088510;//Shields
            GachaRewards[6].Mask = 1088980;//Mask  

            //Jin
            GachaRewards[7].Weapon = new uint[4];//total de Armas
            GachaRewards[7].Weapon[0] = 1088050;//Arma 1º Classe
            GachaRewards[7].Weapon[1] = 1088060;//Arma 2º Classe
            GachaRewards[7].Weapon[2] = 1088070;//Arma 3º Classe
            GachaRewards[7].Weapon[3] = 1088080;//Arma 4º Classe

            GachaRewards[7].Helm = 1087080;//Helm
            GachaRewards[7].UpperArmor = 1087090;//Upper Armor
            GachaRewards[7].LowerArmor = 1087100;//Lower Armor
            GachaRewards[7].Gloves = 1087110;//Gloves
            GachaRewards[7].Shoes = 1087120;//Shoes
            GachaRewards[7].Cloak = 1087130;//Cloak
            GachaRewards[7].Circlet = 1088520;//Circlet
            GachaRewards[7].Wings = 1088530;//Wings
            GachaRewards[7].Stompers = 1088540;//Stompers
            GachaRewards[7].Shields = 1088550;//Shields
            GachaRewards[7].Mask = 1088990;//Mask  

            //Sieghart
            GachaRewards[8].Weapon = new uint[4];//total de Armas
            GachaRewards[8].Weapon[0] = 1088090;//Arma 1º Classe
            GachaRewards[8].Weapon[1] = 1088100;//Arma 2º Classe
            GachaRewards[8].Weapon[2] = 1088110;//Arma 3º Classe
            GachaRewards[8].Weapon[3] = 1088120;//Arma 4º Classe

            GachaRewards[8].Helm = 1087150;//Helm
            GachaRewards[8].UpperArmor = 1087160;//Upper Armor
            GachaRewards[8].LowerArmor = 1087170;//Lower Armor
            GachaRewards[8].Gloves = 1087180;//Gloves
            GachaRewards[8].Shoes = 1087190;//Shoes
            GachaRewards[8].Cloak = 1087200;//Cloak
            GachaRewards[8].Circlet = 1088560;//Circlet
            GachaRewards[8].Wings = 1088570;//Wings
            GachaRewards[8].Stompers = 1088580;//Stompers
            GachaRewards[8].Shields = 1088590;//Shields
            GachaRewards[8].Mask = 1089000;//Mask  

            //Mari
            GachaRewards[9].Weapon = new uint[4];//total de Armas
            GachaRewards[9].Weapon[0] = 1088130;//Arma 1º Classe
            GachaRewards[9].Weapon[1] = 1088140;//Arma 2º Classe
            GachaRewards[9].Weapon[2] = 1088150;//Arma 3º Classe
            GachaRewards[9].Weapon[3] = 1088160;//Arma 4º Classe

            GachaRewards[9].Helm = 1087220;//Helm
            GachaRewards[9].UpperArmor = 1087230;//Upper Armor
            GachaRewards[9].LowerArmor = 1087240;//Lower Armor
            GachaRewards[9].Gloves = 1087250;//Gloves
            GachaRewards[9].Shoes = 1087260;//Shoes
            GachaRewards[9].Cloak = 1087270;//Cloak
            GachaRewards[9].Circlet = 1088600;//Circlet
            GachaRewards[9].Wings = 1088610;//Wings
            GachaRewards[9].Stompers = 1088620;//Stompers
            GachaRewards[9].Shields = 1088630;//Shields
            GachaRewards[9].Mask = 1089010;//Mask  

            //Dio
            GachaRewards[10].Weapon = new uint[1];//total de Armas
            GachaRewards[10].Weapon[0] = 1088170;//Arma 1º Classe

            GachaRewards[10].Helm = 1087290;//Helm
            GachaRewards[10].UpperArmor = 1087300;//Upper Armor
            GachaRewards[10].LowerArmor = 1087310;//Lower Armor
            GachaRewards[10].Gloves = 1087320;//Gloves
            GachaRewards[10].Shoes = 1087330;//Shoes
            GachaRewards[10].Cloak = 1087340;//Cloak
            GachaRewards[10].Circlet = 1088640;//Circlet
            GachaRewards[10].Wings = 1088650;//Wings
            GachaRewards[10].Stompers = 1088660;//Stompers
            GachaRewards[10].Shields = 1088670;//Shields
            GachaRewards[10].Mask = 1089020;//Mask  

            //Zero
            GachaRewards[11].Weapon = new uint[1];//total de Armas
            GachaRewards[11].Weapon[0] = 1088180;//Arma 1º Classe

            GachaRewards[11].Helm = 1087360;//Helm
            GachaRewards[11].UpperArmor = 1087370;//Upper Armor
            GachaRewards[11].LowerArmor = 1087380;//Lower Armor
            GachaRewards[11].Gloves = 1087390;//Gloves
            GachaRewards[11].Shoes = 1087400;//Shoes
            GachaRewards[11].Cloak = 1087410;//Cloak
            GachaRewards[11].Circlet = 1088680;//Circlet
            GachaRewards[11].Wings = 1088690;//Wings
            GachaRewards[11].Stompers = 1088700;//Stompers
            GachaRewards[11].Shields = 1088710;//Shields
            GachaRewards[11].Mask = 1089030;//Mask

            //Rey
            GachaRewards[12].Weapon = new uint[1];//total de Armas
            GachaRewards[12].Weapon[0] = 1088190;//Arma 1º Classe

            GachaRewards[12].Helm = 1087430;//Helm
            GachaRewards[12].UpperArmor = 1087440;//Upper Armor
            GachaRewards[12].LowerArmor = 1087450;//Lower Armor
            GachaRewards[12].Gloves = 1087460;//Gloves
            GachaRewards[12].Shoes = 1087470;//Shoes
            GachaRewards[12].Cloak = 1087480;//Cloak
            GachaRewards[12].Circlet = 1088720;//Circlet
            GachaRewards[12].Wings = 1088730;//Wings
            GachaRewards[12].Stompers = 1088740;//Stompers
            GachaRewards[12].Shields = 1088750;//Shields
            GachaRewards[12].Mask = 1089040;//Mask  

            //Lupus
            GachaRewards[13].Weapon = new uint[1];//total de Armas
            GachaRewards[13].Weapon[0] = 1088200;//Arma 1º Classe

            GachaRewards[13].Helm = 1087500;//Helm
            GachaRewards[13].UpperArmor = 1087510;//Upper Armor
            GachaRewards[13].LowerArmor = 1087520;//Lower Armor
            GachaRewards[13].Gloves = 1087530;//Gloves
            GachaRewards[13].Shoes = 1087540;//Shoes
            GachaRewards[13].Cloak = 1087550;//Cloak
            GachaRewards[13].Circlet = 1088760;//Circlet
            GachaRewards[13].Wings = 1088770;//Wings
            GachaRewards[13].Stompers = 1088780;//Stompers
            GachaRewards[13].Shields = 1088790;//Shields
            GachaRewards[13].Mask = 1089050;//Mask  

            //Lin
            GachaRewards[14].Weapon = new uint[1];//total de Armas
            GachaRewards[14].Weapon[0] = 1088210;//Arma 1º Classe

            GachaRewards[14].Helm = 1087570;//Helm
            GachaRewards[14].UpperArmor = 1087580;//Upper Armor
            GachaRewards[14].LowerArmor = 1087590;//Lower Armor
            GachaRewards[14].Gloves = 1087600;//Gloves
            GachaRewards[14].Shoes = 1087610;//Shoes
            GachaRewards[14].Cloak = 1087620;//Cloak
            GachaRewards[14].Circlet = 1088800;//Circlet
            GachaRewards[14].Wings = 1088810;//Wings
            GachaRewards[14].Stompers = 1088820;//Stompers
            GachaRewards[14].Shields = 1088830;//Shields
            GachaRewards[14].Mask = 1089060;//Mask  

            //Azin
            GachaRewards[15].Weapon = new uint[1];//total de Armas
            GachaRewards[15].Weapon[0] = 1088220;//Arma 1º Classe

            GachaRewards[15].Helm = 1087640;//Helm
            GachaRewards[15].UpperArmor = 1087650;//Upper Armor
            GachaRewards[15].LowerArmor = 1087660;//Lower Armor
            GachaRewards[15].Gloves = 1087670;//Gloves
            GachaRewards[15].Shoes = 1087680;//Shoes
            GachaRewards[15].Cloak = 1087690;//Cloak
            GachaRewards[15].Circlet = 1088840;//Circlet
            GachaRewards[15].Wings = 1088850;//Wings
            GachaRewards[15].Stompers = 1088860;//Stompers
            GachaRewards[15].Shields = 1088870;//Shields
            GachaRewards[15].Mask = 1089070;//Mask  

            //Holy
            GachaRewards[16].Weapon = new uint[1];//total de Armas
            GachaRewards[16].Weapon[0] = 1088230;//Arma 1º Classe

            GachaRewards[16].Helm = 1087710;//Helm
            GachaRewards[16].UpperArmor = 1087720;//Upper Armor
            GachaRewards[16].LowerArmor = 1087730;//Lower Armor
            GachaRewards[16].Gloves = 1087740;//Gloves
            GachaRewards[16].Shoes = 1087750;//Shoes
            GachaRewards[16].Cloak = 1087760;//Cloak
            GachaRewards[16].Circlet = 1088880;//Circlet
            GachaRewards[16].Wings = 1088890;//Wings
            GachaRewards[16].Stompers = 1088900;//Stompers
            GachaRewards[16].Shields = 1088910;//Shields
            GachaRewards[16].Mask = 1089080;//Mask  

            //Edel
            GachaRewards[17].Weapon = new uint[4];//total de Armas
            GachaRewards[17].Weapon[0] = 1172270;//Arma 1º Classe

            GachaRewards[17].Helm = 1170760;//Helm
            GachaRewards[17].UpperArmor = 1170770;//Upper Armor
            GachaRewards[17].LowerArmor = 1170780;//Lower Armor
            GachaRewards[17].Gloves = 1170790;//Gloves
            GachaRewards[17].Shoes = 1170800;//Shoes
            GachaRewards[17].Cloak = 1170810;//Cloak
            GachaRewards[17].Circlet = 1178010;//Circlet
            GachaRewards[17].Wings = 1178020;//Wings
            GachaRewards[17].Stompers = 1178030;//Stompers
            GachaRewards[17].Shields = 1178040;//Shields
            GachaRewards[17].Mask = 1178050;//Mask  

            //Veigas
            GachaRewards[18].Weapon = new uint[4];//total de Armas
            GachaRewards[18].Weapon[0] = 1262300;//Arma 1º Classe

            GachaRewards[18].Helm = 1260800;//Helm
            GachaRewards[18].UpperArmor = 1260810;//Upper Armor
            GachaRewards[18].LowerArmor = 1260820;//Lower Armor
            GachaRewards[18].Gloves = 1260830;//Gloves
            GachaRewards[18].Shoes = 1260840;//Shoes
            GachaRewards[18].Cloak = 1260850;//Cloak
            GachaRewards[18].Circlet = 1267860;//Circlet
            GachaRewards[18].Wings = 1267870;//Wings
            GachaRewards[18].Stompers = 1267880;//Stompers
            GachaRewards[18].Shields = 1267890;//Shields
            GachaRewards[18].Mask = 1267900;//Mask  
        }

        private bool CheckItemExistsGacha(uint itemindex, Session p)
        {
            for (int x = 0; x < p.Inventory.InventoryList.Count; x += 1)
            {
                if (p.Inventory.InventoryList[x].ItemID == itemindex && p.Inventory.InventoryList[x].Quantity != -1)
                {
                    return true;
                }
            }
            return false;
        }

        private sItem ItemGachaExists(uint itemindex, Session p)
        {
            for (int x = 0; x < p.Inventory.InventoryList.Count; x += 1)
            {
                if (p.Inventory.InventoryList[x].ItemID == itemindex)
                {
                    return p.Inventory.InventoryList[x];
                }
            }
            return p.Inventory.InventoryList[0];
        }

        private void RewardsSet1(int charid)
        {
            Set1[0] = 627290; //PEDRA  de Fortificaçao
            Set1[1] = 42340;//GC Club
            Set1[2] = GachaRewards[charid].Helm;
            Set1[3] = GachaRewards[charid].UpperArmor;
            Set1[4] = GachaRewards[charid].LowerArmor;
            Set1[5] = GachaRewards[charid].Gloves;
            Set1[6] = GachaRewards[charid].Shoes;
            Set1[7] = GachaRewards[charid].Cloak;
        }

        private void RewardsSet2(int charid)
        {
            Set2[0] = 627290; //PEDRA  de Fortificaçao
            Set2[1] = 42340;
            Set2[2] = GachaRewards[charid].Circlet;
            Set2[3] = GachaRewards[charid].Wings;
            Set2[4] = GachaRewards[charid].Stompers;
            Set2[5] = GachaRewards[charid].Shields;
            Set2[6] = GachaRewards[charid].Mask;
        }

        public void Depot_Char_tab(Session player, ReadBuffer Reader)
        {
            Reader.Jump(2);
            player.Account.CurrentCharacter = (byte)Reader.Int();

            WriteBuffer Write = new WriteBuffer();
            Write.Int(5);
            Write.Byte(0);
            Write.Byte((byte)player.Account.CurrentCharacter);
            Write.HexArray("01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
            player.Session_Send(Write, 1343);
        }

        public void Gacha_Reward_List(Session player, ReadBuffer Reader)
        {
            int SelectSystem = Reader.Int();
            System = SelectSystem;
            Gem = Reader.UInt();
            int charid = 0;
            charid = player.Account.CurrentCharacter;
            Log.Write("System::{0}", SelectSystem);

            if (SelectSystem == 0)
            {
                LoadSR0();
            }
            else if (SelectSystem > 0)
            {
                LoadSR1();
            }
            WriteBuffer Write = new WriteBuffer();

            //Write.HexArray("00 00 00 16 00 0C 44 00 01 00 00 00 02 00 00 00 00 00 00 00 06 00 0C FE 7C 00 0C FE 86 00 0C FE 90 00 0C FE 9A 00 0C FE A4 00 0C FE AE 00 00 00 01 00 00 00 05 00 0C FE F4 00 0C FE FE 00 0C FF 08 00 0C FF 12 00 0C FF 26 00 00 00 06 00 00 00 1E 00 00 00 02 00 00 00 28 00 00 00 02 00 00 00 32 00 00 00 03 00 00 00 3C 00 00 00 03 00 00 00 46 00 00 00 04 00 00 00 50 00 00 00 05 00 00 00 00");
            Write.Int(SelectSystem);
            Write.UInt(Gem);
            Write.HexArray("01 00 00 00 02 00 00 00 00");
            Write.Int(6);
            Write.UInt(GachaRewards[charid].Helm);
            Write.UInt(GachaRewards[charid].UpperArmor);
            Write.UInt(GachaRewards[charid].LowerArmor);
            Write.UInt(GachaRewards[charid].Gloves);
            Write.UInt(GachaRewards[charid].Shoes);
            Write.UInt(GachaRewards[charid].Cloak);
            Write.Int(1);
            Write.Int(5);
            Write.UInt(GachaRewards[charid].Circlet);
            Write.UInt(GachaRewards[charid].Wings);
            Write.UInt(GachaRewards[charid].Stompers);
            Write.UInt(GachaRewards[charid].Shields);
            Write.UInt(GachaRewards[charid].Mask);
            Write.Int(8);
            Write.Int(10);
            Write.Int(2);
            Write.Int(20);
            Write.Int(2);
            Write.Int(30);
            Write.HexArray("00 00 00 02 00 00 00 28 00 00 00 02 00 00 00 32 00 00 00 03 00 00 00 3C 00 00 00 03 00 00 00 46 00 00 00 04 00 00 00 50 00 00 00 05 00 00 00 00");
            player.Session_Send(Write, 444);
        }

        public void Gacha_SET_Reward_List(Session player, ReadBuffer Reader)
        {
            //Esse Packet Mostra o gacha do inicio
            WriteBuffer Write = new WriteBuffer();
            int SelectSystem = Reader.Int();
            int itemID = Reader.Int();
            Log.Write("System2::{0}", SelectSystem);
            if (SelectSystem == 0)
            {
                LoadSR0();
            }
            else if (SelectSystem > 0)
            {
                LoadSR1();
            }
            Write.Int(SelectSystem);
            Write.Int(itemID);
            Write.HexArray("01 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 01");
            Write.UInt(GachaRewards[player.Account.CurrentCharacter].Weapon[0]);//Weapon
            Write.HexArray("00 00 00 01 00 00 00 01");
            Write.UInt(Pet);//PET        
            player.Session_Send(Write, 446);
        }

        public void Gacha_LevelSet(Session player, ReadBuffer reader)
        {
            int unk = reader.Int();
            int gem = reader.Int();
            reader.Jump(8);
            uint itemid = reader.UInt();
            WriteBuffer write = new WriteBuffer();
            for (int i = 0; i < player.Inventory.InventoryList.Count; i++)
            {
                if (player.Inventory.InventoryList[i].ItemID == itemid)
                {
                    write.Int(1);
                    player.Session_Send(write, 463);
                    return;
                }
            }
            write.Int(0);
            write.Int(unk);
            write.Int(gem);
            write.Int(0);
            write.Int(1);
            write.UInt(itemid);
            write.Int(1);
            write.Int(player.Inventory.InventoryList.Count);
            write.HexArray("FF FF FF FF FF FF FF FF 00 03 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 18 01 41 C8 00 00 01 1C 01 40 40 00 00 01 00 00 00 00 00 00 00 00 00 10 0B 7F F8 00 90 00 F2 FF FF FF FF 00 00 03 00 00 00 00 00 00 00 00 00 00 00 00 00");
            player.Session_Send(write, 463);
            player.Inventory.AddItem(player.Account.Login, itemid, -1, 521512850);
        }
            
        public void Gacha_Action(Session player, ReadBuffer Reader)
        {
            try
            {
                player.Inventory.SendInventory(player);
                WriteBuffer Write = new WriteBuffer();
                int CharID = Reader.Int();
                int Set = Reader.Int();
                int level = Reader.Int();
                int Gema = Reader.Int();
                int quantity = 0;
                bool hasUpdateItem = false;
                uint itemuid = 0;
                Level = level;

                Random random = new Random();
                uint SortedItem = 0;
                if (Set == 0)
                {
                    int randomSet1 = random.Next(Set1.Length);
                    RewardsSet1(player.Account.CurrentCharacter);
                    SortedItem = Set1[randomSet1];
                }
                else
                {
                    int randomSet = random.Next(Set2.Length);
                    RewardsSet2(player.Account.CurrentCharacter);
                    SortedItem = Set2[randomSet];
                }

                Querys.CheckItemExistGacha(player.Account.Login, SortedItem);

                int QuantityGem = 0;
                uint gemitemuid = 0;
                for (int i = 0; i < player.Inventory.InventoryList.Count; i++)
                {
                    if (player.Inventory.InventoryList[i].ItemID == Gema)
                    {
                        gemitemuid = player.Inventory.InventoryList[i].ItemUID;
                        QuantityGem = player.Inventory.InventoryList[i].Quantity;
                        if (QuantityGem != 0 && player.Inventory.InventoryList[i].Quantity != 0)
                        {
                            Querys.Execute_UpdateQuantity(player.Account.Login, Gema, player.Inventory.InventoryList[i].Quantity - 1, itemuid);
                        }
                    }
                }

                int QuantityScroll = 0;
                uint scrollitemuid = 0;
                for (int i = 0; i < player.Inventory.InventoryList.Count; i++)
                {
                    if (player.Inventory.InventoryList[i].ItemID == 102030)
                    {
                        scrollitemuid = player.Inventory.InventoryList[i].ItemUID;
                        QuantityScroll = player.Inventory.InventoryList[i].Quantity;
                        Querys.Execute_UpdateQuantity(player.Account.Login, 102030, player.Inventory.InventoryList[i].Quantity - 1, itemuid);
                    }
                }

                for (int i = 0; i < player.Inventory.InventoryList.Count; i++)
                {
                    if (player.Inventory.InventoryList[i].ItemID == SortedItem && player.Inventory.InventoryList[i].RequiredLevel == Level)
                    {
                        SortedItem = 627290;
                    }
                }
                itemuid = player.Inventory.GetUID();
                int _quantity = Querys.CheckItemExistGacha(player.Account.Login, SortedItem);
                if (_quantity == -1)
                {
                }
                else if (_quantity == 0)
                {
                }
                else if (_quantity > 0)
                {
                    quantity += _quantity;
                    Querys.Execute_UpdateQuantityGacha(player.Account.Login, SortedItem, quantity, itemuid);
                    hasUpdateItem = true;
                    for (int i = 0; i < player.Inventory.InventoryList.Count; i++)
                    {
                        if (player.Inventory.InventoryList[i].ItemID == SortedItem)
                        {
                            itemuid = player.Inventory.InventoryList[i].ItemUID;
                        }
                    }
                }

                if (SortedItem == 0)
                    SortedItem = 72060;

                Write.Int(0);
                Write.Int(CharID);
                Write.Int(Gema);
                Write.Int(0);
                Write.UInt(gemitemuid);
                Write.Int(QuantityGem);//Restantes GEM
                Write.Int(QuantityGem);//Restantes GEM
                Write.HexArray("00 00 FF FF 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0E 00 00 00 00 00 00 00 00");
                Write.Int(102030);
                Write.Int(0);
                Write.UInt(scrollitemuid);
                Write.Int(QuantityScroll);//Restantes Scroll
                Write.Int(QuantityScroll);//Restantes Scroll       
                if (quantity == -1)
                {
                    Write.Byte(3);
                }
                else
                {
                    Write.Byte(2);
                }
                Write.HexArray("00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                Write.Int(Level);
                Write.Int(1);
                Write.UInt(SortedItem);//00 00 A5 64 // GC Club
                Write.Int(0);
                Write.UInt(itemuid);
                if (SortedItem == 627290)
                {
                    quantity = 1;
                }
                else if (SortedItem == 42340)
                {
                    quantity = 1;
                }
                else
                {
                    quantity = -1;
                }
                Write.Int(quantity);
                Write.Int(quantity);
                Write.HexArray("00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                List<attribute> _attrib = new List<attribute>();
                for (int x = 0; x < 4; x++)
                {
                    _attrib.Add(new attribute() { attId = 255, percent = 0 });
                    Querys.Execute_InsertAttribute(player.Account.Login, itemuid, 255, 0);
                }
                Write.Int(_attrib.Count);
                for (byte x = 0; x < _attrib.Count; x++)
                {
                    Write.Byte(x);
                    Write.Byte(_attrib[x].attId);
                    Write.Byte(1);
                    Write.UShort((ushort)(15800 + (15 * _attrib[x].percent)));
                    Write.Short(0);
                }
                Write.HexArray("00 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00");
                player.Session_Send(Write, 448);

                if (hasUpdateItem == false)
                {
                    if (CheckItemExistsGacha(SortedItem, player) && quantity != -1)//checa se o item ja existe e se a quantidade é -1
                    {
                        //se o item existir e a quantidade for -1 ele continua
                        sItem currentItem = ItemGachaExists(SortedItem, player);
                        itemuid = currentItem.ItemUID;
                        quantity += currentItem.Quantity;
                        player.Inventory.UpdateItem(player.Account.Login, SortedItem, quantity, itemuid);
                        player.Inventory.InventoryList.Remove(currentItem);
                    }
                    else
                    {
                        //se o item não existir ou a quantidade não for -1 ele faz isso
                        if (quantity == -1)//se essa parte vem de uma checagem "se não for -1" ,pra que esse if checando se é -1, pois só vai chegar aqui se for -1 então sempre adc 3 lendario
                        {
                            player.Inventory.AddItem(player.Account.Login, SortedItem, quantity, player.Inventory.GetUID(), 3, -1, (byte)Level,_attrib);
                        }
                        else
                        {
                            //nunca ir chegar aqui...
                            player.Inventory.AddItem(player.Account.Login, SortedItem, quantity, player.Inventory.GetUID(), 2, -1, (byte)Level, _attrib);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Write("{0}\n{1}", ex.Message, ex.StackTrace);
            }
        }

        private void LoadSR0()
        {
            //Elesis 
            GachaRewards[0].Weapon = new uint[4];//total de Armas
            GachaRewards[0].Weapon[0] = 1087770;//Arma 1º Classe
            GachaRewards[0].Weapon[1] = 1087780;//Arma 2º Classe
            GachaRewards[0].Weapon[2] = 1087790;//Arma 3º Classe
            GachaRewards[0].Weapon[3] = 1087800;//Arma 4º Classe

            GachaRewards[0].Helm = 1086590;//Helm
            GachaRewards[0].UpperArmor = 1086600;//Upper Armor
            GachaRewards[0].LowerArmor = 1086610;//Lower Armor
            GachaRewards[0].Gloves = 1086620;//Gloves
            GachaRewards[0].Shoes = 1086630;//Shoes
            GachaRewards[0].Cloak = 1086640;//Cloak
            GachaRewards[0].Circlet = 1088240;//Circlet
            GachaRewards[0].Wings = 1088250;//Wings
            GachaRewards[0].Stompers = 1085750;//Stompers
            GachaRewards[0].Shields = 1088270;//Shields
            GachaRewards[0].Mask = 1088920;//Mask            

            //Lire
            GachaRewards[1].Weapon = new uint[4];//total de Armas
            GachaRewards[1].Weapon[0] = 1087810;//Arma 1º Classe
            GachaRewards[1].Weapon[1] = 1087820;//Arma 2º Classe
            GachaRewards[1].Weapon[2] = 1087830;//Arma 3º Classe
            GachaRewards[1].Weapon[3] = 1087840;//Arma 4º Classe

            GachaRewards[1].Helm = 1086660;//Helm
            GachaRewards[1].UpperArmor = 1086670;//Upper Armor
            GachaRewards[1].LowerArmor = 1086680;//Lower Armor
            GachaRewards[1].Gloves = 1086690;//Gloves
            GachaRewards[1].Shoes = 1086700;//Shoes
            GachaRewards[1].Cloak = 1086710;//Cloak
            GachaRewards[1].Circlet = 1088280;//Circlet
            GachaRewards[1].Wings = 1088290;//Wings
            GachaRewards[1].Stompers = 1088300;//Stompers
            GachaRewards[1].Shields = 1088310;//Shields
            GachaRewards[1].Mask = 1088930;//Mask     

            //Arme
            GachaRewards[2].Weapon = new uint[4];//total de Armas
            GachaRewards[2].Weapon[0] = 1087850;//Arma 1º Classe
            GachaRewards[2].Weapon[1] = 1087860;//Arma 2º Classe
            GachaRewards[2].Weapon[2] = 1087870;//Arma 3º Classe
            GachaRewards[2].Weapon[3] = 1087880;//Arma 4º Classe

            GachaRewards[2].Helm = 1086730;//Helm
            GachaRewards[2].UpperArmor = 1086740;//Upper Armor
            GachaRewards[2].LowerArmor = 1086750;//Lower Armor
            GachaRewards[2].Gloves = 1086760;//Gloves
            GachaRewards[2].Shoes = 1086770;//Shoes
            GachaRewards[2].Cloak = 1086780;//Cloak
            GachaRewards[2].Circlet = 1088320;//Circlet
            GachaRewards[2].Wings = 1088330;//Wings
            GachaRewards[2].Stompers = 1088340;//Stompers
            GachaRewards[2].Shields = 1088350;//Shields
            GachaRewards[2].Mask = 1088940;//Mask  

            //Lass
            GachaRewards[3].Weapon = new uint[4];//total de Armas
            GachaRewards[3].Weapon[0] = 1087890;//Arma 1º Classe
            GachaRewards[3].Weapon[1] = 1087900;//Arma 2º Classe
            GachaRewards[3].Weapon[2] = 1087910;//Arma 3º Classe
            GachaRewards[3].Weapon[3] = 1087920;//Arma 4º Classe

            GachaRewards[3].Helm = 1086800;//Helm
            GachaRewards[3].UpperArmor = 1086810;//Upper Armor
            GachaRewards[3].LowerArmor = 1086820;//Lower Armor
            GachaRewards[3].Gloves = 1086830;//Gloves
            GachaRewards[3].Shoes = 1086840;//Shoes
            GachaRewards[3].Cloak = 1086850;//Cloak
            GachaRewards[3].Circlet = 1088360;//Circlet
            GachaRewards[3].Wings = 1088370;//Wings
            GachaRewards[3].Stompers = 1088380;//Stompers
            GachaRewards[3].Shields = 1088390;//Shields
            GachaRewards[3].Mask = 1088950;//Mask  

            //Ryan
            GachaRewards[4].Weapon = new uint[4];//total de Armas
            GachaRewards[4].Weapon[0] = 1087930;//Arma 1º Classe
            GachaRewards[4].Weapon[1] = 1087940;//Arma 2º Classe
            GachaRewards[4].Weapon[2] = 1087950;//Arma 3º Classe
            GachaRewards[4].Weapon[3] = 1087960;//Arma 4º Classe

            GachaRewards[4].Helm = 1086870;//Helm
            GachaRewards[4].UpperArmor = 1086880;//Upper Armor
            GachaRewards[4].LowerArmor = 1086890;//Lower Armor
            GachaRewards[4].Gloves = 1086900;//Gloves
            GachaRewards[4].Shoes = 1086910;//Shoes
            GachaRewards[4].Cloak = 1086920;//Cloak
            GachaRewards[4].Circlet = 1088400;//Circlet
            GachaRewards[4].Wings = 1088410;//Wings
            GachaRewards[4].Stompers = 1088420;//Stompers
            GachaRewards[4].Shields = 1088430;//Shields
            GachaRewards[4].Mask = 1088960;//Mask  

            //Ronan
            GachaRewards[5].Weapon = new uint[4];//total de Armas
            GachaRewards[5].Weapon[0] = 1087970;//Arma 1º Classe
            GachaRewards[5].Weapon[1] = 1087980;//Arma 2º Classe
            GachaRewards[5].Weapon[2] = 1087990;//Arma 3º Classe
            GachaRewards[5].Weapon[3] = 1088000;//Arma 4º Classe

            GachaRewards[5].Helm = 1086940;//Helm
            GachaRewards[5].UpperArmor = 1086950;//Upper Armor
            GachaRewards[5].LowerArmor = 1086960;//Lower Armor
            GachaRewards[5].Gloves = 1086970;//Gloves
            GachaRewards[5].Shoes = 1086980;//Shoes
            GachaRewards[5].Cloak = 1086990;//Cloak
            GachaRewards[5].Circlet = 1088440;//Circlet
            GachaRewards[5].Wings = 1088450;//Wings
            GachaRewards[5].Stompers = 1088460;//Stompers
            GachaRewards[5].Shields = 1088470;//Shields
            GachaRewards[5].Mask = 1088970;//Mask  

            //Amy
            GachaRewards[6].Weapon = new uint[4];//total de Armas
            GachaRewards[6].Weapon[0] = 1088010;//Arma 1º Classe
            GachaRewards[6].Weapon[1] = 1088020;//Arma 2º Classe
            GachaRewards[6].Weapon[2] = 1088030;//Arma 3º Classe
            GachaRewards[6].Weapon[3] = 1088040;//Arma 4º Classe

            GachaRewards[6].Helm = 1087010;//Helm
            GachaRewards[6].UpperArmor = 1087020;//Upper Armor
            GachaRewards[6].LowerArmor = 1087030;//Lower Armor
            GachaRewards[6].Gloves = 1087040;//Gloves
            GachaRewards[6].Shoes = 1087050;//Shoes
            GachaRewards[6].Cloak = 1087060;//Cloak
            GachaRewards[6].Circlet = 1088480;//Circlet
            GachaRewards[6].Wings = 1088490;//Wings
            GachaRewards[6].Stompers = 1088500;//Stompers
            GachaRewards[6].Shields = 1088510;//Shields
            GachaRewards[6].Mask = 1088980;//Mask  

            //Jin
            GachaRewards[7].Weapon = new uint[4];//total de Armas
            GachaRewards[7].Weapon[0] = 1088050;//Arma 1º Classe
            GachaRewards[7].Weapon[1] = 1088060;//Arma 2º Classe
            GachaRewards[7].Weapon[2] = 1088070;//Arma 3º Classe
            GachaRewards[7].Weapon[3] = 1088080;//Arma 4º Classe

            GachaRewards[7].Helm = 1087080;//Helm
            GachaRewards[7].UpperArmor = 1087090;//Upper Armor
            GachaRewards[7].LowerArmor = 1087100;//Lower Armor
            GachaRewards[7].Gloves = 1087110;//Gloves
            GachaRewards[7].Shoes = 1087120;//Shoes
            GachaRewards[7].Cloak = 1087130;//Cloak
            GachaRewards[7].Circlet = 1088520;//Circlet
            GachaRewards[7].Wings = 1088530;//Wings
            GachaRewards[7].Stompers = 1088540;//Stompers
            GachaRewards[7].Shields = 1088550;//Shields
            GachaRewards[7].Mask = 1088990;//Mask  

            //Sieghart
            GachaRewards[8].Weapon = new uint[4];//total de Armas
            GachaRewards[8].Weapon[0] = 1088090;//Arma 1º Classe
            GachaRewards[8].Weapon[1] = 1088100;//Arma 2º Classe
            GachaRewards[8].Weapon[2] = 1088110;//Arma 3º Classe
            GachaRewards[8].Weapon[3] = 1088120;//Arma 4º Classe

            GachaRewards[8].Helm = 1087150;//Helm
            GachaRewards[8].UpperArmor = 1087160;//Upper Armor
            GachaRewards[8].LowerArmor = 1087170;//Lower Armor
            GachaRewards[8].Gloves = 1087180;//Gloves
            GachaRewards[8].Shoes = 1087190;//Shoes
            GachaRewards[8].Cloak = 1087200;//Cloak
            GachaRewards[8].Circlet = 1088560;//Circlet
            GachaRewards[8].Wings = 1088570;//Wings
            GachaRewards[8].Stompers = 1088580;//Stompers
            GachaRewards[8].Shields = 1088590;//Shields
            GachaRewards[8].Mask = 1089000;//Mask  

            //Mari
            GachaRewards[9].Weapon = new uint[4];//total de Armas
            GachaRewards[9].Weapon[0] = 1088130;//Arma 1º Classe
            GachaRewards[9].Weapon[1] = 1088140;//Arma 2º Classe
            GachaRewards[9].Weapon[2] = 1088150;//Arma 3º Classe
            GachaRewards[9].Weapon[3] = 1088160;//Arma 4º Classe

            GachaRewards[9].Helm = 1087220;//Helm
            GachaRewards[9].UpperArmor = 1087230;//Upper Armor
            GachaRewards[9].LowerArmor = 1087240;//Lower Armor
            GachaRewards[9].Gloves = 1087250;//Gloves
            GachaRewards[9].Shoes = 1087260;//Shoes
            GachaRewards[9].Cloak = 1087270;//Cloak
            GachaRewards[9].Circlet = 1088600;//Circlet
            GachaRewards[9].Wings = 1088610;//Wings
            GachaRewards[9].Stompers = 1088620;//Stompers
            GachaRewards[9].Shields = 1088630;//Shields
            GachaRewards[9].Mask = 1089010;//Mask  

            //Dio
            GachaRewards[10].Weapon = new uint[1];//total de Armas
            GachaRewards[10].Weapon[0] = 1088170;//Arma 1º Classe

            GachaRewards[10].Helm = 1087290;//Helm
            GachaRewards[10].UpperArmor = 1087300;//Upper Armor
            GachaRewards[10].LowerArmor = 1087310;//Lower Armor
            GachaRewards[10].Gloves = 1087320;//Gloves
            GachaRewards[10].Shoes = 1087330;//Shoes
            GachaRewards[10].Cloak = 1087340;//Cloak
            GachaRewards[10].Circlet = 1088640;//Circlet
            GachaRewards[10].Wings = 1088650;//Wings
            GachaRewards[10].Stompers = 1088660;//Stompers
            GachaRewards[10].Shields = 1088670;//Shields
            GachaRewards[10].Mask = 1089020;//Mask  

            //Zero
            GachaRewards[11].Weapon = new uint[1];//total de Armas
            GachaRewards[11].Weapon[0] = 1088180;//Arma 1º Classe

            GachaRewards[11].Helm = 1087360;//Helm
            GachaRewards[11].UpperArmor = 1087370;//Upper Armor
            GachaRewards[11].LowerArmor = 1087380;//Lower Armor
            GachaRewards[11].Gloves = 1087390;//Gloves
            GachaRewards[11].Shoes = 1087400;//Shoes
            GachaRewards[11].Cloak = 1087410;//Cloak
            GachaRewards[11].Circlet = 1088680;//Circlet
            GachaRewards[11].Wings = 1088690;//Wings
            GachaRewards[11].Stompers = 1088700;//Stompers
            GachaRewards[11].Shields = 1088710;//Shields
            GachaRewards[11].Mask = 1089030;//Mask

            //Rey
            GachaRewards[12].Weapon = new uint[1];//total de Armas
            GachaRewards[12].Weapon[0] = 1088190;//Arma 1º Classe

            GachaRewards[12].Helm = 1087430;//Helm
            GachaRewards[12].UpperArmor = 1087440;//Upper Armor
            GachaRewards[12].LowerArmor = 1087450;//Lower Armor
            GachaRewards[12].Gloves = 1087460;//Gloves
            GachaRewards[12].Shoes = 1087470;//Shoes
            GachaRewards[12].Cloak = 1087480;//Cloak
            GachaRewards[12].Circlet = 1088720;//Circlet
            GachaRewards[12].Wings = 1088730;//Wings
            GachaRewards[12].Stompers = 1088740;//Stompers
            GachaRewards[12].Shields = 1088750;//Shields
            GachaRewards[12].Mask = 1089040;//Mask  

            //Lupus
            GachaRewards[13].Weapon = new uint[1];//total de Armas
            GachaRewards[13].Weapon[0] = 1088200;//Arma 1º Classe

            GachaRewards[13].Helm = 1087500;//Helm
            GachaRewards[13].UpperArmor = 1087510;//Upper Armor
            GachaRewards[13].LowerArmor = 1087520;//Lower Armor
            GachaRewards[13].Gloves = 1087530;//Gloves
            GachaRewards[13].Shoes = 1087540;//Shoes
            GachaRewards[13].Cloak = 1087550;//Cloak
            GachaRewards[13].Circlet = 1088760;//Circlet
            GachaRewards[13].Wings = 1088770;//Wings
            GachaRewards[13].Stompers = 1088780;//Stompers
            GachaRewards[13].Shields = 1088790;//Shields
            GachaRewards[13].Mask = 1089050;//Mask  

            //Lin
            GachaRewards[14].Weapon = new uint[1];//total de Armas
            GachaRewards[14].Weapon[0] = 1088210;//Arma 1º Classe

            GachaRewards[14].Helm = 1087570;//Helm
            GachaRewards[14].UpperArmor = 1087580;//Upper Armor
            GachaRewards[14].LowerArmor = 1087590;//Lower Armor
            GachaRewards[14].Gloves = 1087600;//Gloves
            GachaRewards[14].Shoes = 1087610;//Shoes
            GachaRewards[14].Cloak = 1087620;//Cloak
            GachaRewards[14].Circlet = 1088800;//Circlet
            GachaRewards[14].Wings = 1088810;//Wings
            GachaRewards[14].Stompers = 1088820;//Stompers
            GachaRewards[14].Shields = 1088830;//Shields
            GachaRewards[14].Mask = 1089060;//Mask  

            //Azin
            GachaRewards[15].Weapon = new uint[1];//total de Armas
            GachaRewards[15].Weapon[0] = 1088220;//Arma 1º Classe

            GachaRewards[15].Helm = 1087640;//Helm
            GachaRewards[15].UpperArmor = 1087650;//Upper Armor
            GachaRewards[15].LowerArmor = 1087660;//Lower Armor
            GachaRewards[15].Gloves = 1087670;//Gloves
            GachaRewards[15].Shoes = 1087680;//Shoes
            GachaRewards[15].Cloak = 1087690;//Cloak
            GachaRewards[15].Circlet = 1088840;//Circlet
            GachaRewards[15].Wings = 1088850;//Wings
            GachaRewards[15].Stompers = 1088860;//Stompers
            GachaRewards[15].Shields = 1088870;//Shields
            GachaRewards[15].Mask = 1089070;//Mask  

            //Holy
            GachaRewards[16].Weapon = new uint[1];//total de Armas
            GachaRewards[16].Weapon[0] = 1088230;//Arma 1º Classe

            GachaRewards[16].Helm = 1087710;//Helm
            GachaRewards[16].UpperArmor = 1087720;//Upper Armor
            GachaRewards[16].LowerArmor = 1087730;//Lower Armor
            GachaRewards[16].Gloves = 1087740;//Gloves
            GachaRewards[16].Shoes = 1087750;//Shoes
            GachaRewards[16].Cloak = 1087760;//Cloak
            GachaRewards[16].Circlet = 1088880;//Circlet
            GachaRewards[16].Wings = 1088890;//Wings
            GachaRewards[16].Stompers = 1088900;//Stompers
            GachaRewards[16].Shields = 1088910;//Shields
            GachaRewards[16].Mask = 1089080;//Mask  

            //Edel
            GachaRewards[17].Weapon = new uint[4];//total de Armas
            GachaRewards[17].Weapon[0] = 1172270;//Arma 1º Classe

            GachaRewards[17].Helm = 1170760;//Helm
            GachaRewards[17].UpperArmor = 1170770;//Upper Armor
            GachaRewards[17].LowerArmor = 1170780;//Lower Armor
            GachaRewards[17].Gloves = 1170790;//Gloves
            GachaRewards[17].Shoes = 1170800;//Shoes
            GachaRewards[17].Cloak = 1170810;//Cloak
            GachaRewards[17].Circlet = 1178010;//Circlet
            GachaRewards[17].Wings = 1178020;//Wings
            GachaRewards[17].Stompers = 1178030;//Stompers
            GachaRewards[17].Shields = 1178040;//Shields
            GachaRewards[17].Mask = 1178050;//Mask  

            //Veigas
            GachaRewards[18].Weapon = new uint[4];//total de Armas
            GachaRewards[18].Weapon[0] = 1262300;//Arma 1º Classe

            GachaRewards[18].Helm = 1260800;//Helm
            GachaRewards[18].UpperArmor = 1260810;//Upper Armor
            GachaRewards[18].LowerArmor = 1260820;//Lower Armor
            GachaRewards[18].Gloves = 1260830;//Gloves
            GachaRewards[18].Shoes = 1260840;//Shoes
            GachaRewards[18].Cloak = 1260850;//Cloak
            GachaRewards[18].Circlet = 1267860;//Circlet
            GachaRewards[18].Wings = 1267870;//Wings
            GachaRewards[18].Stompers = 1267880;//Stompers
            GachaRewards[18].Shields = 1267890;//Shields
            GachaRewards[18].Mask = 1267900;//Mask  
        }

        private void LoadSR1()
        {
            GachaRewards[0].Weapon = new uint[4];//total de Armas
            GachaRewards[0].Weapon[0] = 955460;//Arma 1º Classe
            GachaRewards[0].Weapon[1] = 955470;//Arma 2º Classe
            GachaRewards[0].Weapon[2] = 955480;//Arma 3º Classe
            GachaRewards[0].Weapon[3] = 955490;//Arma 4º Classe

            GachaRewards[0].Helm = 954280;//Helm
            GachaRewards[0].UpperArmor = 954290;//Upper Armor
            GachaRewards[0].LowerArmor = 954300;//Lower Armor
            GachaRewards[0].Gloves = 954310;//Gloves
            GachaRewards[0].Shoes = 954320;//Shoes
            GachaRewards[0].Cloak = 954330;//Cloak
            GachaRewards[0].Circlet = 955930;//Circlet
            GachaRewards[0].Wings = 955940;//Wings
            GachaRewards[0].Stompers = 955950;//Stompers
            GachaRewards[0].Shields = 955960;//Shields
            GachaRewards[0].Mask = 956610;//Mask            

            //Lire
            GachaRewards[1].Weapon = new uint[4];//total de Armas
            GachaRewards[1].Weapon[0] = 955500;//Arma 1º Classe
            GachaRewards[1].Weapon[1] = 955510;//Arma 2º Classe
            GachaRewards[1].Weapon[2] = 955520;//Arma 3º Classe
            GachaRewards[1].Weapon[3] = 955530;//Arma 4º Classe

            GachaRewards[1].Helm = 954350;//Helm
            GachaRewards[1].UpperArmor = 954360;//Upper Armor
            GachaRewards[1].LowerArmor = 954370;//Lower Armor
            GachaRewards[1].Gloves = 954380;//Gloves
            GachaRewards[1].Shoes = 954390;//Shoes
            GachaRewards[1].Cloak = 954400;//Cloak
            GachaRewards[1].Circlet = 955970;//Circlet
            GachaRewards[1].Wings = 955980;//Wings
            GachaRewards[1].Stompers = 955990;//Stompers
            GachaRewards[1].Shields = 956000;//Shields
            GachaRewards[1].Mask = 956620;//Mask     

            //Arme
            GachaRewards[2].Weapon = new uint[4];//total de Armas
            GachaRewards[2].Weapon[0] = 955540;//Arma 1º Classe
            GachaRewards[2].Weapon[1] = 955550;//Arma 2º Classe
            GachaRewards[2].Weapon[2] = 955560;//Arma 3º Classe
            GachaRewards[2].Weapon[3] = 955570;//Arma 4º Classe

            GachaRewards[2].Helm = 954420;//Helm
            GachaRewards[2].UpperArmor = 954430;//Upper Armor
            GachaRewards[2].LowerArmor = 954440;//Lower Armor
            GachaRewards[2].Gloves = 954450;//Gloves
            GachaRewards[2].Shoes = 954460;//Shoes
            GachaRewards[2].Cloak = 954470;//Cloak
            GachaRewards[2].Circlet = 956010;//Circlet
            GachaRewards[2].Wings = 956020;//Wings
            GachaRewards[2].Stompers = 956030;//Stompers
            GachaRewards[2].Shields = 956040;//Shields
            GachaRewards[2].Mask = 956630;//Mask  

            //Lass
            GachaRewards[3].Weapon = new uint[4];//total de Armas
            GachaRewards[3].Weapon[0] = 955580;//Arma 1º Classe
            GachaRewards[3].Weapon[1] = 955590;//Arma 2º Classe
            GachaRewards[3].Weapon[2] = 955600;//Arma 3º Classe
            GachaRewards[3].Weapon[3] = 955610;//Arma 4º Classe

            GachaRewards[3].Helm = 954490;//Helm
            GachaRewards[3].UpperArmor = 954500;//Upper Armor
            GachaRewards[3].LowerArmor = 954510;//Lower Armor
            GachaRewards[3].Gloves = 954520;//Gloves
            GachaRewards[3].Shoes = 954530;//Shoes
            GachaRewards[3].Cloak = 954540;//Cloak
            GachaRewards[3].Circlet = 956050;//Circlet
            GachaRewards[3].Wings = 956060;//Wings
            GachaRewards[3].Stompers = 956070;//Stompers
            GachaRewards[3].Shields = 956080;//Shields
            GachaRewards[3].Mask = 956640;//Mask  

            //Ryan
            GachaRewards[4].Weapon = new uint[4];//total de Armas
            GachaRewards[4].Weapon[0] = 955620;//Arma 1º Classe
            GachaRewards[4].Weapon[1] = 955630;//Arma 2º Classe
            GachaRewards[4].Weapon[2] = 955640;//Arma 3º Classe
            GachaRewards[4].Weapon[3] = 955650;//Arma 4º Classe

            GachaRewards[4].Helm = 954560;//Helm
            GachaRewards[4].UpperArmor = 954570;//Upper Armor
            GachaRewards[4].LowerArmor = 954580;//Lower Armor
            GachaRewards[4].Gloves = 954590;//Gloves
            GachaRewards[4].Shoes = 954600;//Shoes
            GachaRewards[4].Cloak = 954610;//Cloak
            GachaRewards[4].Circlet = 956090;//Circlet
            GachaRewards[4].Wings = 956100;//Wings
            GachaRewards[4].Stompers = 956110;//Stompers
            GachaRewards[4].Shields = 956120;//Shields
            GachaRewards[4].Mask = 956650;//Mask  

            //Ronan
            GachaRewards[5].Weapon = new uint[4];//total de Armas
            GachaRewards[5].Weapon[0] = 955660;//Arma 1º Classe
            GachaRewards[5].Weapon[1] = 955670;//Arma 2º Classe
            GachaRewards[5].Weapon[2] = 955680;//Arma 3º Classe
            GachaRewards[5].Weapon[3] = 955690;//Arma 4º Classe

            GachaRewards[5].Helm = 954630;//Helm
            GachaRewards[5].UpperArmor = 954640;//Upper Armor
            GachaRewards[5].LowerArmor = 954650;//Lower Armor
            GachaRewards[5].Gloves = 954660;//Gloves
            GachaRewards[5].Shoes = 954670;//Shoes
            GachaRewards[5].Cloak = 954680;//Cloak
            GachaRewards[5].Circlet = 956130;//Circlet
            GachaRewards[5].Wings = 956140;//Wings
            GachaRewards[5].Stompers = 956150;//Stompers
            GachaRewards[5].Shields = 956160;//Shields
            GachaRewards[5].Mask = 956660;//Mask  

            //Amy
            GachaRewards[6].Weapon = new uint[4];//total de Armas
            GachaRewards[6].Weapon[0] = 955700;//Arma 1º Classe
            GachaRewards[6].Weapon[1] = 955710;//Arma 2º Classe
            GachaRewards[6].Weapon[2] = 955720;//Arma 3º Classe
            GachaRewards[6].Weapon[3] = 955730;//Arma 4º Classe

            GachaRewards[6].Helm = 954700;//Helm
            GachaRewards[6].UpperArmor = 954710;//Upper Armor
            GachaRewards[6].LowerArmor = 954720;//Lower Armor
            GachaRewards[6].Gloves = 954730;//Gloves
            GachaRewards[6].Shoes = 954740;//Shoes
            GachaRewards[6].Cloak = 954750;//Cloak
            GachaRewards[6].Circlet = 956170;//Circlet
            GachaRewards[6].Wings = 956180;//Wings
            GachaRewards[6].Stompers = 956190;//Stompers
            GachaRewards[6].Shields = 956200;//Shields
            GachaRewards[6].Mask = 956670;//Mask  

            //Jin
            GachaRewards[7].Weapon = new uint[4];//total de Armas
            GachaRewards[7].Weapon[0] = 955740;//Arma 1º Classe
            GachaRewards[7].Weapon[1] = 955750;//Arma 2º Classe
            GachaRewards[7].Weapon[2] = 955760;//Arma 3º Classe
            GachaRewards[7].Weapon[3] = 955770;//Arma 4º Classe

            GachaRewards[7].Helm = 954770;//Helm
            GachaRewards[7].UpperArmor = 954780;//Upper Armor
            GachaRewards[7].LowerArmor = 954790;//Lower Armor
            GachaRewards[7].Gloves = 954800;//Gloves
            GachaRewards[7].Shoes = 954810;//Shoes
            GachaRewards[7].Cloak = 954820;//Cloak
            GachaRewards[7].Circlet = 956210;//Circlet
            GachaRewards[7].Wings = 956220;//Wings
            GachaRewards[7].Stompers = 956230;//Stompers
            GachaRewards[7].Shields = 956240;//Shields
            GachaRewards[7].Mask = 956680;//Mask  

            //Sieghart
            GachaRewards[8].Weapon = new uint[4];//total de Armas
            GachaRewards[8].Weapon[0] = 955780;//Arma 1º Classe
            GachaRewards[8].Weapon[1] = 955790;//Arma 2º Classe
            GachaRewards[8].Weapon[2] = 955800;//Arma 3º Classe
            GachaRewards[8].Weapon[3] = 955810;//Arma 4º Classe

            GachaRewards[8].Helm = 954840;//Helm
            GachaRewards[8].UpperArmor = 954850;//Upper Armor
            GachaRewards[8].LowerArmor = 954860;//Lower Armor
            GachaRewards[8].Gloves = 954870;//Gloves
            GachaRewards[8].Shoes = 954880;//Shoes
            GachaRewards[8].Cloak = 954890;//Cloak
            GachaRewards[8].Circlet = 956250;//Circlet
            GachaRewards[8].Wings = 956260;//Wings
            GachaRewards[8].Stompers = 956270;//Stompers
            GachaRewards[8].Shields = 956280;//Shields
            GachaRewards[8].Mask = 956690;//Mask  

            //Mari
            GachaRewards[9].Weapon = new uint[4];//total de Armas
            GachaRewards[9].Weapon[0] = 955820;//Arma 1º Classe
            GachaRewards[9].Weapon[1] = 955830;//Arma 2º Classe
            GachaRewards[9].Weapon[2] = 955840;//Arma 3º Classe
            GachaRewards[9].Weapon[3] = 955850;//Arma 4º Classe

            GachaRewards[9].Helm = 954900;//Helm
            GachaRewards[9].UpperArmor = 954920;//Upper Armor
            GachaRewards[9].LowerArmor = 954930;//Lower Armor
            GachaRewards[9].Gloves = 954940;//Gloves
            GachaRewards[9].Shoes = 954950;//Shoes
            GachaRewards[9].Cloak = 954960;//Cloak
            GachaRewards[9].Circlet = 956290;//Circlet
            GachaRewards[9].Wings = 956300;//Wings
            GachaRewards[9].Stompers = 956310;//Stompers
            GachaRewards[9].Shields = 956320;//Shields
            GachaRewards[9].Mask = 956700;//Mask  

            //Dio
            GachaRewards[10].Weapon = new uint[1];//total de Armas
            GachaRewards[10].Weapon[0] = 955860;//Arma 1º Classe

            GachaRewards[10].Helm = 954980;//Helm
            GachaRewards[10].UpperArmor = 954990;//Upper Armor
            GachaRewards[10].LowerArmor = 955000;//Lower Armor
            GachaRewards[10].Gloves = 955010;//Gloves
            GachaRewards[10].Shoes = 955020;//Shoes
            GachaRewards[10].Cloak = 955030;//Cloak
            GachaRewards[10].Circlet = 956330;//Circlet
            GachaRewards[10].Wings = 956340;//Wings
            GachaRewards[10].Stompers = 956350;//Stompers
            GachaRewards[10].Shields = 956360;//Shields
            GachaRewards[10].Mask = 956710;//Mask  

            //Zero
            GachaRewards[11].Weapon = new uint[1];//total de Armas
            GachaRewards[11].Weapon[0] = 955870;//Arma 1º Classe

            GachaRewards[11].Helm = 955050;//Helm
            GachaRewards[11].UpperArmor = 955060;//Upper Armor
            GachaRewards[11].LowerArmor = 955070;//Lower Armor
            GachaRewards[11].Gloves = 955080;//Gloves
            GachaRewards[11].Shoes = 955090;//Shoes
            GachaRewards[11].Cloak = 955100;//Cloak
            GachaRewards[11].Circlet = 956370;//Circlet
            GachaRewards[11].Wings = 956380;//Wings
            GachaRewards[11].Stompers = 956390;//Stompers
            GachaRewards[11].Shields = 956400;//Shields
            GachaRewards[11].Mask = 956720;//Mask

            //Rey
            GachaRewards[12].Weapon = new uint[1];//total de Armas
            GachaRewards[12].Weapon[0] = 955880;//Arma 1º Classe

            GachaRewards[12].Helm = 955120;//Helm
            GachaRewards[12].UpperArmor = 955130;//Upper Armor
            GachaRewards[12].LowerArmor = 955140;//Lower Armor
            GachaRewards[12].Gloves = 955150;//Gloves
            GachaRewards[12].Shoes = 955160;//Shoes
            GachaRewards[12].Cloak = 955170;//Cloak
            GachaRewards[12].Circlet = 956410;//Circlet
            GachaRewards[12].Wings = 956420;//Wings
            GachaRewards[12].Stompers = 956430;//Stompers
            GachaRewards[12].Shields = 956440;//Shields
            GachaRewards[12].Mask = 956730;//Mask  

            //Lupus
            GachaRewards[13].Weapon = new uint[1];//total de Armas
            GachaRewards[13].Weapon[0] = 955890;//Arma 1º Classe

            GachaRewards[13].Helm = 955190;//Helm
            GachaRewards[13].UpperArmor = 955200;//Upper Armor
            GachaRewards[13].LowerArmor = 955210;//Lower Armor
            GachaRewards[13].Gloves = 955220;//Gloves
            GachaRewards[13].Shoes = 955230;//Shoes
            GachaRewards[13].Cloak = 955240;//Cloak
            GachaRewards[13].Circlet = 956450;//Circlet
            GachaRewards[13].Wings = 956460;//Wings
            GachaRewards[13].Stompers = 956470;//Stompers
            GachaRewards[13].Shields = 956480;//Shields
            GachaRewards[13].Mask = 956740;//Mask  

            //Lin
            GachaRewards[14].Weapon = new uint[1];//total de Armas
            GachaRewards[14].Weapon[0] = 955900;//Arma 1º Classe

            GachaRewards[14].Helm = 955260;//Helm
            GachaRewards[14].UpperArmor = 955270;//Upper Armor
            GachaRewards[14].LowerArmor = 955280;//Lower Armor
            GachaRewards[14].Gloves = 955290;//Gloves
            GachaRewards[14].Shoes = 955300;//Shoes
            GachaRewards[14].Cloak = 955310;//Cloak
            GachaRewards[14].Circlet = 956490;//Circlet
            GachaRewards[14].Wings = 956500;//Wings
            GachaRewards[14].Stompers = 956510;//Stompers
            GachaRewards[14].Shields = 956520;//Shields
            GachaRewards[14].Mask = 956750;//Mask  

            //Azin
            GachaRewards[15].Weapon = new uint[1];//total de Armas
            GachaRewards[15].Weapon[0] = 955910;//Arma 1º Classe

            GachaRewards[15].Helm = 955330;//Helm
            GachaRewards[15].UpperArmor = 955340;//Upper Armor
            GachaRewards[15].LowerArmor = 955350;//Lower Armor
            GachaRewards[15].Gloves = 955360;//Gloves
            GachaRewards[15].Shoes = 955370;//Shoes
            GachaRewards[15].Cloak = 955380;//Cloak
            GachaRewards[15].Circlet = 956560;//Circlet
            GachaRewards[15].Wings = 956540;//Wings
            GachaRewards[15].Stompers = 956550;//Stompers
            GachaRewards[15].Shields = 956560;//Shields
            GachaRewards[15].Mask = 956760;//Mask  

            //Holy
            GachaRewards[16].Weapon = new uint[1];//total de Armas
            GachaRewards[16].Weapon[0] = 955920;//Arma 1º Classe

            GachaRewards[16].Helm = 955400;//Helm
            GachaRewards[16].UpperArmor = 955410;//Upper Armor
            GachaRewards[16].LowerArmor = 955420;//Lower Armor
            GachaRewards[16].Gloves = 955430;//Gloves
            GachaRewards[16].Shoes = 955440;//Shoes
            GachaRewards[16].Cloak = 955450;//Cloak
            GachaRewards[16].Circlet = 956570;//Circlet
            GachaRewards[16].Wings = 956580;//Wings
            GachaRewards[16].Stompers = 956590;//Stompers
            GachaRewards[16].Shields = 956600;//Shields
            GachaRewards[16].Mask = 956770;//Mask  

            //Edel
            GachaRewards[17].Weapon = new uint[4];//total de Armas
            GachaRewards[17].Weapon[0] = 1171980;//Arma 1º Classe *Opção 2 id - 1171990

            GachaRewards[17].Helm = 1166900;//Helm
            GachaRewards[17].UpperArmor = 1166910;//Upper Armor
            GachaRewards[17].LowerArmor = 1166920;//Lower Armor
            GachaRewards[17].Gloves = 1166930;//Gloves
            GachaRewards[17].Shoes = 1166940;//Shoes
            GachaRewards[17].Cloak = 1166950;//Cloak
            GachaRewards[17].Circlet = 1175790;//Circlet
            GachaRewards[17].Wings = 1175800;//Wings
            GachaRewards[17].Stompers = 1175810;//Stompers
            GachaRewards[17].Shields = 1175870;//Shields
            GachaRewards[17].Mask = 1175880;//Mask  

            //Veigas
            GachaRewards[18].Weapon = new uint[4];//total de Armas
            GachaRewards[18].Weapon[0] = 1262010;//Arma 1º Classe *Opção 2 id - 1262020

            GachaRewards[18].Helm = 1256840;//Helm
            GachaRewards[18].UpperArmor = 1256850;//Upper Armor
            GachaRewards[18].LowerArmor = 1256860;//Lower Armor
            GachaRewards[18].Gloves = 1256870;//Gloves
            GachaRewards[18].Shoes = 1256880;//Shoes
            GachaRewards[18].Cloak = 1260890;//Cloak
            GachaRewards[18].Circlet = 1265750;//Circlet
            GachaRewards[18].Wings = 1265760;//Wings
            GachaRewards[18].Stompers = 1265770;//Stompers
            GachaRewards[18].Shields = 1265780;//Shields
            GachaRewards[18].Mask = 1265790;//Mask  
        }
    }
}