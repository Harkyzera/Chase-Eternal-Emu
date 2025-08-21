using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;

namespace libcomservice.Request.Channel
{
    public class SystemOfHouse
    {
        public void OnEnterAgit(Session Player, ReadBuffer reader)
        {
            {
                WriteBuffer WB = new WriteBuffer();
                WB.Int(0);
                WB.Int(Player.Account.AccountID);
                WB.Int(Player.Account.AccountID);
                WB.HexArray("00 00 00 00 00 00 00 00 00 00 06 00 00 00 15 00 00 00 15 00 00 00 15 1D 00 00 00 00 00 00 00 09 00 09 3C 60 00 00 00 01 30 A5 3E C4 FF FF FF FF FF FF FF FF 00 09 3C 60 00 00 00 01 30 A5 3E C5 FF FF FF FF FF FF FF FF 00 09 3D 82 00 00 00 01 30 A5 3E CB FF FF FF FF FF FF FF FF 00 09 3C 56 00 00 00 01 30 A5 3E CC FF FF FF FF FF FF FF FF 00 09 3C 7E 00 00 00 01 30 A5 3E CD FF FF FF FF FF FF FF FF 00 09 3D BE 00 00 00 01 30 A5 3E CE FF FF FF FF FF FF FF FF 00 09 3D D2 00 00 00 01 30 A5 3E CF FF FF FF FF FF FF FF FF 00 0A 05 DC 00 00 00 01 30 A5 3E D0 FF FF FF FF FF FF FF FF 00 0A 05 E6 00 00 00 01 30 A5 3E D1 FF FF FF FF FF FF FF FF 00 00 00 00 57 A6 DC 70 00 00 00 00");
                WB.WriteIP(GameServer.IP);
                WB.UShort(9700);
                WB.WriteIP(GameServer.IP);
                WB.UShort(9600);
                WB.HexArray("00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 58 29 FB DC 59 21 3A F0 00 59 21 9F DB 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 1C BD");
                Player.Session_Send(WB, 1096);
            }
        }

        public void OnAgitTutorial(Session Player, ReadBuffer reader)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 00 00 00 00 07 00 09 3D 82 00 00 00 00 03 7B 63 F6 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 09 3C 56 00 00 00 00 03 7B 63 F7 00 00 00 C8 00 00 00 C8 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 09 3C 7E 00 00 00 00 03 7B 63 F8 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 09 3D BE 00 00 00 00 03 7B 63 F9 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 09 3D D2 00 00 00 00 03 7B 63 FA FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 0A 05 DC 00 00 00 00 03 7B 63 FB FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 0A 05 E6 00 00 00 00 03 7B 63 FC FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00");
            Player.Session_Send(WB, 1189);
        }


        public void OnAgitTutorialDone(Session Player, ReadBuffer reader)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.Byte(1);
            Player.Session_Send(WB, 1187);
        }

        public void OnAgitLoadingComplete(Session Player, ReadBuffer reader)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 00 00 00 00 07 00 09 3D 82 00 00 00 00 03 7B 63 F6 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 09 3C 56 00 00 00 00 03 7B 63 F7 00 00 00 C8 00 00 00 C8 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 09 3C 7E 00 00 00 00 03 7B 63 F8 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 09 3D BE 00 00 00 00 03 7B 63 F9 FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 09 3D D2 00 00 00 00 03 7B 63 FA FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 0A 05 DC 00 00 00 00 03 7B 63 FB FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 0A 05 E6 00 00 00 00 03 7B 63 FC FF FF FF FF FF FF FF FF 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 00 00 00 00 00 00 00 00 FF 00 00 00 00 00 00 00 00");
            WB.Int(Player.Account.AccountID);
            WB.UNIString(Player.Account.Nickname);
            WB.Byte((byte)Player.Account.CurrentCharacter);
            int CharacterPosition = Player.Characters.PositionCharacter(Player.Account.CurrentCharacter);
            WB.Int(Player.Characters.MyCharacters[CharacterPosition].Level);
            WB.Int(Player.Characters.MyCharacters[CharacterPosition].Equips.Count);
            for (int j = 0; j < Player.Characters.MyCharacters[CharacterPosition].Equips.Count; j++)
            {
                WB.UInt(Player.Characters.MyCharacters[CharacterPosition].Equips[j].ItemID);
            }
          Player.Session_Send(WB, 1099, false);
        }

        public void OnAgitLoadingFail(Session Player, ReadBuffer reader)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);
            Player.Session_Send(WB, 1100);
        }

        public void OnLeaveAgit(Session Player, ReadBuffer reader)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.Int(0);
            Player.Session_Send(WB, 1102);
        }

        public void OnSetObjetctAgit(Session Player, ReadBuffer reader)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 00 00 00 00 01 0F E3 00 00 00 07 00 09 3C 60 00 00 00 00 03 7B CE 49 FF FF FF FF FF FF FF FF 00 09 3C 60 00 00 00 00 03 7B CE 4A FF FF FF FF FF FF FF FF 00 09 3C 7E 00 00 00 00 03 7B CE 4E FF FF FF FF FF FF FF FF 00 09 3D BE 00 00 00 00 03 7B CE 4F FF FF FF FF FF FF FF FF 00 09 3D D2 00 00 00 00 03 7B CE 50 FF FF FF FF FF FF FF FF 00 0A 05 DC 00 00 00 00 03 7B CE 51 FF FF FF FF FF FF FF FF 00 0A 05 E6 00 00 00 00 03 7B CE 52 FF FF FF FF FF FF FF FF");
            Player.Session_Send(WB, 1142);
        }

        public void OnChangeAgitObject(Session Player, ReadBuffer reader)
        {
            WriteBuffer WB = new WriteBuffer();
            WB.HexArray("00 01 0F E3 00 00 00 07 00 09 3C 60 00 00 00 00 03 7B CE 49 FF FF FF FF FF FF FF FF 00 09 3C 60 00 00 00 00 03 7B CE 4A FF FF FF FF FF FF FF FF 00 09 3C 7E 00 00 00 00 03 7B CE 4E FF FF FF FF FF FF FF FF 00 09 3D BE 00 00 00 00 03 7B CE 4F FF FF FF FF FF FF FF FF 00 09 3D D2 00 00 00 00 03 7B CE 50 FF FF FF FF FF FF FF FF 00 0A 05 DC 00 00 00 00 03 7B CE 51 FF FF FF FF FF FF FF FF 00 0A 05 E6 00 00 00 00 03 7B CE 52 FF FF FF FF FF FF FF FF");
            Player.Session_Send(WB, 1143);
        }

    }
}