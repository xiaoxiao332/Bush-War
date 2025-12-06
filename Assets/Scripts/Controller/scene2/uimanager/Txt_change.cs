using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using Commond;
public class Txt_change : MonoBehaviour
{
    private Text txt;private bool canchange=false;private string str;
    // Start is called before the first frame update
    public void Initgam()
    {
        txt=GetComponent<Text>();
        Requestmodel.Instance.changetxt += Changetxt;
    }
    private void Changetxt(Result re,string str)
    {
        if (re == Result.Success)
        {
            this.str = str;canchange = true;
        }
    }
    private void Update()
    {
        if (canchange)
        {
            canchange = false;
            string[] op = str.Split(',');
            txt.transform.localScale = Vector3.one; txt.text = op[0].ToString();
            Sequence sequence = DOTween.Sequence();
            sequence.Append(txt.DOFade(1, 0.1f));
            sequence.Append(txt.transform.DOScale(3, 0.3f).SetDelay(0.3f));
            sequence.Append(txt.DOFade(0, 0.3f));
            if (int.Parse(op[0]) == 0)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
