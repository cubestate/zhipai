using QFramework.PointGame;
using UnityEngine;
using UnityEngine.UI;
namespace QFramework.CardApp
{
    struct InitTimer
    {

    }
    struct PauseTimer
    {

    }
    [AddComponentMenu("QFramework/CardApp/BasicTimer")]
    public class TimerController : MonoBehaviour,IController
    {
        //public float countdownTime = 60f; // 倒计时总时间（秒）
        public ITimeModel timeModel;     // 当前剩余时间
        private bool isTimerRunning = false; // 计时器是否正在运行

        void Awake()
        {
            timeModel = this.GetModel<ITimeModel>();
            this.RegisterEvent<InitTimer>(e =>
            {
                ResetTimer();
                StartTimer();

            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            this.RegisterEvent<PauseTimer>(e =>
            {
                PauseTimer();

            }).UnRegisterWhenGameObjectDestroyed(gameObject);
        }
        void Start()
        {

            // 初始化计时器
           
        }

        void Update()
        {
            UpdateTimer();
        }
        public void UpdateTimer()
        {
            //Debug.Log("UpdateTimer");
            if (isTimerRunning)
            {
                //timeModel.curTime.Value += ;
                //Debug.Log("send");
                this.SendCommand(new UpdateTimeCommand(Time.deltaTime));
            }
        }
        // 开始计时
        public void StartTimer()
        {
            isTimerRunning = true;
        }

        // 暂停计时
        public void PauseTimer()
        {
            isTimerRunning = false;
        }

        // 重置计时器
        public void ResetTimer()
        {
            timeModel.curTime.Value = 0f;
            isTimerRunning = false;
            this.SendEvent<TimeChangeEvent>();
        }

        // 格式化时间显示 (分:秒)
     

        public IArchitecture GetArchitecture()
        {
            return CardApp.Interface;
        }

        // 检查计时器是否正在运行（只读属性）
        public bool IsRunning
        {
            get { return isTimerRunning; }
        }
    }
}
