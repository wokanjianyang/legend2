using DG.Tweening;
using Game.Dialog;
using SDD.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SA.CrossPlatform.UI;
using UnityEngine;
using zFramework.Internal;
using Newtonsoft.Json;
using System.Text;
using Game.Data;

namespace Game
{
    public class GameProcessor : MonoBehaviour
    {
        public static GameProcessor Inst { get; private set; } = null;

        public MapData MapData { get; private set; }

        //public User User { get; private set; }

        public PlayerManager PlayerManager;

        private ABattleRule BattleRule;

        private BattleRule_Mine MineRule;

        public Transform PlayerRoot { get; private set; }

        public Transform EffectRoot { get; private set; }
        public Transform UIRoot_Top { get; private set; }

        public EventManager EventCenter { get; private set; }

        public Player_Info PlayerInfo { get; set; }

        public long CurrentTimeSecond { get; private set; }

        private List<Coroutine> delayActionIEs = new List<Coroutine>();

        private bool isLoadMap = false;
        private long saveTime = 0;
        private int onlineTime = 0;

        // public bool RefreshSkill = false; //是否要刷新技能
        public bool isTimeError = false;
        public bool isCheckError = false;
        public bool isVersionError = false;


        private bool isGameOver { get; set; } = true;

        public delegate void ShowDialog(string msg, bool showButton, Action doneAction, Action cancleAction);

        public ShowDialog ShowSecondaryConfirmationDialog;

        private float currentSaveTime = 0f;

        private float currentToastShowTime = 0f;
        private List<ShowGameMsgEvent> toastTaskList = new List<ShowGameMsgEvent>();
        private GameObject barragePrefab;

        private Coroutine ie_autoExitKey = null;

        private Coroutine ie_autoStartMap = null;

        private Coroutine ie_GameOver = null;

        //副本临时设置
        public bool Net = true;

        void Awake()
        {
            if (Inst != null)
                Destroy(this);
            else
                Inst = this;
        }

        public void OnDestroy()
        {
            if (PlayerManager != null)
            {
                PlayerManager.OnDestroy();
            }

            foreach (var ie in delayActionIEs)
            {
                StopCoroutine(ie);
            }
            delayActionIEs.Clear();
        }

        // Start is called before the first frame update
        void Start()
        {

        }


        void Update()
        {
            this.ShowNextToast();

            if (this.IsGameOver())
            {
                return;
            }
            if (isLoadMap)
            {
                this.BattleRule?.OnUpdate();
                //this.MineRule?.OnUpdate();
            }

            if (User_Data_Manager.Data == null)
            {
                return;
            }

            //计算泡点经验
            SecondRewarod();

            //每分钟存档一次
            long ct = TimeHelper.ClientNowSeconds();
            if (saveTime == 0)
            {
                saveTime = ct;
            }
            if (ct - saveTime > 20)
            {
                onlineTime++;
                saveTime = ct;

                this.SaveData();

                //Debug.Log("onlineTime:" + onlineTime);

                if (User_Data_Manager.Data.Account != "" && onlineTime > 10 && ConfigHelper.Channel != ConfigHelper.Channel_Tap)
                {
                    long at = User_Data_Manager.Data.LastUploadTime;
                    if (ct - at > 1800)
                    {
                        User_Data_Manager.Data.LastUploadTime = ct;

                        string str_json = JsonConvert.SerializeObject(User_Data_Manager.Data, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto });
                        str_json = EncryptionHelper.AesEncrypt(str_json);

                        string md5 = EncryptionHelper.Md5(str_json);
                        byte[] bytes = Encoding.UTF8.GetBytes(str_json);

                        Dictionary<string, string> headers = new Dictionary<string, string>();
                        headers.Add("md5", md5);

                        StartCoroutine(NetworkHelper.UploadData(bytes, headers,
                                (WebResultWrapper result) =>
                                {
                                    if (result.Code == StatusMessage.OK)
                                    {
                                        User_Data_Manager.Data.SaveTicketTime = ct;
                                        this.EventCenter.Raise(new ShowGameMsgEvent() { Content = "自动存档成功", ToastType = ToastTypeEnum.Success });
                                    }

                                },
                               null));

                        return;
                    }

                    long bt = User_Data_Manager.Data.LastSaveTime;
                    if (ct - bt > 900)
                    {
                        User_Data_Manager.Data.LastSaveTime = ct;

                        if (User_Data_Manager.Data.Account != "")
                        {
                            string param = NetworkHelper.BuildUpdateParam(User_Data_Manager.Data);

                            StartCoroutine(NetworkHelper.UpdateInfo(param,
                                    (WebResultWrapper result) =>
                                    {
                                        if (result.Code == StatusMessage.OK)
                                        {
                                            //Debug.Log("update info success");
                                        }
                                    },
                                   null));
                            return;
                        }
                    }

                }
            }
        }

