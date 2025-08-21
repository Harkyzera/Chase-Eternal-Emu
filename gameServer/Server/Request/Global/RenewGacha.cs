using System;
using Common;
using libcomservice.Game;
using libcomservice.REQUEST;
using System.Collections.Generic;
using libcomservice.Data;
using System.Data;

namespace libcomservice.Request.Global
{
    public struct gachaList
    {
        public int Helm;
        public int UpperArmor;
        public int LowerArmor;
        public int Gloves;
        public int Shoes;
        public int Cloak;
        public int Circlet;
        public int Wings;
        public int Stompers;
        public int Shields;
        public int Mask;
    }

    public class RenewGacha
    {
        private int Gem;                
        private int System;
        private int Level = 80;
        private int Pet = 1084020;
        public List<gachaList> GachaList = new List<gachaList>();

        public RenewGacha()
        {
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//0
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//1
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//2
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//3
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//4
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//5
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//6
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//7
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//8
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//9
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//10
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//11
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//12
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//13
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//14
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//15
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//16
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//17
            AddSystem(1086590, 1086600, 1086610, 1086620, 1086630, 1086640, 1088240, 1088250, 1085750, 1088270, 1088920);//18            
        }

        private void AddSystem(int helm, int upper, int lower, int gloves, int shoes, int cloak, int circlet, int wings, int stompers,int shields,int mask)
        {
            GachaList.Add(new gachaList()
            {
                Helm = helm,
                UpperArmor = upper,
                LowerArmor = lower,
                Gloves = gloves,
                Shoes = shoes,
                Cloak = cloak,
                Circlet = circlet,
                Wings = wings,
                Stompers = stompers,
                Shields = shields,
                Mask = mask
            });
        }

        private void GachaRewardList(Session p, ReadBuffer r)
        {
            int SelectSystem = r.Int();
            System = SelectSystem;
            Gem = r.Int();

            WriteBuffer w = new WriteBuffer();

            w.Int(System);
            w.Int(Gem);
            w.HexArray("01 00 00 00 02 00 00 00 00");
            w.Int(6);
            w.Int(GachaList[System].Helm);
            w.Int(GachaList[System].UpperArmor);
            w.Int(GachaList[System].LowerArmor);
            w.Int(GachaList[System].Gloves);
            w.Int(GachaList[System].Shoes);
            w.Int(GachaList[System].Cloak);
            w.Int(1);
            w.Int(5);
            w.Int(GachaList[System].Circlet);
            w.Int(GachaList[System].Wings);
            w.Int(GachaList[System].Stompers);
            w.Int(GachaList[System].Shields);
            w.Int(GachaList[System].Mask);
            w.Int(8);
            w.Int(10);
            w.Int(2);
            w.Int(20);
            w.Int(2);
            w.Int(30);
            w.HexArray("00 00 00 02 00 00 00 28 00 00 00 02 00 00 00 32 00 00 00 03 00 00 00 3C 00 00 00 03 00 00 00 46 00 00 00 04 00 00 00 50 00 00 00 05 00 00 00 00");
            p.Session_Send(w, 444);
        }
    }
}
