using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace QFramework.CardApp
{
    [AddComponentMenu("QFramework/CardApp/layout")]
    public class LayoutController : MonoBehaviour,IController
    {
        // Start is called before the first frame update
        public RectTransform FirstTrans;
        private ILayoutModel LayoutModel;
        private ICardModel CardModel;
        private float gridWidth = 700f;
        private float gridHeight = 1000f;
        private GameObject card;
        private float maxX = 200f;
        private float maxY = 250f;
        private float minX = 100f;
        private float minY = 125f;
        void Awake()
        {
            LayoutModel = this.GetModel<ILayoutModel>();
            CardModel = this.GetModel<ICardModel>();
            CardModel = this.GetModel<ICardModel>();
        }
        private void OnEnable()
        {
            int horizonNum = LayoutModel.horizonNum.Value;
            int verticalNum = LayoutModel.verticalNum.Value;
            CardModel.imageList.Clear();
            layoutInit(horizonNum,verticalNum);
        }
        private void layoutInit(int horizonNum,int verticalNum)
        {
            card = Resources.Load<GameObject>("prefab/card");
            float firstX = Mathf.Clamp((gridWidth - (horizonNum - 1) * maxX) / 2, 0, gridWidth / 2) + FirstTrans.anchoredPosition3D.x;
            float firstY = -Mathf.Clamp((gridHeight - (verticalNum - 1) * maxY) / 2, 0, gridHeight / 2) + FirstTrans.anchoredPosition3D.y;
            Vector3 curPos = FirstTrans.anchoredPosition3D;
            curPos.x = firstX;
            curPos.y = firstY;
            Quaternion curRot = FirstTrans.localRotation;
            for (int i = 0; i < (horizonNum * verticalNum + 1) / 2; i++)
            {
                string ranImg = Random.Range(1, 5) + "_" + Random.Range(1, 6);
                CardModel.imageList.Add(ranImg);
            }
            List<string> imageList2 = new List<string>(CardModel.imageList);
            CardModel.imageList.AddRange(imageList2);
            if (horizonNum * verticalNum % 2 == 1)
            {
                CardModel.imageList.RemoveAt(CardModel.imageList.Count - 1);
            }
            Shuffle(CardModel.imageList);
            float deltaX = Mathf.Clamp(gridWidth / (horizonNum - 1), minX, maxX);
            float deltaY = Mathf.Clamp(gridHeight / (verticalNum - 1), minY, maxY);
            int count = 0;
            for (int i = 0; i < horizonNum; i++)
            {
                for (int j = 0; j < verticalNum; j++)
                {
                    curPos.x = firstX + i * deltaX;
                    curPos.y = firstY - j * deltaY;
                    GameObject go = Instantiate(card, curPos, curRot, transform);
                    go.GetComponent<RectTransform>().anchoredPosition3D = curPos;
                    CardModel.cardList.Add(go);
                    go.GetComponent<CardController>().index = count;
                    RandomCard(go, CardModel.imageList[count++]);
                }
            }
        }
        public static void Shuffle<T>(List<T> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                T temp = list[i];
                int randomIndex = Random.Range(i, list.Count);
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }
        private void RandomCard(GameObject card, string imgName)
        {
            SpriteRenderer sr = card.transform.Find("front").GetComponent<SpriteRenderer>();
            Sprite cur = Resources.Load<Sprite>("cards/" + imgName);
            if (cur != null)
            {
                sr.sprite = cur;
            }
            else
            {
                Debug.Log("cur:null");
            }

        }
        public IArchitecture GetArchitecture()
        {
            return CardApp.Interface;
        }
        // Update is called once per frame
        void Update()
        {

        }
    }

}