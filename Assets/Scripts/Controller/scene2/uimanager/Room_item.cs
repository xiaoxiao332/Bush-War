using Commond;
using UnityEngine;
using UnityEngine.UI;

public class Room_item : MonoBehaviour
{
    private string honest_username;
    private Text txt_id, txt_totalnum, txt_winnum;private Button btn_join;
    // Start is called before the first frame update
    public void Initgam(string id,string total,string win,string op)
    {
        honest_username = op;
        txt_id = transform.Find("txt_id").GetComponent<Text>();
        txt_totalnum=transform .Find ("txt_total").GetComponent<Text>();
        txt_winnum=transform .Find ("txt_win").GetComponent <Text>();
        btn_join=transform .Find ("btn_join").GetComponent<Button>();
        txt_id.text ="ID\n"+id;txt_totalnum.text ="总场次\n"+ total;
        txt_winnum.text ="获胜场次\n"+ win;
        btn_join.onClick.AddListener(Joinroom);
    }
    private void Joinroom()
    {
        string str =honest_username+','+ Clintmode.Instance.username +','+ Clintmode.Instance.totalnum.ToString() +','+
            Clintmode.Instance.winnum.ToString();
        Game2.Instance.Sendinfo(str, Requestcode.Uimanager, Actioncode.Joinroom);
    }
}