        private void SecondRewarod()
        {
            User user = User_Data_Manager.Data;
            if (user == null)
            {
                return;
            }

            if (isTimeError)
            {
                if (ie_GameOver == null)
                {
                    ie_GameOver = StartCoroutine(this.AutoExitApp(ExitType.Time));
                }

                return;
            }

            if (user.SecondExpTick == 0)
            {
                if (!isTimeError)
                {
                    user.SecondExpTick = TimeHelper.ClientNowSeconds();
                }
            }
            else
            {
                if (TimeHelper.ClientNowSeconds() < (user.SecondExpTick - 60 * 2))
                {
                    isTimeError = true;
                    return;
                }

                long tempTime = TimeHelper.ClientNowSeconds() - user.SecondExpTick;
                if (tempTime >= 5)
                {
                    user.SecondExpTick += 5;
                    user.SecondTotal++;
                    user.InlineTime += 5;
                }
            }
        }

        public bool LoadInit(string str_json, string account, string accountId, int serial)
        {
            //Debug.Log(str_json);

            //反序列化
            User user = JsonConvert.DeserializeObject<User>(str_json, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            });

            if (user != null)
            {
                User_Data_Manager.Data = user;
                if (account != "")  //QQ版本才覆盖ID，Tap版本不处理
                {
                    User_Data_Manager.Data.Account = account;
                    User_Data_Manager.Data.AccountId = accountId;
                }
                User_Data_Manager.Data.OldFile = false;
                User_Data_Manager.Data.Serial = serial;
                User_Data_Manager.Data.LoadTicketTime = TimeHelper.ClientNowSeconds();
                //this.User.DataDate = DateTime.Now.Ticks;

                return true;
            }

