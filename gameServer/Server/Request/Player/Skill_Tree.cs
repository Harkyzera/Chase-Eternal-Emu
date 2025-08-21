using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Common;
using libcomservice.Data;
using System.Data;

namespace libcomservice.REQUEST
{
    public class Skill_Tree
    {

        public void GetFullSpInfo(Session p, ReadBuffer r)
        {
            SendGetFullSpInfo(p);
        }

        public void SendGetFullSpInfo(Session p)
        {
            try
            {
                WriteBuffer pw = new WriteBuffer();
                int skill_count = 0;
                for (int x = 0; x < p.Characters.MyCharacters.Length; x++)
                {
                    skill_count += 1;
                    for (byte y = 0; y <= p.Characters.MyCharacters[x].Promotion; y++)
                    {
                        skill_count += 1;
                    }
                }
                pw.Int(skill_count);
                for (int x = 0; x < p.Characters.MyCharacters.Length; x++)
                {
                    pw.Byte((byte)p.Characters.MyCharacters[x].CharType);
                    pw.Byte(255);
                    pw.Byte((byte)p.Characters.MyCharacters[x].CharType);
                    pw.Byte(255);
                    pw.Int(p.Characters.MyCharacters[x].Skills.Count);
                    for (int y = 0; y < p.Characters.MyCharacters[x].Skills.Count; y++)
                    {
                        pw.Int(p.Characters.MyCharacters[x].Skills[y].SkillID);
                    }
                    for (byte y = 0; y <= p.Characters.MyCharacters[x].Promotion; y++)
                    {
                        int curSt = 0;
                        for (int z = 0; z < p.Characters.MyCharacters[x].Skills.Count; z++)
                        {
                            if (p.Characters.MyCharacters[x].Skills[z].Promotion == y)
                            {
                                curSt += 1;
                            }
                        }
                        pw.Byte((byte)p.Characters.MyCharacters[x].CharType);
                        pw.Byte(y);
                        pw.Byte((byte)p.Characters.MyCharacters[x].CharType);
                        pw.Byte(y);
                        //pw.Int(0);
                        pw.Int(curSt);
                        for (int z = 0; z < p.Characters.MyCharacters[x].Skills.Count; z++)
                        {
                            if (p.Characters.MyCharacters[x].Skills[z].Promotion == y)
                            {
                                pw.Int(p.Characters.MyCharacters[x].Skills[z].SkillID);
                            }
                        }
                    }
                }

                int st_count = 0;
                for (int x = 0; x < p.Characters.MyCharacters.Length; x++)
                {
                    for (byte y = 0; y <= p.Characters.MyCharacters[x].Promotion; y++)
                    {
                        st_count += 1;
                    }
                }

                pw.Int(st_count);
                for (int x = 0; x < p.Characters.MyCharacters.Length; x++)
                {
                    for (byte y = 0; y <= p.Characters.MyCharacters[x].Promotion; y++)
                    {
                        pw.Byte((byte)p.Characters.MyCharacters[x].CharType);
                        pw.Byte(y);
                        pw.Int(2);
                        pw.Int(0);
                        pw.Int(p.Characters.MyCharacters[x].Skills.Count);
                        for (int j = 0; j < p.Characters.MyCharacters[x].Skills.Count; j++)
                        {
                            pw.Int(0);
                            pw.Int(p.Characters.MyCharacters[x].Skills[j].SkillGroup);
                            pw.Int(p.Characters.MyCharacters[x].Skills[j].SkillID);
                        }
                        pw.Int(1);
                        pw.Int(p.Characters.MyCharacters[x].Skills.Count);
                        for (int j = 0; j < p.Characters.MyCharacters[x].Skills.Count; j++)
                        {
                            pw.Int(0);
                            pw.Int(p.Characters.MyCharacters[x].Skills[j].SkillGroup);
                            pw.Int(p.Characters.MyCharacters[x].Skills[j].SkillID);
                        }
                    }
                }

                pw.Int(st_count);
                for (int x = 0; x < p.Characters.MyCharacters.Length; x++)
                {
                    for (byte y = 0; y <= p.Characters.MyCharacters[x].Promotion; y++)
                    {
                        pw.Byte((byte)p.Characters.MyCharacters[x].CharType);
                        pw.Byte(y);
                        pw.Int(0);
                    }
                }
                pw.HexArray("00 00 00 50 00 00 00 00 00 00 00 01 00 00 00 00 00 02 00 00 00 00 00 03 00 00 00 00 01 00 00 00 00 00 01 01 00 00 00 00 01 02 00 00 00 00 01 03 00 00 00 00 02 00 00 00 00 00 02 01 00 00 00 00 02 02 00 00 00 00 02 03 00 00 00 00 03 00 00 00 00 00 03 01 00 00 00 00 03 02 00 00 00 00 03 03 00 00 00 00 04 00 00 00 00 00 04 01 00 00 00 00 04 02 00 00 00 00 04 03 00 00 00 00 05 00 00 00 00 00 05 01 00 00 00 00 05 02 00 00 00 00 05 03 00 00 00 00 06 00 00 00 00 00 06 01 00 00 00 00 06 02 00 00 00 00 06 03 00 00 00 00 07 00 00 00 00 00 07 01 00 00 00 00 07 02 00 00 00 00 07 03 00 00 00 00 08 00 00 00 00 00 08 01 00 00 00 00 08 02 00 00 00 00 08 03 00 00 00 00 09 00 00 00 00 00 09 01 00 00 00 00 09 02 00 00 00 00 09 03 00 00 00 00 0A 00 00 00 00 00 0A 01 00 00 00 00 0A 02 00 00 00 00 0A 03 00 00 00 00 0B 00 00 00 00 00 0B 01 00 00 00 00 0B 02 00 00 00 00 0B 03 00 00 00 00 0C 00 00 00 00 00 0C 01 00 00 00 00 0C 02 00 00 00 00 0C 03 00 00 00 00 0D 00 00 00 00 00 0D 01 00 00 00 00 0D 02 00 00 00 00 0D 03 00 00 00 00 0E 00 00 00 00 00 0E 01 00 00 00 00 0E 02 00 00 00 00 0E 03 00 00 00 00 0F 00 00 00 00 00 0F 01 00 00 00 00 0F 02 00 00 00 00 0F 03 00 00 00 00 10 00 00 00 00 00 10 01 00 00 00 00 10 02 00 00 00 00 10 03 00 00 00 00 11 00 00 00 00 00 11 01 00 00 00 00 11 02 00 00 00 00 11 03 00 00 00 00 12 00 00 00 00 00 12 01 00 00 00 00 12 02 00 00 00 00 12 03 00 00 00 00 13 00 00 00 00 00 13 01 00 00 00 00 13 02 00 00 00 00 13 03 00 00 00 00 00 00 00 00");
                pw.HexArray("00 00 00 14 00 00 00 00 00 01 00 00 00 00 02 00 00 00 00 03 00 00 00 00 04 00 00 00 00 05 00 00 00 00 06 00 00 00 00 07 00 00 00 00 08 00 00 00 00 09 00 00 00 00 0A 00 00 00 00 0B 00 00 00 00 0C 00 00 00 00 0D 00 00 00 00 0E 00 00 00 00 0F 00 00 00 00 10 00 00 00 00 11 00 00 00 00 12 00 00 00 00 13 00 00 00 00");
                pw.Int(0);
                /*pw.Int(p.Characters.MyCharacters.Length);
                for (int x = 0; x < p.Characters.MyCharacters.Length; x++)
                {
                    pw.Byte((byte)p.Characters.MyCharacters[x].CharType);
                    pw.Int(0);
                }
                */
                //pw.HexArray("00 00 00 F3 05 6A FA 68 00 00 03 D5 05 6B 0D F0 00 00 03 D6 05 6B 21 78 00 00 03 D4 05 C3 AD 70 00 00 03 FD 05 C3 BD 10 00 00 03 FE 05 C3 D0 98 00 00 03 FF 05 E1 89 F8 00 00 04 00 05 E1 8D E0 00 00 04 08 05 E1 91 C8 00 00 04 10 05 E1 95 B0 00 00 04 18 05 E1 99 98 00 00 04 20 05 E1 9D 80 00 00 04 28 05 E1 A1 68 00 00 04 30 05 E1 A5 50 00 00 04 38 05 E1 A9 38 00 00 04 40 05 E1 AD 20 00 00 04 48 05 E1 B1 08 00 00 04 50 05 E1 B4 F0 00 00 04 54 05 E1 B8 D8 00 00 04 52 05 E1 BC C0 00 00 04 DC 05 E1 C0 A8 00 00 04 56 05 E1 C4 90 00 00 04 00 05 E1 C8 78 00 00 04 08 05 E1 CC 60 00 00 04 10 05 E1 D0 48 00 00 04 18 05 E1 D4 30 00 00 04 20 05 E1 D8 18 00 00 04 28 05 E1 DC 00 00 00 04 30 05 E1 DF E8 00 00 04 38 05 E1 E3 D0 00 00 04 40 05 E1 E7 B8 00 00 04 48 05 E1 EB A0 00 00 04 50 05 E1 EF 88 00 00 04 54 05 E1 F3 70 00 00 04 52 05 E1 F7 58 00 00 04 DC 05 E1 FB 40 00 00 04 56 05 E1 FF 28 00 00 04 01 05 E2 03 10 00 00 04 03 05 E2 06 F8 00 00 04 05 05 E2 0A E0 00 00 04 07 05 E2 0E C8 00 00 04 09 05 E2 12 B0 00 00 04 0B 05 E2 16 98 00 00 04 0D 05 E2 1A 80 00 00 04 0F 05 E2 1E 68 00 00 04 11 05 E2 22 50 00 00 04 13 05 E2 26 38 00 00 04 15 05 E2 2A 20 00 00 04 17 05 E2 2E 08 00 00 04 19 05 E2 31 F0 00 00 04 1B 05 E2 35 D8 00 00 04 1D 05 E2 39 C0 00 00 04 1F 05 E2 3D A8 00 00 04 21 05 E2 41 90 00 00 04 23 05 E2 45 78 00 00 04 25 05 E2 49 60 00 00 04 27 05 E2 4D 48 00 00 04 29 05 E2 51 30 00 00 04 2B 05 E2 55 18 00 00 04 2D 05 E2 59 00 00 00 04 2F 05 E2 5C E8 00 00 04 31 05 E2 60 D0 00 00 04 33 05 E2 64 B8 00 00 04 35 05 E2 68 A0 00 00 04 37 05 E2 6C 88 00 00 04 39 05 E2 70 70 00 00 04 3B 05 E2 74 58 00 00 04 3D 05 E2 78 40 00 00 04 3F 05 E2 7C 28 00 00 04 41 05 E2 80 10 00 00 04 43 05 E2 83 F8 00 00 04 45 05 E2 87 E0 00 00 04 47 05 E2 8B C8 00 00 04 49 05 E2 8F B0 00 00 04 4B 05 E2 93 98 00 00 04 4D 05 E2 97 80 00 00 04 4F 05 E2 9B 68 00 00 04 51 05 E2 9F 50 00 00 04 55 05 E2 A3 38 00 00 04 53 05 E2 A7 20 00 00 04 DD 05 E2 AB 08 00 00 04 57 05 E2 AE F0 00 00 04 01 05 E2 B2 D8 00 00 04 03 05 E2 B6 C0 00 00 04 05 05 E2 BA A8 00 00 04 07 05 E2 BE 90 00 00 04 09 05 E2 C2 78 00 00 04 0B 05 E2 C6 60 00 00 04 0D 05 E2 CA 48 00 00 04 0F 05 E2 CE 30 00 00 04 11 05 E2 D2 18 00 00 04 13 05 E2 D6 00 00 00 04 15 05 E2 D9 E8 00 00 04 17 05 E2 DD D0 00 00 04 19 05 E2 E1 B8 00 00 04 1B 05 E2 E5 A0 00 00 04 1D 05 E2 E9 88 00 00 04 1F 05 E2 ED 70 00 00 04 21 05 E2 F1 58 00 00 04 23 05 E2 F5 40 00 00 04 25 05 E2 F9 28 00 00 04 27 05 E2 FD 10 00 00 04 29 05 E3 00 F8 00 00 04 2B 05 E3 04 E0 00 00 04 2D 05 E3 08 C8 00 00 04 2F 05 E3 0C B0 00 00 04 31 05 E3 10 98 00 00 04 33 05 E3 14 80 00 00 04 35 05 E3 18 68 00 00 04 37 05 E3 1C 50 00 00 04 39 05 E3 20 38 00 00 04 3B 05 E3 24 20 00 00 04 3D 05 E3 28 08 00 00 04 3F 05 E3 2B F0 00 00 04 41 05 E3 2F D8 00 00 04 43 05 E3 33 C0 00 00 04 45 05 E3 37 A8 00 00 04 47 05 E3 3B 90 00 00 04 49 05 E3 3F 78 00 00 04 4B 05 E3 43 60 00 00 04 4D 05 E3 47 48 00 00 04 4F 05 E3 4B 30 00 00 04 51 05 E3 4F 18 00 00 04 55 05 E3 53 00 00 00 04 53 05 E3 56 E8 00 00 04 DD 05 E3 5A D0 00 00 04 57 06 1C 7B D0 00 00 03 D4 06 1C 7F B8 00 00 03 D5 06 1C 83 A0 00 00 03 D6 06 1C 87 88 00 00 03 FD 06 1C 8B 70 00 00 03 FE 06 1C 8F 58 00 00 03 FF 07 12 8C 00 00 00 06 33 07 12 93 D0 00 00 06 34 07 1D AF 90 00 00 04 00 07 1D CA E8 00 00 04 08 07 1D E6 40 00 00 04 10 07 1E 01 98 00 00 04 18 07 1E 1C F0 00 00 04 20 07 1E 38 48 00 00 04 28 07 1E 53 A0 00 00 04 30 07 1E 6E F8 00 00 04 38 07 1E 8A 50 00 00 04 40 07 1E A5 A8 00 00 04 48 07 1E C1 00 00 00 04 50 07 1E DC 58 00 00 04 54 07 1E F7 B0 00 00 04 52 07 1F 13 08 00 00 04 DC 07 1F 2E 60 00 00 04 56 07 1F 9B C0 00 00 06 33 07 1F 9F A8 00 00 04 01 07 1F A3 90 00 00 04 09 07 1F A7 78 00 00 04 11 07 1F AB 60 00 00 04 19 07 1F AF 48 00 00 04 21 07 1F B3 30 00 00 04 29 07 1F B7 18 00 00 04 31 07 1F BB 00 00 00 04 39 07 1F BE E8 00 00 04 41 07 1F C2 D0 00 00 04 49 07 1F C6 B8 00 00 04 51 07 1F CA A0 00 00 04 55 07 1F CE 88 00 00 04 53 07 1F D2 70 00 00 04 DD 07 1F D6 58 00 00 04 57 07 1F E2 10 00 00 06 34 07 1F E5 F8 00 00 04 03 07 1F E9 E0 00 00 04 0B 07 1F ED C8 00 00 04 13 07 1F F1 B0 00 00 04 1B 07 1F F5 98 00 00 04 23 07 1F F9 80 00 00 04 2B 07 1F FD 68 00 00 04 33 07 20 01 50 00 00 04 3B 07 20 05 38 00 00 04 43 07 20 09 20 00 00 04 4B 07 20 2C 48 00 00 04 05 07 20 30 30 00 00 04 0D 07 20 34 18 00 00 04 15 07 20 38 00 00 00 04 1D 07 20 3B E8 00 00 04 25 07 20 3F D0 00 00 04 2D 07 20 43 B8 00 00 04 35 07 20 47 A0 00 00 04 3D 07 20 4B 88 00 00 04 45 07 20 4F 70 00 00 04 4D 07 20 72 98 00 00 04 07 07 20 76 80 00 00 04 0F 07 20 7A 68 00 00 04 17 07 20 7E 50 00 00 04 1F 07 20 82 38 00 00 04 27 07 20 86 20 00 00 04 2F 07 20 8A 08 00 00 04 37 07 20 8D F0 00 00 04 3F 07 20 91 D8 00 00 04 47 07 20 95 C0 00 00 04 4F 07 9B A5 A8 00 00 06 35 07 9B AD 78 00 00 06 36 07 9B C8 D0 00 00 06 35 07 9B CC B8 00 00 06 36 08 52 99 98 00 00 06 59 08 52 9D 80 00 00 06 5A 08 52 A1 68 00 00 06 5B 08 52 A5 50 00 00 06 5C 08 52 A9 38 00 00 06 5D 08 52 AD 20 00 00 06 5E 08 52 B1 08 00 00 06 5F 08 52 B4 F0 00 00 06 60 08 52 B8 D8 00 00 06 61 08 52 BC C0 00 00 06 62 08 52 C0 A8 00 00 06 63 08 52 C4 90 00 00 06 64 08 52 C8 78 00 00 06 65 08 52 CC 60 00 00 06 66 08 52 D0 48 00 00 06 67 08 52 D4 30 00 00 06 68 08 52 D8 18 00 00 06 69 08 52 DC 00 00 00 06 6A 08 52 DF E8 00 00 06 6B 09 0A C2 20 00 00 06 C9 09 0B 10 40 00 00 06 AD 09 0B 37 50 00 00 06 AC 09 0B 43 08 00 00 06 AA 09 34 F2 E8 00 00 06 A9 09 48 73 18 00 00 06 AB 09 48 86 A0 00 00 06 B4 09 67 0B 20 00 00 06 B5 09 67 1A C0 00 00 06 C5 09 67 2A 60 00 00 06 B6 09 67 3A 00 00 00 06 C4 09 67 59 40 00 00 06 BB 09 67 68 E0 00 00 06 B8 09 67 78 80 00 00 06 BA 09 67 88 20 00 00 06 B9 09 67 A7 60 00 00 06 B7 09 67 AB 48 00 00 06 C2 09 67 AF 30 00 00 06 C0 09 67 B3 18 00 00 06 BE 09 67 B7 00 00 00 06 C3 09 67 BA E8 00 00 06 BF 09 67 BE D0 00 00 06 C1 09 69 49 58 00 00 06 BC 09 69 4D 40 00 00 06 BD");
                p.Session_Send(pw, 424);
            }
            catch (Exception ex)
            {
                Log.Write("{0}\n{1}", ex.Message, ex.StackTrace);
            }
        }

