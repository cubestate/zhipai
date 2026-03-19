using QFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace QFramework.CardApp
{
    [AddComponentMenu("QFramework/CardApp/card")]
    public class CardController : MonoBehaviour,IController
    {
        // Start is called before the first frame update
        private Animation anim;
        public int index;
        public bool isFaceUp;
        private bool isTurn;
        private ICardModel cardModel;
        void Start()
        {
            cardModel = this.GetModel<ICardModel>();
            isFaceUp = false;
            isTurn = false;
            anim = GetComponent<Animation>();
        }
        // Update is called once per frame
        void Update()
        {
            isTurn = anim.isPlaying;
            /*if (openImg.Count == 2 && isFaceUp == true && isTurn == false)
            {
                mistake();
            }*/
        }
        private void OnMouseDown()
        {
            if (isTurn || isFaceUp || cardModel.openImg.Count == 2)
            {
                return;
            }
            else
            {
                StartCoroutine(turnUp());
            }
        }
        public void mistake()
        {
            //Debug.Log("mistake"+index);
            StartCoroutine(turnDown());
        }
        IEnumerator turnUp()
        {
            cardModel.openImg.Add(index);
            anim.Play("turnup");
            yield return new WaitForSeconds(1f);
            isFaceUp = true;
            this.SendCommand<ShowWinCommand>();
            if (cardModel.openImg.Count == 2)
            {
                this.SendCommand<TurnCardCommand>();
            }
            //yield return new WaitForSeconds(3f);
            //anim.Play("turndown");
        }
        IEnumerator turnDown()
        {
            yield return new WaitForSeconds(2f);
            anim.Play("turndown");
            yield return new WaitForSeconds(1f);
            isFaceUp = false;
            cardModel.openImg.Remove(index);
            //Debug.Log("openImg:"+ openImg.Count);
        }

        public IArchitecture GetArchitecture()
        {
            return CardApp.Interface;
        }
    }

}

