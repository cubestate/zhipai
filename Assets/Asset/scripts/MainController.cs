using QFramework.CardApp;
using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using QFramework.Example;
using QFramework.PointGame;
namespace QFramework.CardApp
{
    public struct TimeChangeEvent
    {

    }
    public struct ShowWin 
    { 

    }
    public class MainController : MonoBehaviour, IController
    {
        private GameObject gameUI;
        private GameObject layoutUI;
        private GameObject scoresUI;
        private GameObject mainUI;

        private GameObject scoreContent;
        private GameObject scorebox;
        private Button btnStart;
        private Button btnQuit;
        private Button btnLayout;
        private Button btnScores;
        private Button btnScoresUIClose;
        private Button BtnlayoutUIClose;
        private Dropdown verticalInput;
        private Dropdown horizontalInput;
        private Text LastTimeScoreTxt;
        private Text TimesTxt;

        
        private Button BtnClose;
      

        private bool isScoreUIOpen;

        private Text timerText; // UI文本显示计时器
        public static GameObject txtWin;
        //public static BasicTimer basicTimer;

        private ILayoutModel layoutModel;
        private ICardModel cardModel;
        private IScoreModel scoreModel;
        private ITimeModel timeModel;
        // Start is called before the first frame update
        void Start()
        {
            layoutModel = this.GetModel<ILayoutModel>();
            cardModel = this.GetModel<ICardModel>();
            scoreModel = this.GetModel<IScoreModel>();
            timeModel = this.GetModel<ITimeModel>();

            scorebox = Resources.Load<GameObject>("prefab/scoreBox");
            gameUI = transform.Find("game").gameObject;
            layoutUI = transform.Find("layout").gameObject;
            scoresUI = transform.Find("scores").gameObject;
            mainUI = transform.Find("main").gameObject;
            scoreContent = scoresUI.transform.Find("Scroll View").Find("Viewport").Find("Content").gameObject;
            LastTimeScoreTxt = scoresUI.transform.Find("LastScoreTxt").gameObject.GetComponent<Text>();
            TimesTxt = scoresUI.transform.Find("TimesTxt").gameObject.GetComponent<Text>();
            btnScores = mainUI.transform.Find("BtnScores").GetComponent<Button>();
            Transform mainLayout = mainUI.transform.Find("layout");
            btnStart = mainLayout.Find("BtnStart").GetComponent<Button>();
            btnQuit = mainLayout.Find("BtnQuit").GetComponent<Button>();
            btnLayout = mainLayout.Find("BtnLayout").GetComponent<Button>();
            btnScoresUIClose = scoresUI.transform.Find("BtnClose").GetComponent<Button>();
            BtnlayoutUIClose = layoutUI.transform.Find("Close").GetComponent<Button>();
            verticalInput = layoutUI.transform.Find("VerticalNum").GetComponent<Dropdown>();
            horizontalInput = layoutUI.transform.Find("HorizonNum").GetComponent<Dropdown>();
            timerText = gameUI.transform.Find("timerText").GetComponent<Text>();
            BtnClose = gameUI.transform.Find("return").GetComponent<Button>();
            txtWin = gameUI.transform.Find("winTxt").gameObject;
            //basicTimer = gameObject.AddComponent<BasicTimer>();

            
            isScoreUIOpen = false;
            layoutModel.verticalNum.Value = 4;
            layoutModel.horizonNum.Value = 4;
            verticalInput.captionText.text = layoutModel.verticalNum.Value.ToString();
            horizontalInput.captionText.text = layoutModel.horizonNum.Value.ToString();

            btnStart.onClick.AddListener(() =>
            {
                mainUI.SetActive(false);
                gameUI.SetActive(true);
                this.SendEvent<InitTimer>();
            });
            btnQuit.onClick.AddListener(() =>
            {
                Debug.Log("quit");
                Application.Quit();
            });
            btnLayout.onClick.AddListener(() =>
            {
                layoutUI.SetActive(true);
            });
            btnScores.onClick.AddListener(() =>
            {
                isScoreUIOpen = !isScoreUIOpen;
                scoresUI.SetActive(isScoreUIOpen);
                for (int i = 0; i < scoreModel.scoreBoxList.Count; i++)
                {
                    Destroy(scoreModel.scoreBoxList[i]);
                }
                scoreModel.scoreBoxList.Clear();
                if (scoreModel.HistoryScores.Count == 0)
                {
                    LastTimeScoreTxt.text = "上次成绩：";
                }
                else
                {
                    string time = FormatTime(scoreModel.HistoryScores[scoreModel.HistoryScores.Count - 1]);
                    LastTimeScoreTxt.text = "上次成绩：" + time;
                }
                TimesTxt.text = "已玩次数：" + scoreModel.HistoryScores.Count;
                List<float> sortedScores = scoreModel.HistoryScores.OrderBy(n => n).ToList();
                for (int i = 0; i < Mathf.Min(sortedScores.Count, 10); i++)
                {
                    GameObject newScoreBox = Instantiate(scorebox, scoreContent.transform);
                    newScoreBox.transform.Find("Text").GetComponent<Text>().text = i + 1 + "    " + "cubestate" + "    " + FormatTime(sortedScores[i]);
                    scoreModel.scoreBoxList.Add(newScoreBox);
                }
            });
            btnScoresUIClose.onClick.AddListener(() =>
            {
                isScoreUIOpen = !isScoreUIOpen;
                scoresUI.SetActive(isScoreUIOpen);
            });
            BtnlayoutUIClose.onClick.AddListener(() =>
            {
                layoutUI.gameObject.SetActive(false);
            });
            verticalInput.onValueChanged.AddListener(obj =>
            {
                layoutModel.verticalNum.Value = verticalInput.captionText.text.ToInt();
            }
            );
            horizontalInput.onValueChanged.AddListener(obj =>
            {
                layoutModel.horizonNum.Value = horizontalInput.captionText.text.ToInt();
            }
            );
            BtnClose.onClick.AddListener(() =>
            {
                this.SendEvent<PauseTimer>();
                mainUI.SetActive(true);
                txtWin.SetActive(false);
                DestoryCard();
                gameUI.SetActive(false);
            });
            this.RegisterEvent<TimeChangeEvent>(e =>
            {
                // 更新UI显示
                if (timerText != null)
                {
                    //print("updateTimer:"+ GameController.timerText.text);
                    timerText.text = "已用时：" + FormatTime(timeModel.curTime.Value);
                }

            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            this.RegisterEvent<ShowWin>(e =>
            {
                // 更新UI显示
                txtWin.SetActive(true);

            }).UnRegisterWhenGameObjectDestroyed(gameObject);
        }
        public string FormatTime(float time)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            return string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        private void DestoryCard()
        {
            for (int i = 0; i < cardModel.cardList.Count; i++)
            {
                Destroy(cardModel.cardList[i]);
            }
            cardModel.cardList.Clear();
            cardModel.openImg.Clear();
        }
        public IArchitecture GetArchitecture()
        {
            return CardApp.Interface;
        }
    }

}
