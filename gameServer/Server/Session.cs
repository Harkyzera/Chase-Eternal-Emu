using Common;
using libcomservice.Game;
using libcomservice.Network;
using libcomservice.Request;
using libcomservice.Request.Channel;
using libcomservice.Request.Depot;
using libcomservice.Request.Events;
using libcomservice.Request.Hero;
using libcomservice.Request.Player;
using libcomservice.Request.Rewards;
using libcomservice.REQUEST;
using System;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading;
using libcomservice.Request.Server;


namespace libcomservice
{
    public class Session
    {
        private bool Client_Running = false;
        private int Buffer_Size = 0;
        private byte[] BUFFER = new byte[38074];
        public Cryptography Cryptography = new Cryptography();
        private Crypto_Handle GET_KEY_CRYPTO = new Crypto_Handle();
        private TcpListener Server;
        public TcpClient Client;

        public shop Shop = new shop();
        public cChat Chat = new cChat();
        private Handlers HANDLERS = new Handlers();
        public lobby Lobby = new lobby();
        public Gacha userGacha = new Gacha();
        public Fortification Enchant = new Fortification();
        public InGame inGame = new InGame();
        public Couple Couple = new Couple();
        public SystemOfHouse Agit = new SystemOfHouse();
        public channel Channel = new channel();
        public dungeons Dungeons = new dungeons();
        public Heart_Beat Heart = new Heart_Beat();
        public Unknown348 unk348 = new Unknown348();
        public Skill_Tree Skill = new Skill_Tree();
        public Character Characters = new Character();
        public inventory Inventory = new inventory();
        public Requests PlayerRequest = new Requests();
        public RoomManager UpdateRoom = new RoomManager();
        public Verify_Account AccountVerify = new Verify_Account();
        internal Account_Info Account = new Account_Info();
        public Nick_Manager ManagerNickname = new Nick_Manager();
        public InventoryManager inventoryManager = new InventoryManager();
        public square Square = new square();
        public Guild GuildInfo = new Guild();
        public GameStages StagesCount = new GameStages();
        public Pet userPet = new Pet();
        public Letter userLetter = new Letter();
        public Quests userQuests = new Quests();
        public HeroShop UserHeroShop = new HeroShop();
        public DepotInfo userDepot = new DepotInfo();
        public GameRewards userReward = new GameRewards();
        public Manufacture manufactureS3 = new Manufacture();
        public LetterBox PLetter = new LetterBox();
        public Calender userCalendar = new Calender();

        public void Config_Session(TcpListener server, TcpClient client)
        {
            Server = server;
            Client = client;
        }

        public void Initialize_Session()
        {
            Cryptography.CRYPTOGRAPHY_KEY = new byte[8] { 0xC7, 0xD8, 0xC4, 0xBF, 0xB5, 0xE9, 0xC0, 0xFD };//new byte[8] { 0x48, 0x69, 0x72, 0x6F, 0x43, 0x61, 0x74, 0xB2 };
            Cryptography.AUTHENTIC_KEY = new byte[8] { 0xC0, 0xD3, 0xBD, 0xC3, 0xB7, 0xCE, 0xB8, 0xB8 };//new byte[8] { 0x48, 0x69, 0x72, 0x6F, 0x47, 0x61, 0x74, 0x6F };
        }

