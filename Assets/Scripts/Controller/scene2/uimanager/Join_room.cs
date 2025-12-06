using UnityEngine.UI;
using UnityEngine;

public class Join_room : MonoBehaviour
{
    private Text txt_id, txt_totalnum, txt_winnum;
    // Start is called before the first frame update
    public void Initgam(string id, string total, string win)
    {
        txt_id = transform.Find("id").GetComponent<Text>();
        txt_totalnum = transform.Find("totalnum").GetComponent<Text>();
        txt_winnum = transform.Find("winnum").GetComponent<Text>();
        txt_id.text = "ID:" + id; txt_totalnum.text = "总场次:" + total;
        txt_winnum.text = "获胜场次:" + win;
    }
}
