//using QFramework;
using QFramework.Example;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace QFramework.CardApp
{

    public interface ILayoutModel : IModel
    {
        BindableProperty<int> horizonNum { get; }

        BindableProperty<int> verticalNum { get; }
    }
    public class LayoutModel : AbstractModel, ILayoutModel
    {

        public BindableProperty<int> horizonNum { get; set; } = new BindableProperty<int>(4);

        public BindableProperty<int> verticalNum { get; set; } = new BindableProperty<int>(4);

        protected override void OnInit()
        {

          
        }
    }
    public interface ITimeModel : IModel
    {

        BindableProperty<float> curTime { get; }

    }
    public class TimeModel : AbstractModel, ITimeModel
    {

        public BindableProperty<float> curTime { get; set; } = new BindableProperty<float>(0f);

        protected override void OnInit()
        {


        }
    }
    public interface ICardModel : IModel
    {

        List<int> openImg { get; }

        List<GameObject> cardList { get; }

        List<string> imageList { get; }
    }
    public class CardModel : AbstractModel, ICardModel
    {


        public List<int> openImg { get; set; } = new List<int>();

        public List<GameObject> cardList { get; set; } = new List<GameObject>();

        public List<string> imageList { get; set; } = new List<string>();

        protected override void OnInit()
        {

        }
    }
    public interface IScoreModel : IModel
    {
        public List<float> HistoryScores { get; }
        public List<GameObject> scoreBoxList { get; }

    }
    public class ScoreModel : AbstractModel, IScoreModel
    {

        public List<float> HistoryScores { get; set; }  

        public List<GameObject> scoreBoxList { get; set; } = new List<GameObject>();

        protected override void OnInit()
        {
            IStorage storage = this.GetUtility<IStorage>();
            HistoryScores = (List<float>)storage.LoadData(typeof(List<float>), "HistoryScores");
        }
    }
    public interface IAchievementSystem : ISystem
    {

    }

    public class AchievementSystem : AbstractSystem, IAchievementSystem
    {
        protected override void OnInit()
        {
           
        }
    }


    // 2.定义一个架构（提供 MVC、分层、模块管理等）
    public class CardApp : Architecture<CardApp>
    {
        protected override void Init()
        {
            // 注册 System 
            this.RegisterSystem<IAchievementSystem>(new AchievementSystem());

            // 注册 Model
            this.RegisterModel<ILayoutModel>(new LayoutModel());

            this.RegisterModel<ICardModel>(new CardModel());

            this.RegisterModel<IScoreModel>(new ScoreModel());

            this.RegisterModel<ITimeModel>(new TimeModel());

            // 注册存储工具的对象
            this.RegisterUtility<IStorage>(new PlayerPrefsDataMgr());


            
        }


        protected override void ExecuteCommand(ICommand command)
        {
            //Debug.Log("Before " + command.GetType().Name + "Execute");
            base.ExecuteCommand(command);
            //Debug.Log("After " + command.GetType().Name + "Execute");
        }

        protected override TResult ExecuteCommand<TResult>(ICommand<TResult> command)
        {
            //Debug.Log("Before " + command.GetType().Name + "Execute");
            var result = base.ExecuteCommand(command);
            //Debug.Log("After " + command.GetType().Name + "Execute");
            return result;
        }
    }

    public class TurnCardCommand : AbstractCommand
    {
      
        protected override void OnExecute()
        {
            ICardModel cardModel = this.GetModel<ICardModel>();
            if (cardModel.openImg.Count != 2)
            {
                return;
            }
            var model = this.GetModel<ILayoutModel>();
            int index0 = cardModel.openImg[0];
            int index1 = cardModel.openImg[1];
            CardController card0 = cardModel.cardList[index0].GetComponent<CardController>();
            CardController card1 = cardModel.cardList[index1].GetComponent<CardController>();
            if (!card0.isFaceUp||!card1.isFaceUp)
            {
                return;
            }
            if (cardModel.imageList[index0] == cardModel.imageList[index1])
            {
                cardModel.openImg.Clear();
            }
            else
            {
                card0.mistake();
                card1.mistake(); 
            }
        }
    }
    public class UpdateTimeCommand : AbstractCommand
    {
        float deltaTime = 0f;
        public UpdateTimeCommand()
        {
            
        }
        public UpdateTimeCommand(float deltaTime)
        {
            this.deltaTime = deltaTime;
        }
        protected override void OnExecute()
        {
            ITimeModel timeModel = this.GetModel<ITimeModel>();
            //Debug.Log("deltaTime"+deltaTime);
            timeModel.curTime.Value += deltaTime;
            this.SendEvent<TimeChangeEvent>();

        }
    }
    public class ShowWinCommand : AbstractCommand
    {
        protected override void OnExecute()
        {
            ICardModel cardModel = this.GetModel<ICardModel>();
            IScoreModel scoreModel = this.GetModel<IScoreModel>();
            ITimeModel timeModel = this.GetModel<ITimeModel>();
            IStorage storage = this.GetUtility<IStorage>();
            
            bool flag = true;
            for (int i = 0; i < cardModel.cardList.Count; i++)
            {
                CardController c = cardModel.cardList[i].GetComponent<CardController>();
                flag = c.isFaceUp && flag;
            }
            if (flag)
            {
                this.SendEvent<ShowWin>();
                this.SendEvent<PauseTimer>();
                scoreModel.HistoryScores.Add(timeModel.curTime.Value);
                storage.SaveData(scoreModel.HistoryScores, "HistoryScores");
            }
        }
    }


    // Controller
    
}