        public void Initialize_Handlers()
        {
            try
            {
                HANDLERS.RegisterHandler(0, Heart.GetType());
                HANDLERS.RegisterHandler(0, Heart.GetType().GetMethod("SendHearBeat"));

                HANDLERS.RegisterHandler(2, AccountVerify.GetType());
                HANDLERS.RegisterHandler(2, AccountVerify.GetType().GetMethod("Login"));

                HANDLERS.RegisterHandler(6, Chat.GetType());
                HANDLERS.RegisterHandler(6, Chat.GetType().GetMethod("OnChat"));

                HANDLERS.RegisterHandler(12, Channel.GetType());
                HANDLERS.RegisterHandler(12, Channel.GetType().GetMethod("EnterChannel"));

                HANDLERS.RegisterHandler(14, Channel.GetType());
                HANDLERS.RegisterHandler(14, Channel.GetType().GetMethod("ChannelList"));

                HANDLERS.RegisterHandler(16, Lobby.GetType());
                HANDLERS.RegisterHandler(16, Lobby.GetType().GetMethod("ListRooms"));

                HANDLERS.RegisterHandler(20, Lobby.GetType());
                HANDLERS.RegisterHandler(20, Lobby.GetType().GetMethod("JoinInRoom"));

                HANDLERS.RegisterHandler(18, Lobby.GetType());
                HANDLERS.RegisterHandler(18, Lobby.GetType().GetMethod("UserList"));

                HANDLERS.RegisterHandler(24, Lobby.GetType());
                HANDLERS.RegisterHandler(24, Lobby.GetType().GetMethod("CreateRoom"));

                HANDLERS.RegisterHandler(26, Channel.GetType());
                HANDLERS.RegisterHandler(26, Channel.GetType().GetMethod("LeaveChannel"));

                HANDLERS.RegisterHandler(28, UpdateRoom.GetType());
                HANDLERS.RegisterHandler(28, UpdateRoom.GetType().GetMethod("ChangeGame"));

                HANDLERS.RegisterHandler(31, Lobby.GetType());
                HANDLERS.RegisterHandler(31, Lobby.GetType().GetMethod("InviteNotification"));

                HANDLERS.RegisterHandler(33, Lobby.GetType());
                HANDLERS.RegisterHandler(33, Lobby.GetType().GetMethod("LeaveRoom"));

                HANDLERS.RegisterHandler(36, Lobby.GetType());
                HANDLERS.RegisterHandler(36, Lobby.GetType().GetMethod("StartGame"));

                HANDLERS.RegisterHandler(39, inGame.GetType());
                HANDLERS.RegisterHandler(39, inGame.GetType().GetMethod("LoadComplete"));

                HANDLERS.RegisterHandler(40, UpdateRoom.GetType());
                HANDLERS.RegisterHandler(40, UpdateRoom.GetType().GetMethod("ChangeRoomUserInfo"));

                HANDLERS.RegisterHandler(44, inGame.GetType());
                HANDLERS.RegisterHandler(44, inGame.GetType().GetMethod("LeaveGame"));
                 
                HANDLERS.RegisterHandler(46, inGame.GetType());
                HANDLERS.RegisterHandler(46, inGame.GetType().GetMethod("EndGame"));

                HANDLERS.RegisterHandler(48, Enchant.GetType());
                HANDLERS.RegisterHandler(48, Enchant.GetType().GetMethod("AcessoriesUpgrade"));

                HANDLERS.RegisterHandler(52, Shop.GetType());
                HANDLERS.RegisterHandler(52, Shop.GetType().GetMethod("BuyGP"));

                HANDLERS.RegisterHandler(62, Characters.GetType());
                HANDLERS.RegisterHandler(62, Characters.GetType().GetMethod("EquipItem"));

                HANDLERS.RegisterHandler(131, UpdateRoom.GetType());
                HANDLERS.RegisterHandler(131, UpdateRoom.GetType().GetMethod("HandleKickUserInRooom"));

                HANDLERS.RegisterHandler(134, ManagerNickname.GetType());
                HANDLERS.RegisterHandler(134, ManagerNickname.GetType().GetMethod("Register"));

                HANDLERS.RegisterHandler(154, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(154, PlayerRequest.GetType().GetMethod("SendServerList"));

                HANDLERS.RegisterHandler(160, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(160, PlayerRequest.GetType().GetMethod("MigrateServer"));

                HANDLERS.RegisterHandler(173, userQuests.GetType());
                HANDLERS.RegisterHandler(173, userQuests.GetType().GetMethod("RegisterMission"));

                HANDLERS.RegisterHandler(175, userQuests.GetType());
                HANDLERS.RegisterHandler(175, userQuests.GetType().GetMethod("CompleteMission"));

                HANDLERS.RegisterHandler(177, userQuests.GetType());
                HANDLERS.RegisterHandler(177, userQuests.GetType().GetMethod("RemoveMission"));

                HANDLERS.RegisterHandler(185, Enchant.GetType());
                HANDLERS.RegisterHandler(185, Enchant.GetType().GetMethod("EnchantGema"));

                HANDLERS.RegisterHandler(187, Shop.GetType());
                HANDLERS.RegisterHandler(187, Shop.GetType().GetMethod("BuyCash"));

                HANDLERS.RegisterHandler(205, userPet.GetType());
                HANDLERS.RegisterHandler(205, userPet.GetType().GetMethod("CreatePet"));

                HANDLERS.RegisterHandler(270, userCalendar.GetType());
                HANDLERS.RegisterHandler(270, userCalendar.GetType().GetMethod("BuyDPoint"));

                HANDLERS.RegisterHandler(279, UpdateRoom.GetType());
                HANDLERS.RegisterHandler(279, UpdateRoom.GetType().GetMethod("ChangeSettingsRoom"));

                HANDLERS.RegisterHandler(307, inGame.GetType());
                HANDLERS.RegisterHandler(307, inGame.GetType().GetMethod("UseBonusLife"));

                HANDLERS.RegisterHandler(310, Characters.GetType());
                HANDLERS.RegisterHandler(310, Characters.GetType().GetMethod("ChageSlot"));

                HANDLERS.RegisterHandler(319, Square.GetType());
                HANDLERS.RegisterHandler(319, Square.GetType().GetMethod("ListSquares"));

                HANDLERS.RegisterHandler(321, Square.GetType());
                HANDLERS.RegisterHandler(321, Square.GetType().GetMethod("EnterSquare"));

                HANDLERS.RegisterHandler(323, Square.GetType());
                HANDLERS.RegisterHandler(323, Square.GetType().GetMethod("LoadComplete"));

                HANDLERS.RegisterHandler(328, Square.GetType());
                HANDLERS.RegisterHandler(328, Square.GetType().GetMethod("LeaveSquare"));

                HANDLERS.RegisterHandler(385, Shop.GetType());
                HANDLERS.RegisterHandler(385, Shop.GetType().GetMethod("BuyVirtualCash"));

                HANDLERS.RegisterHandler(423, Skill.GetType());
                HANDLERS.RegisterHandler(423, Skill.GetType().GetMethod("GetFullSpInfo"));

                HANDLERS.RegisterHandler(425, Skill.GetType());
                HANDLERS.RegisterHandler(425, Skill.GetType().GetMethod("SkillTraining"));
                                
                HANDLERS.RegisterHandler(427, Skill.GetType());
                HANDLERS.RegisterHandler(427, Skill.GetType().GetMethod("Setskill"));

                HANDLERS.RegisterHandler(443, userGacha.GetType());
                HANDLERS.RegisterHandler(443, userGacha.GetType().GetMethod("Gacha_Reward_List"));

                HANDLERS.RegisterHandler(445, userGacha.GetType());
                HANDLERS.RegisterHandler(445, userGacha.GetType().GetMethod("Gacha_SET_Reward_List"));

                HANDLERS.RegisterHandler(462, userGacha.GetType());
                HANDLERS.RegisterHandler(462, userGacha.GetType().GetMethod("Gacha_LevelSet"));

                HANDLERS.RegisterHandler(464, userGacha.GetType());
                HANDLERS.RegisterHandler(464, userGacha.GetType().GetMethod("Gacha_Action"));

                HANDLERS.RegisterHandler(517, userPet.GetType());
                HANDLERS.RegisterHandler(517, userPet.GetType().GetMethod("PetCustom"));

                HANDLERS.RegisterHandler(523, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(523, PlayerRequest.GetType().GetMethod("OnGetUserDonationInfo"));

                HANDLERS.RegisterHandler(525, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(525, PlayerRequest.GetType().GetMethod("OnDonationInfo"));

                HANDLERS.RegisterHandler(654, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(654, PlayerRequest.GetType().GetMethod("OnUserBingoData"));

                HANDLERS.RegisterHandler(666, Shop.GetType());
                HANDLERS.RegisterHandler(666, Shop.GetType().GetMethod("CheckItem"));

                HANDLERS.RegisterHandler(685, Square.GetType());
                HANDLERS.RegisterHandler(685, Square.GetType().GetMethod("ListGuilds"));

                HANDLERS.RegisterHandler(780, inventoryManager.GetType());
                HANDLERS.RegisterHandler(780, inventoryManager.GetType().GetMethod("AttributeList"));

                HANDLERS.RegisterHandler(782, inventoryManager.GetType());
                HANDLERS.RegisterHandler(782, inventoryManager.GetType().GetMethod("AttributeList"));

                HANDLERS.RegisterHandler(798, manufactureS3.GetType());
                HANDLERS.RegisterHandler(798, manufactureS3.GetType().GetMethod("OnItemBreakUP"));

                HANDLERS.RegisterHandler(803, manufactureS3.GetType());
                HANDLERS.RegisterHandler(803, manufactureS3.GetType().GetMethod("OnCatologManufactures3"));

                HANDLERS.RegisterHandler(805, manufactureS3.GetType());
                HANDLERS.RegisterHandler(805, manufactureS3.GetType().GetMethod("OnManufactures3_material"));

                HANDLERS.RegisterHandler(807, manufactureS3.GetType());
                HANDLERS.RegisterHandler(807, manufactureS3.GetType().GetMethod("OnCreateItemManufactures3"));

                HANDLERS.RegisterHandler(829, UpdateRoom.GetType());
                HANDLERS.RegisterHandler(829, UpdateRoom.GetType().GetMethod("PressState"));

                HANDLERS.RegisterHandler(833, Lobby.GetType());
                HANDLERS.RegisterHandler(833, Lobby.GetType().GetMethod("AFKStatus"));

                HANDLERS.RegisterHandler(835, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(835, PlayerRequest.GetType().GetMethod("OnSetIDLE"));

                HANDLERS.RegisterHandler(836, Lobby.GetType());
                HANDLERS.RegisterHandler(836, Lobby.GetType().GetMethod("IDLEState"));

                HANDLERS.RegisterHandler(837, inGame.GetType());
                HANDLERS.RegisterHandler(837, inGame.GetType().GetMethod("RoomMemberPing"));

                HANDLERS.RegisterHandler(842, inGame.GetType());
                HANDLERS.RegisterHandler(842, inGame.GetType().GetMethod("LoadState"));

                HANDLERS.RegisterHandler(854, Enchant.GetType());
                HANDLERS.RegisterHandler(854, Enchant.GetType().GetMethod("ChangeNormalLook"));

                HANDLERS.RegisterHandler(860, Characters.GetType());
                HANDLERS.RegisterHandler(860, Characters.GetType().GetMethod("CoordiEquipItem"));

                HANDLERS.RegisterHandler(865, inventoryManager.GetType());
                HANDLERS.RegisterHandler(865, inventoryManager.GetType().GetMethod("SellItem"));

                HANDLERS.RegisterHandler(871, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(871, PlayerRequest.GetType().GetMethod("OnCostRateForGambleBuy"));

                HANDLERS.RegisterHandler(886, UserHeroShop.GetType());
                HANDLERS.RegisterHandler(886, UserHeroShop.GetType().GetMethod("Catalog"));

                HANDLERS.RegisterHandler(888, UserHeroShop.GetType());
                HANDLERS.RegisterHandler(888, UserHeroShop.GetType().GetMethod("Material"));

                HANDLERS.RegisterHandler(890, Dungeons.GetType());
                HANDLERS.RegisterHandler(890, Dungeons.GetType().GetMethod("DungeonBuy"));

                HANDLERS.RegisterHandler(913, inGame.GetType());
                HANDLERS.RegisterHandler(913, inGame.GetType().GetMethod("SpecialReward"));

                HANDLERS.RegisterHandler(917, userReward.GetType());
                HANDLERS.RegisterHandler(917, userReward.GetType().GetMethod("DungeonRewardItem"));

                HANDLERS.RegisterHandler(920, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(920, PlayerRequest.GetType().GetMethod("receiveExp"));

                HANDLERS.RegisterHandler(922, inGame.GetType());
                HANDLERS.RegisterHandler(922, inGame.GetType().GetMethod("PVPRewardEXPGP"));

                HANDLERS.RegisterHandler(927, inGame.GetType());
                HANDLERS.RegisterHandler(927, inGame.GetType().GetMethod("LoadStageComplete"));

                HANDLERS.RegisterHandler(1012, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(1012, PlayerRequest.GetType().GetMethod("OnChoiceBoxList"));

                HANDLERS.RegisterHandler(1043, Shop.GetType());
                HANDLERS.RegisterHandler(1043, Shop.GetType().GetMethod("packageInfo"));

                HANDLERS.RegisterHandler(1048, userCalendar.GetType());
                HANDLERS.RegisterHandler(1048, userCalendar.GetType().GetMethod("OpenCalender"));

                HANDLERS.RegisterHandler(1086, Enchant.GetType());
                HANDLERS.RegisterHandler(1086, Enchant.GetType().GetMethod("NormalUpgrade"));

                HANDLERS.RegisterHandler(1088, Enchant.GetType());
                HANDLERS.RegisterHandler(1088, Enchant.GetType().GetMethod("Upgrade"));

                HANDLERS.RegisterHandler(1094, Agit.GetType());
                HANDLERS.RegisterHandler(1094, Agit.GetType().GetMethod("OnEnterAgit"));

                HANDLERS.RegisterHandler(1098, Agit.GetType());
                HANDLERS.RegisterHandler(1098, Agit.GetType().GetMethod("OnAgitLoadingComplete"));

                HANDLERS.RegisterHandler(1100, Agit.GetType());
                HANDLERS.RegisterHandler(1100, Agit.GetType().GetMethod("OnAgitLoadingFail"));

                HANDLERS.RegisterHandler(1101, Agit.GetType());
                HANDLERS.RegisterHandler(1101, Agit.GetType().GetMethod("OnLeaveAgit"));

                HANDLERS.RegisterHandler(1106, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(1106, PlayerRequest.GetType().GetMethod("OnAgitMapCatalogue"));

                HANDLERS.RegisterHandler(1114, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(1114, PlayerRequest.GetType().GetMethod("OnAgitStoreCatalog"));

                HANDLERS.RegisterHandler(1116, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(1116, PlayerRequest.GetType().GetMethod("OnAgitStoreMaterial"));

                HANDLERS.RegisterHandler(1141, Agit.GetType());
                HANDLERS.RegisterHandler(1141, Agit.GetType().GetMethod("OnSetObjetctAgit"));

                HANDLERS.RegisterHandler(1144, Shop.GetType());
                HANDLERS.RegisterHandler(1144, Shop.GetType().GetMethod("OnChat"));

                HANDLERS.RegisterHandler(1184, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(1184, PlayerRequest.GetType().GetMethod("OnFaityTreeLvTable"));

                HANDLERS.RegisterHandler(1186, Agit.GetType());
                HANDLERS.RegisterHandler(1186, Agit.GetType().GetMethod("OnAgitTutorialDone"));

                HANDLERS.RegisterHandler(1188, Agit.GetType());
                HANDLERS.RegisterHandler(1188, Agit.GetType().GetMethod("OnAgitTutorial"));

                HANDLERS.RegisterHandler(1226, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(1226, PlayerRequest.GetType().GetMethod("OnInvenBuffItemList"));

                HANDLERS.RegisterHandler(1282, userLetter.GetType());
                HANDLERS.RegisterHandler(1282, userLetter.GetType().GetMethod("OpenLetter"));

                HANDLERS.RegisterHandler(1289, userLetter.GetType());
                HANDLERS.RegisterHandler(1289, userLetter.GetType().GetMethod("ReadLetter"));

                HANDLERS.RegisterHandler(1292, userLetter.GetType());
                HANDLERS.RegisterHandler(1292, userLetter.GetType().GetMethod("GetItemLetter"));

                HANDLERS.RegisterHandler(1338, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(1338, PlayerRequest.GetType().GetMethod("OnExpPotionList"));

                HANDLERS.RegisterHandler(1342, userGacha.GetType());
                HANDLERS.RegisterHandler(1342, userGacha.GetType().GetMethod("Depot_Char_tab"));

                HANDLERS.RegisterHandler(1344, userDepot.GetType());
                HANDLERS.RegisterHandler(1344, userDepot.GetType().GetMethod("DepotInsert"));

                HANDLERS.RegisterHandler(1346, userDepot.GetType());
                HANDLERS.RegisterHandler(1346, userDepot.GetType().GetMethod("DepotRemove"));

                HANDLERS.RegisterHandler(1355, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(1355, PlayerRequest.GetType().GetMethod("DepotChar"));

                HANDLERS.RegisterHandler(1340, PlayerRequest.GetType());
                HANDLERS.RegisterHandler(1340, PlayerRequest.GetType().GetMethod("OnDepotInfo"));

                HANDLERS.RegisterHandler(1408, Characters.GetType());
                HANDLERS.RegisterHandler(1408, Characters.GetType().GetMethod("NewCharacter"));

                HANDLERS.RegisterHandler(1464, manufactureS3.GetType());
                HANDLERS.RegisterHandler(1464, manufactureS3.GetType().GetMethod("OnSpeceficitemMaufactures3"));

                HANDLERS.RegisterHandler(1498, UserHeroShop.GetType());
                HANDLERS.RegisterHandler(1498, UserHeroShop.GetType().GetMethod("UpgradeInfo"));

                HANDLERS.RegisterHandler(1552, Shop.GetType());
                HANDLERS.RegisterHandler(1552, Shop.GetType().GetMethod("CashRatio"));

                HANDLERS.RegisterHandler(1555, Channel.GetType());
                HANDLERS.RegisterHandler(1555, Channel.GetType().GetMethod("CharSelectJoin"));

                HANDLERS.RegisterHandler(1595, Shop.GetType());
                HANDLERS.RegisterHandler(1595, Shop.GetType().GetMethod("packageInfoDetail"));

                HANDLERS.RegisterHandler(1612, inGame.GetType());
                HANDLERS.RegisterHandler(1612, inGame.GetType().GetMethod("RelayServerStatus"));
            }
            catch (Exception ex) { Log.Write("\n{0}\n{1}", ex.Message, ex.StackTrace); }
        }

        public void Session_Create(Object stateInfo)
        {
            Client_Running = true;
            Initialize_Session();
            Initialize_Handlers();
            GET_KEY_CRYPTO.SEND_CRYPTOBUFFER(this);
            Log.Write("clog : KTRUser::KSkTRUser::OnClientConnected(), {0}-{1}-{2}.", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            while (Client_Running)
            {
                try
                {
                    Buffer_Size = 0;
                    if (Client_Running)
                    {
                        if ((Buffer_Size = Client.Client.Receive(BUFFER, 0, 38074, 0)) >= 32)
                            Session_Receive(BUFFER, Buffer_Size);
                        else
                            Session_Destroy();

                    }
                    else
                        Session_Destroy();
                }
                catch
                {
                    Session_Destroy();
                }
            }
        }

        public void Session_Send(WriteBuffer Write, short PACKETID, bool FLAG = false, short PREFIX = -1)
        {
            try
            {
                if (Client_Running == true)
                {
                    Payload PAYLOAD = new Payload(Write.GetBuffer(), PACKETID, FLAG);
                    var PREFIX_GENERATOR = new Random();
                    short NEW_PREFIX;
                    if (PREFIX == -1)
                    {
                        NEW_PREFIX = (short)PREFIX_GENERATOR.Next();
                    }
                    else
                    {
                        NEW_PREFIX = 0;
                    }

                    int COUNT = 1;
                    byte[] GENERATE_IV = new byte[8];
                    byte BYTE_TEMP;

                    Random random = new Random();
                    BYTE_TEMP = (byte)random.Next(0x00, 0xFF);

                    for (int i = 0; i < GENERATE_IV.Length; i++)
                    {
                        GENERATE_IV[i] = BYTE_TEMP;
                    }

                    byte[] ENCRYPT_BUFFER = Cryptography.ENCRYPT(PAYLOAD.Data, GENERATE_IV);

                    ushort NEW_BUFFER_SIZE = (ushort)(16 + ENCRYPT_BUFFER.Length + 10);

                    byte[] GENERATE_HMAC = new byte[10];

                    HMACMD5 NEW_HMAC = new HMACMD5(Cryptography.AUTHENTIC_KEY);

                    byte[] CONCAT_BUFFER = Sequence.Concat(BitConverter.GetBytes(PREFIX), BitConverter.GetBytes(COUNT), GENERATE_IV, ENCRYPT_BUFFER);

                    byte[] AUTH_CODE = Sequence.ReadBlock(NEW_HMAC.ComputeHash(Sequence.Concat(BitConverter.GetBytes(PREFIX), BitConverter.GetBytes(COUNT), GENERATE_IV, ENCRYPT_BUFFER)), 0, 10);

                    byte[] BUFFER_RESULT = Sequence.Concat(BitConverter.GetBytes(NEW_BUFFER_SIZE), CONCAT_BUFFER, AUTH_CODE);

                    Client.Client.Send(BUFFER_RESULT, 0, BUFFER_RESULT.Length, 0);
                    Log.Write("clog : KTRUser::KSkTRUser::OnSendCompleted({0}), {1}-{2}-{3}. {4}:{5}:{6}", PACKETID, DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Second, DateTime.Now.Minute, DateTime.Now.Hour);
                }
            }
            catch (Exception ex)
            {
                Log.Write("\n{0}\n{1}", ex.Message, ex.StackTrace);
            }
        }

        private void Session_Receive(byte[] Buffer, int packetSize)
        {
            try
            {
                ReadBuffer r0 = new ReadBuffer(Buffer, 0);
                var packetBuffer = new byte[packetSize];
                Array.Copy(Buffer, 0, packetBuffer, 0, packetSize);

                var packetPosition = 0;
                ReadBuffer r1 = new ReadBuffer(Buffer, 0);
                while (packetPosition < packetSize)
                {
                    var p0Size = r1.GetUShort();
                    var p0Buffer = r1.ArrayBytes(p0Size - 2);
                    var payload = MountPacket.Mount(p0Buffer, Cryptography);
                    packetPosition += p0Size;
                    SessionInvoke(payload);
                }
            }
            catch (Exception e)
            {
                Log.Write("\n{0}\n{1}\n", e.Message, e.StackTrace);
            }
        }

        private void SessionInvoke(byte[] payload)
        {
            ushort currentOp = 0;
            try
            {
                ReadBuffer reader = new ReadBuffer(payload, 0, true);
                var opcode = (ushort)((payload[0] << 8) | (payload[1]));
                currentOp = opcode;
                if (HANDLERS.HANDLER.ContainsKey(opcode))
                {
                    Type type = Type.GetType(HANDLERS.TYPE_HANDLER[opcode].ToString());

                    object classInstance = Activator.CreateInstance(type);
                    HANDLERS.HANDLER[opcode].Invoke(classInstance, new object[] { this, reader });
                    Log.Write("clog : KTRUser::KSkTRUser::OnRecvCompleted({0}), {1}-{2}-{3}. {4}:{5}:{6}", opcode, DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Second, DateTime.Now.Minute, DateTime.Now.Hour);
                }
                else
                {
                    WriteBuffer wb = new WriteBuffer();
                    wb.Int(0);
                    Session_Send(wb, (short)(opcode + 1));
                    Log.Write("clog : KTRUser::KSkTRUser::OnRecvFailed,Packet unknown {0}! {1}-{2}-{3}. {4}:{5}:{6}", opcode, DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Second, DateTime.Now.Minute, DateTime.Now.Hour);
                    Log.Write("\nclog : KTRUser::KSkTRUser::OnRecvFailed, Payload: \n{0}", BitConverter.ToString(payload).Replace("-", " "));
                }
            }
            catch (Exception e)
            {
                Log.Write("\n{0}\nError in Packet:({1});\n\n", e.ToString(), currentOp);

                WriteBuffer wb = new WriteBuffer();
                wb.Int(0);
                Session_Send(wb, (short)(currentOp + 1));
            }
        }

        private void Session_Destroy()
        {
            if (Account.CurrentRoom != null)
                lobby.ProcessExit(this);

            if (Account.SquareID != -1)
                Square.LeaveSquare(this, null);

            GameServer.List_Users.Remove(this);
            Log.Write("clog : KTRUserManager::Tick(), {0}-{1}-{2}. {3}:{4}:{5}, Delete User : {6}", DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Second, DateTime.Now.Minute, DateTime.Now.Hour, Thread.CurrentThread.ManagedThreadId);
            Client_Running = false;
            Client.Close();
        }
    }
}