            return false;
        }

        public void Init(long currentTimeSecond)
        {
            if (currentTimeSecond > 0)
            {
                this.CurrentTimeSecond = currentTimeSecond;
            }

            this.EventCenter = new EventManager();
            this.PlayerInfo = Canvas.FindObjectOfType<Player_Info>(true);

            //启动就加载用户存档
            if (User_Data_Manager.Data == null)
            {
                StartCoroutine(this.AutoExitApp(ExitType.LoadError));
                return;
                //加载失败
            }

            User_Data_Manager.Data.Init();


            //判断是否非法时间
            if (AppHelper.StartTime < ConfigHelper.PackTime)
            {
                //load时间小于打包时间,必定是往前修改了时间
                isTimeError = true;
            }

            if (AppHelper.StartTime > ConfigHelper.PackEndTime)
            {
                //load时间大于结束时间,必须要更新
                isVersionError = true;
            }

            if (User_Data_Manager.Data.SecondExpTick > AppHelper.StartTime)
            {
                //收益时间已经大于启动时间了，必然是往后改了
                isTimeError = true;
            }

            if (!User_Data_Manager.Data.Record.Check())
            {
                isCheckError = true;
            }

            int MaxVersion = User_Data_Manager.Data.VersionLog.Select(m => m.Key).Max();
            if (ConfigHelper.Version < MaxVersion)
            {
                isVersionError = true;
            }

            long currentTick = TimeHelper.ClientNowSeconds();

            if (Math.Abs(AppHelper.StartTime - currentTick) > 60 * 2)
            {
                //终端时间和网络时间差2分钟
                isTimeError = true;
            }

            if (!isTimeError && !isCheckError && !isVersionError && User_Data_Manager.Data.SecondExpTick >= 0)
            {
                Dialog_OfflineExp offlineExp = Canvas.FindObjectOfType<Dialog_OfflineExp>(true);
                offlineExp.ShowOffline();

                //计算离线后，立即存档
                //this.SaveData();
            }

            this.Run();
        }

        public void Run()
        {
            var coms = Canvas.FindObjectsOfType<MonoBehaviour>(true);
            var battleComs = coms.Where(com => com is IBattleLife).Select(com => com as IBattleLife).ToList();
            battleComs.Sort((a, b) =>
            {
                if (a.Order < b.Order)
                {
                    return -1;
                }
                else if (a.Order > b.Order)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            });
            foreach (var com in battleComs)
            {
                com.OnBattleStart();
            }

            this.EventCenter.AddListener<ShowGameMsgEvent>(ShowGameMsg);
            this.EventCenter.AddListener<BattlerEndEvent>(this.OnEndCopy);
            this.EventCenter.AddListener<CheckGameCheatEvent>(CheckGameCheat);
            this.EventCenter.AddListener<NewVersionEvent>(NewVersion);

            this.UIRoot_Top = GameObject.Find("Canvas/UIRoot/Top").transform;
            this.barragePrefab = Resources.Load<GameObject>("Prefab/Dialog/Toast");

            if (isTimeError)
            {
                StartCoroutine(this.AutoExitApp(ExitType.Time));
                return;
            }
            if (isVersionError)
            {
                StartCoroutine(this.AutoExitApp(ExitType.Version));
                return;
            }
            if (User_Data_Manager.Data.OldFile)
            {
                StartCoroutine(this.AutoExitApp(ExitType.OldFile));
                return;
            }
            if (isCheckError || User_Data_Manager.Data.GameDoCheat211)
            {
                StartCoroutine(this.AutoExitApp(ExitType.Change));
                return;
            }

            User_Data_Manager.Data.AdData.Check();
        }

        public void LoadMin()
        {
            this.MineRule = new BattleRule_Mine();
        }

        public void LoadMap(RuleType ruleType, Transform map, Dictionary<string, object> param)
        {
            MapData = map.GetComponentInChildren<MapData>();
            MapData.Clear();
            AppHelper.Map_Serial++;

            this.PlayerRoot = MapData.transform.parent.Find("[PlayerRoot]").transform;

            this.EffectRoot = MapData.transform.parent.Find("[EffectRoot]").transform;

            bool autoHero = true;

            switch (ruleType)
            {
                case RuleType.Normal:
                    if (ConfigHelper.EnvTest == 1)
                    {
                        this.BattleRule = new BattleRule_Test();
                    }
                    else
                    {
                        this.BattleRule = new BattleRule_Normal();
                    }
                    break;
                case RuleType.Offline:
                    this.BattleRule = new BattleRule_Offline(param);
                    break;
                case RuleType.MainStage:
                    this.BattleRule = new BattleRule_MainStage(param);
                    break;
                case RuleType.Phantom:
                    this.BattleRule = new BattleRule_Phantom(param);
                    break;
                case RuleType.BossFamily:
                    this.BattleRule = new Battle_BossFamily(param);
                    break;
                case RuleType.Defend:
                    this.BattleRule = new Battle_Defend(param);
                    break;
                case RuleType.HeroPhantom:
                    autoHero = false;
                    this.BattleRule = new BattleRule_HeroPhantom(param);
                    break;
                case RuleType.Infinite:
                    this.BattleRule = new BattleRule_Infinite(param);
                    break;
                case RuleType.Legacy:
                    this.BattleRule = new BattleRule_Legacy(param);
                    break;
                case RuleType.Pill:
                    this.BattleRule = new BattleRule_Pill(param);
                    break;
                case RuleType.Pill2:
                    this.BattleRule = new BattleRule_Pill2(param);
                    break;
                case RuleType.Materail:
                    this.BattleRule = new BattleRule_Material(param);
                    break;
                case RuleType.Babel:
                    this.BattleRule = new BattleRule_Babel(param);
                    break;
                case RuleType.Myth:
                    this.BattleRule = new BattleRule_Myth(param);
                    break;
                case RuleType.Seal:
                    this.BattleRule = new BattleRule_Seal(param);
                    break;
                case RuleType.World:
                    this.BattleRule = new BattleRule_World(param);
                    break;
                case RuleType.Festive:
                    autoHero = false;
                    this.BattleRule = new BattleRule_Festive(param);
                    break;
                case RuleType.Shengxiao:
                    autoHero = false;
                    this.BattleRule = new BattleRule_Shengxiao(param);
                    break;
                case RuleType.Spirit:
                    autoHero = false;
                    this.BattleRule = new BattleRule_Spirit(param);
                    break;
            }

            if (autoHero)
            {
                this.PlayerManager.LoadHero(ruleType);

            }

            isLoadMap = true;

            //this.PlayerInfo.SetShow(false);
            //if (ruleType != RuleType.Normal)
            //{
            //   
            //}

            this.StartGame();
        }

        public void DelayAction(float delay, Action callback)
        {
            var ie = StartCoroutine(IE_DelayAction(delay, callback));
            delayActionIEs.Add(ie);
        }
        private IEnumerator IE_DelayAction(float delay, Action callback)
        {
            yield return new WaitForSeconds(delay);
            callback?.Invoke();
        }

        //public void Pause()
        //{
        //    this.PauseCounter--;
        //    //this.PlayerManager.Save();
        //}

        //public void Resume()
        //{
        //    this.PauseCounter++;
        //}

        public bool IsGameOver()
        {
            //return this.PauseCounter == 0;
            return this.isGameOver;
        }

        public void UpdateInfo()
        {
            if (User_Data_Manager.Data != null)
            {
                this.EventCenter.Raise(new UserAttrChangeEvent());
            }

            if (this.PlayerManager != null && this.PlayerManager.GetHero() != null)
            {
                if (AppHelper.CurrentMapId <= 6)  //前面6张图，变更人物属性立即刷新战斗属性
                {
                    this.PlayerManager.GetHero().EventCenter.Raise(new HeroUpdateSkillEvent());
                    this.PlayerManager.GetHero().EventCenter.Raise(new HeroAttrChangeEvent());
                }
            }
        }

        private void ShowGameMsg(ShowGameMsgEvent e)
        {
            if (barragePrefab == null)
            {
                return;
            }
            toastTaskList.Add(e);
            this.ShowNextToast();
        }

        private void CheckGameCheat(CheckGameCheatEvent e)
        {
            if (User_Data_Manager.Data != null)
            {
                User_Data_Manager.Data.GameDoCheat211 = true;
            }
            StartCoroutine(this.AutoExitApp(ExitType.Change));
        }
        public void NewVersion(NewVersionEvent e)
        {
            User user = User_Data_Manager.Data;
            if (e.Type == 1)
            {
                if (user != null)
                {
                    user.OldFile = true;
                }
                StartCoroutine(this.AutoExitApp(ExitType.OldFile));
            }
            else
            {
                if (user != null)
                {
                    user.VersionLog[e.Version] = TimeHelper.ClientNowSeconds();
                }
                StartCoroutine(this.AutoExitApp(ExitType.Version));
            }
        }

        private void OnEndCopy(BattlerEndEvent e)
        {
            if (ie_autoExitKey != null)
            {
                StopCoroutine(ie_autoExitKey);
            }
            ie_autoExitKey = null;
        }

        private void ShowNextToast()
        {
            if (Time.realtimeSinceStartup - currentToastShowTime > 0.2f)
            {
                if (toastTaskList.Count > 0)
                {
                    var toast = toastTaskList[0];
                    toastTaskList.RemoveAt(0);

                    currentToastShowTime = Time.realtimeSinceStartup;

                    var msg = GameObject.Instantiate(barragePrefab);

                    msg.transform.SetParent(this.UIRoot_Top);


                    var msgX = 0;
                    var msgY = 200;

                    msg.transform.localPosition = new Vector3(msgX, msgY);
                    var com = msg.GetComponent<Dialog_Msg>();

                    var color = "FFFFFF";
                    switch (toast.ToastType)
                    {
                        case ToastTypeEnum.Normal:
                            color = "FFFFFF";
                            break;
                        case ToastTypeEnum.Failure:
                            color = "FF0000";
                            break;
                        case ToastTypeEnum.Success:
                            color = "CBFFC1";
                            break;
                        default:
                            color = "FFFFFF";
                            break;
                    }

                    com.tmp_Msg_Content.text = string.Format("<color=#{0}>{1}</color>", color, toast.Content);

                    //首先要创建一个DOTween队列
                    Sequence seq = DOTween.Sequence();

                    //seq.Append  里面是让主相机振动的临时试验代码
                    seq.Append(msg.transform.DOLocalMoveY(msgY + 100, 1f));

                    //seq.AppendInterval 传入的是一个时间数值，是在队列上一句代码执行完毕隔多长时间执行下一句代码
                    float delayedTimer = 0.5f;
                    seq.AppendInterval(delayedTimer);

                    seq.AppendCallback(() =>
                    {
                        GameObject.Destroy(msg);
                    });
                }

            }
        }

        public void SaveData()
        {
            if (Time.realtimeSinceStartup - currentSaveTime > 10f)
            {
                //Debug.Log("SaveData:" + Time.realtimeSinceStartup);
                //最近5S前存档了,才会继续存档
                currentSaveTime = Time.realtimeSinceStartup;

                User_Data_Manager.Save();
            }
        }

        public void SaveNetData()
        {
            if (ConfigHelper.Channel == ConfigHelper.Channel_Tap)
            {
                return;
            }

            try
            {
                User user = User_Data_Manager.Data;

                if (user.Account == "")
                {
                    return;
                }

                string str_json = JsonConvert.SerializeObject(user, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto });
                str_json = EncryptionHelper.AesEncrypt(str_json);

                string md5 = EncryptionHelper.Md5(str_json);
                //Debug.Log("save md5:" + md5);
                byte[] bytes = Encoding.UTF8.GetBytes(str_json);

                Dictionary<string, string> headers = new Dictionary<string, string>();
                headers.Add("md5", md5);

                //再存储新档
                StartCoroutine(NetworkHelper.UploadData(bytes, headers,
                        (
                            WebResultWrapper result) =>
                        {
                            this.Net = true;
                        },
                        () =>
                        {
                            this.Net = false;
                        }));
            }
            catch (Exception ex)
            {

            }
        }

        public void SaveRecord(string type, string condition)
        {
            try
            {
                User user = User_Data_Manager.Data;

                if (user.Account == "")
                {
                    return;
                }

                //再存储新档
                StartCoroutine(NetworkHelper.SaveRank(user.AccountId, type, condition,
                        (WebResultWrapper result) =>
                        {
                            if (result.Code == StatusMessage.OK)
                            {
                                //this.EventCenter.Raise(new ShowGameMsgEvent() { Content = "更新纪录成功", ToastType = ToastTypeEnum.Success });
                            }
                            else
                            {
                                this.EventCenter.Raise(new ShowGameMsgEvent() { Content = result.Msg, ToastType = ToastTypeEnum.Failure });
                            }
                        },
                        () =>
                        {
                            this.EventCenter.Raise(new ShowGameMsgEvent() { Content = "更新纪录失败" });
                        }));
            }
            catch (Exception ex)
            {
                this.EventCenter.Raise(new ShowGameMsgEvent() { Content = "更新纪录失败" });
            }
        }

        void OnApplicationPause(bool isPaused)
        {
            //if(isPaused)
            //{
            //    this.Pause();
            //}
            //else
            //{
            //    this.Resume();
            //}
        }

        void OnApplicationQuit()
        {
            //TODO 存档
            User_Data_Manager.Save();
        }


        public void CloseBattle(RuleType ruleType, long time)
        {
            ie_autoExitKey = StartCoroutine(this.AutoExitMap(ruleType, time, ConfigHelper.AutoExitMapTime));
        }

        public void SetGameOver(PlayerType winCamp)
        {
            this.PlayerInfo.SetShow(false);
            this.isGameOver = true;
        }

        public void StartGame()
        {
            this.PlayerInfo.SetShow(true);
            this.isGameOver = false;

            //Debug.Log("StartGame");
        }

        private IEnumerator AutoExitMap(RuleType ruleType, long time, int cd)
        {
            for (int i = 0; i < cd; i++)
            {
                PlayerManager.GetHero().EventCenter.Raise(new ShowMsgEvent()
                {
                    Type = MsgType.Normal,
                    Content = $"{(cd - i)}秒后退出"
                });
                yield return new WaitForSeconds(1f);
            }

            User user = User_Data_Manager.Data;

            if (ruleType == RuleType.Babel && AppHelper.SetData.Babel_Auto && user.BabelData.Count > 0)
            {
                this.AutoStartMap(ruleType);
            }
            else if (ruleType == RuleType.Myth && AppHelper.SetData.Myth_Auto)
            {
                this.AutoStartMap(ruleType);
            }
            else if (ruleType == RuleType.Seal && AppHelper.SetData.Seal_Auto)
            {
                //判断卷轴
                long c = user.GetBagItemCount(ItemHelper.Seal_Ticket);
                if (c <= 0)
                {
                    GameProcessor.Inst.EventCenter.Raise(new ShowGameMsgEvent() { Content = "铭文卷轴数量不足", ToastType = ToastTypeEnum.Failure });
                }
                else
                {
                    GameProcessor.Inst.EventCenter.Raise(new SystemUseEvent()
                    {
                        Type = ItemType.Material,
                        ItemId = ItemHelper.Seal_Ticket,
                        Quantity = 1
                    });

                    this.AutoStartMap(ruleType);
                }
            }
            else  //不自动挑战的，就自动回到主线副本
            {
                Inst.EventCenter.Raise(new ChangeMainMapEvent() { Type = RuleType.Normal, MapId = AppHelper.CurrentMapId });
            }
        }

        private void AutoStartMap(RuleType ruleType)
        {
            GameProcessor.Inst.ShowSecondaryConfirmationDialog?.Invoke(ConfigHelper.AutoStartMapTime + "S后自动挑战", true,
                () =>
                {
                    StopCoroutine(ie_autoStartMap);
                    AutoRunMap(ruleType);
                }, () =>
                {
                    StopCoroutine(ie_autoStartMap);
                });

            ie_autoStartMap = StartCoroutine(this.ShowAutoStartMap(ruleType));
        }

        private IEnumerator ShowAutoStartMap(RuleType ruleType)
        {
            int cd = ConfigHelper.AutoStartMapTime;
            for (int i = 0; i < cd; i++)
            {
                this.EventCenter.Raise(new SecondaryConfirmTextEvent() { Text = $"{(cd - i)}S后自动挑战" });
                yield return new WaitForSeconds(1f);
            }

            this.EventCenter.Raise(new SecondaryConfirmCloseEvent());

            AutoRunMap(ruleType);
        }

        private void AutoRunMap(RuleType ruleType)
        {
            //this.EventCenter.Raise(new CopyViewCloseEvent());

            //Debug.Log("auto type :" + ruleType);

            switch (ruleType)
            {
                case RuleType.Babel:
                    Inst.EventCenter.Raise(new ChangeMainMapEvent() { Type = RuleType.Babel, MapId = 0 });
                    break;
                case RuleType.World:
                    this.EventCenter.Raise(new WorldStartEvent() { Id = AppHelper.World_Auto_Id });
                    break;
                case RuleType.Phantom:
                    this.EventCenter.Raise(new PhantomStartEvent() { PhantomId = AppHelper.Phantom_Auto_Id });
                    break;
                case RuleType.BossFamily:
                    this.EventCenter.Raise(new AutoStartBossFamily());
                    break;
                case RuleType.Myth:
                    Inst.EventCenter.Raise(new ChangeMainMapEvent() { Type = RuleType.Myth });
                    break;
                case RuleType.Seal:
                    Inst.EventCenter.Raise(new ChangeMainMapEvent() { Type = RuleType.Seal, MapId = AppHelper.SealMapId });
                    break;
                case RuleType.Shengxiao:
                    this.EventCenter.Raise(new ShengxiaoStartEvent() { Id = AppHelper.Shengxiao_Id });
                    break;
                case RuleType.Spirit:
                    this.EventCenter.Raise(new SpiritStartEvent() { Id = AppHelper.Spirit_Id });
                    break;
            }
        }

        private IEnumerator AutoExitApp(ExitType type)
        {
            this.isGameOver = true;

            string text = "";

            switch (type)
            {
                case ExitType.Version:
                    text = "后自动关闭游戏,请更新";
                    break;
                case ExitType.OldFile:
                    text = "后自动关闭游戏,这不是最新存档。\n可以卸载重新安装游戏，再绑定之后读取最新存档";
                    break;
                case ExitType.Change:
                    text = "后自动关闭游戏,请不要作弊";
                    break;
                case ExitType.LoadError:
                    text = "后自动关闭游戏,读档失败";
                    break;
                case ExitType.BlackList:
                    text = "后自动关闭游戏,您的账号是黑名单";
                    break;
                case ExitType.Time:
                    text = "后自动关闭游戏,没有得到正确的时间，存档时间为：" + TimeHelper.SecondsToDate(User_Data_Manager.Data.SecondExpTick).ToString() + "，当前设备时间为：" + DateTime.Now.ToString();
                    break;
                default:
                    text = "后自动关闭游戏";
                    break;
            }

            GameProcessor.Inst.ShowSecondaryConfirmationDialog?.Invoke("5S" + text, false, null, null);

            for (int i = 0; i < 5; i++)
            {
                this.EventCenter.Raise(new SecondaryConfirmTextEvent() { Text = $"{(5 - i)}S" + text });
                yield return new WaitForSeconds(1f);
            }

            Application.Quit();
        }
    }
}