        public void SkillTraining(Session PLAYER, ReadBuffer reader)
        {
            int skillID = reader.Int();
            Log.Write("SkillID:{0}", skillID);
            WriteBuffer Write = new WriteBuffer();
            Write.Int(0);
            Write.Int(skillID);
            PLAYER.Session_Send(Write, 426);
        }

        public void Setskill(Session p, ReadBuffer r)
        {
            try
            {
                r.Jump(4);
                int accountid = r.Int();
                int arraycharsAndpromotions_ = r.Int();
                for (int i = 0; i < arraycharsAndpromotions_; i++)
                {
                    int curChar = r.Byte();
                    byte promotion = r.Byte();
                    int stcounts = r.Int();
                }

                int arraycharsAndpromotions__ = r.Int();
                for (int i = 0; i < arraycharsAndpromotions__; i++)
                {
                    byte curChar = r.Byte();
                    byte promotion = r.Byte();
                    r.Int();
                    r.Int();
                    int stCount = r.Int();
                    int posChar = p.Characters.PositionCharacter(curChar);
                    p.Characters.MyCharacters[posChar].Skills.Clear();
                    Querys.Execute_ClearST(p.Account.AccountID, curChar);
                    for (int x = 0; x < stCount; x++)
                    {
                        r.Int();
                        int skillGroup = r.Int();
                        int skillID = r.Int();
                        p.Characters.MyCharacters[posChar].Skills.Add(new Skill() { SkillID = skillID, SkillGroup = skillGroup, Promotion = promotion });
                        Querys.Execute_InsertST(p.Account.AccountID, curChar, promotion, skillID, skillGroup);
                    }
                    r.Int();
                    int unk = r.Int();
                    for (int x = 0; x < unk; x++)
                    {
                        r.Int();
                        int skillGroup = r.Int();
                        int skillID = r.Int();
                        p.Characters.MyCharacters[posChar].Skills.Add(new Skill() { SkillID = skillID, SkillGroup = skillGroup, Promotion = promotion });
                        Querys.Execute_InsertST(p.Account.AccountID, curChar, promotion, skillID, skillGroup);
                    }
                }
                WriteBuffer pw = new WriteBuffer();
                byte[] data = new byte[r.GetBuffer().Length - 4];
                Array.Copy(r.GetBuffer(), 4, data, 0, data.Length);
                pw.Int(0);
                pw.ArrayBytes(data);

                p.Session_Send(pw, 429);
            }
            catch (Exception ex)
            {
                Log.Write("SetST:\n{0}\n\n{1}\n\n", ex.Message, ex.StackTrace);
                WriteBuffer pw = new WriteBuffer();
                byte[] data = new byte[r.GetBuffer().Length - 4];
                Array.Copy(r.GetBuffer(), 4, data, 0, data.Length);
                pw.Int(0);
                pw.ArrayBytes(data);

                p.Session_Send(pw, 429);
            }

        }
    }
}
