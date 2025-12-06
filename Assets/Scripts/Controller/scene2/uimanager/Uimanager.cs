using Commond;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
public class Uimanager : MonoBehaviour
{
    public enum UI_type
    {
        register,login,None,refreshroom,makeroom,joinroom, exitroom, pipei, back_owner, back_joiner,
        startchangetxt
    }
    //panal  img_main
    private GameObject panal_main;
    private InputField input_username, input_password;
    private Button btn_login, btn_register;
    //panal   img_select
    private GameObject panal_select;
    private GameObject gam_chara;private Text txt_id, txt_wincount, txt_totalcount;
    private GameObject gam_prefab_room;private Transform tran_Viewport;
    private List<Room_item> list_rooms;
    private Button btn_refresh, btn_makeroom;

    //panal_room
    private GameObject panal_room;private GameObject room1, room2;
    private Button btn_exit;private Button btn_startgam;
    //txt_num
    private Text txtnum;
    //txt  info
    private Text txt_info;private string str;UI_type ui_type = UI_type.None;private Result result;
    // Start is called before the first frame update
    void Start()
    {
        list_rooms = new List<Room_item>();
        txt_info=transform .Find ("panal_start/info").GetComponent<Text>();
        txt_info.enabled = false;
        //panal  img_main
        panal_main = transform.Find("panal_start/img_main").gameObject;
        input_username = panal_main.transform.Find("username/input_username").GetComponent<InputField>();
        input_password= panal_main.transform .Find ("possword/input_password").GetComponent<InputField>();
        btn_login= panal_main.transform .Find ("btn_login").GetComponent <Button>();
        btn_register= panal_main.transform .Find ("btn_register").GetComponent<Button>();
        btn_login.onClick.AddListener(Btn_login);btn_register.onClick.AddListener(Btn_register);
        //panal   img_select
        panal_select = transform.Find("panal_start/img_select").gameObject;
        gam_chara = panal_select.transform.Find("img_chara").gameObject;
        txt_id = gam_chara.transform.Find("id").GetComponent<Text>();
        txt_totalcount = gam_chara.transform.Find("totalnum").GetComponent<Text>();
        txt_wincount = gam_chara.transform.Find("winnum").GetComponent<Text>();
        gam_prefab_room = Resources.Load<GameObject>("prefab/room");
        tran_Viewport = panal_select.transform.Find("img_rooms/Viewport").transform;
        foreach (Room_item temp in tran_Viewport.GetComponentsInChildren<Room_item>())
        {
            list_rooms.Add(temp);
        }
        btn_refresh = panal_select.transform.Find("btn_refresh").GetComponent<Button>();
        btn_makeroom = panal_select.transform.Find("btn_makeroom").GetComponent<Button>();
        btn_refresh.onClick.AddListener(Btn_refreshrooom);
        btn_makeroom.onClick.AddListener(Btn_makeroom);
        panal_select.gameObject.SetActive(false);
        //panal_room
        panal_room = transform.Find("panal_start/img_room").gameObject;
        room1 = panal_room.transform.Find("img_chara1").gameObject;
        room2 = panal_room.transform.Find("img_chara2").gameObject;
        btn_exit = panal_room.transform.Find("btn_exitroom").GetComponent<Button>();
        btn_exit.onClick.AddListener(Btn_exitroom);
        btn_startgam= panal_room.transform.Find("btn_startgam").GetComponent<Button>();
        btn_startgam.onClick.AddListener(Btn_startgam);
        panal_room.SetActive(false);
        //txt_num
        txtnum = transform.Find("panal_start/txt_num").GetComponent<Text>();
        txtnum.GetComponent<Txt_change>().Initgam();
        txtnum.gameObject.SetActive(false );
        if (txtnum == null) Debug.Log("空");
        #region 注册request
        Requestmodel.Instance.register+=Register;
        Requestmodel.Instance.login+=Login;
        Requestmodel.Instance.refreshroom += Refreshroom;
        Requestmodel.Instance.makeroom += Makeroom;
        Requestmodel.Instance .joinroom += Joinroom;
        Requestmodel.Instance.pipei += Pipei;
        Requestmodel.Instance.exitroom+= Exitroom;
        Requestmodel.Instance.back_owner += Back_owner;
        Requestmodel.Instance.back_joiner += Back_joiner;
        Requestmodel.Instance.startchangetxt += Startchangetxt;
        #endregion
    }
    private void Btn_login()
    {
        string str = input_username.text +',' + input_password.text;
        Game2.Instance.Sendinfo(str,Requestcode.Uimanager,Actioncode.Login);
    }
    private void Btn_register()
    {
        string str = input_username.text + ',' + input_password.text;
        Game2.Instance.Sendinfo(str,Requestcode.Uimanager,Actioncode.Register);
    }
    private void Btn_refreshrooom()
    {
        Game2.Instance.Sendinfo("hfj", Requestcode.Uimanager, Actioncode.Refreshroom);
        Debug.Log("刷新");
    }
    private void Btn_makeroom()
    {
        string str=Clintmode.Instance.username + ','+Clintmode.Instance.totalnum.ToString()
            +','+ Clintmode.Instance.winnum.ToString();
        Game2.Instance.Sendinfo(str, Requestcode.Uimanager, Actioncode.Makeroom);
        panal_select.SetActive(false);
        panal_room.SetActive(true);
        room1.GetComponent<Join_room>().Initgam(Clintmode.Instance.username,
            Clintmode.Instance.totalnum.ToString(), Clintmode.Instance.winnum.ToString());
    }
    private void Btn_exitroom()
    {
        Game2.Instance.Sendinfo(Clintmode.Instance.roomowner_name, Requestcode.Uimanager, Actioncode.Exitroom);
    }
    private void Btn_startgam()
    {
        Game2.Instance.Sendinfo(Clintmode.Instance.roomowner_name, Requestcode.Uimanager, Actioncode.Changetxt);
    }
    #region request
    private void Register(Result result,string str)
    {
        this.str = str;ui_type = UI_type.register;this.result = result;
    }
    private void Login(Result result,string str)
    {
         ui_type=UI_type.login;this.result = result;
         this.str=str;
    }
    private void Refreshroom(Result re, string srt)
    {
        this.str = srt; ui_type = UI_type.refreshroom; this.result = re;
    }
    private void Makeroom(Result re, string srt)
    {
        this.str = srt;ui_type=UI_type.makeroom;this.result = re;
    }
    private void Joinroom(Result re,string str)
    {
        this.str = str;result = re;ui_type = UI_type.joinroom;
    }
    private void Pipei(Result re,string str)
    {
        this.str = str;result = re;ui_type = UI_type.pipei;
    }
    private void Exitroom(Result re,string str)
    {
        this.str = str;result = re;ui_type = UI_type.exitroom;
    }
    private void Back_owner(Result re,string str)
    {
        this.str = str;result = re;ui_type = UI_type.back_joiner;
    }
    private void Back_joiner(Result re,string str)
    {
        this.str = str;result = re;ui_type= UI_type.back_joiner;
    }
    private void Startchangetxt(Result re,string str)
    {
        this.str = str;result = re;ui_type = UI_type.startchangetxt;
    }
    #endregion
    #region  info
    private void Update()//抽出state检测
    {
        if (ui_type == UI_type.refreshroom)
        {
            Debug.Log("刷新");
        }
        if (ui_type !=UI_type.None&&str!="")
        {
            txt_info.enabled = true;
            txt_info.text = str;txt_info.color = new Color(1, 1, 1, 0);
            Sequence sequence = DOTween.Sequence();
            sequence.Append(txt_info.DOColor(new Color(1, 1, 1, 1), 0.5f));
            sequence.Append(txt_info.DOColor(new Color(1, 1, 1, 0), 0.5f));
            sequence.OnComplete(() => { txt_info.enabled = false; });
            if (ui_type == UI_type.register)
            {

            }
            else if (ui_type == UI_type.login)
            {
                if (result == Result.Success)
                {
                    string[] op = str.Split(',');
                    panal_main.SetActive(false); panal_select.SetActive(true);
                    txt_id.text = $"ID:{op[0]}";
                    txt_totalcount.text = $"总场次:{op[1]}";
                    txt_wincount.text = $"获胜场次:{op[2]}";
                    Clintmode.Instance.Initgam(op[0], int.Parse(op[1]), int.Parse(op[2]));
                }
            }
            else if(ui_type == UI_type.refreshroom)
            {
                Debug.Log("开始刷新");
                if (list_rooms.Count > 0)
                {
                    foreach (Room_item room in list_rooms)
                    {
                        Destroy(room.gameObject);
                    }
                    list_rooms.Clear();
                }
                if (result == Result.Success)
                {
                    string[] op = str.Split(";"); ui_type = UI_type.refreshroom;
                    if (op.Length > 0)
                    {
                        tran_Viewport.GetComponent<RectTransform>().sizeDelta = new Vector2(tran_Viewport.GetComponent<RectTransform>().sizeDelta.x,
                            op.Length * (gam_prefab_room.GetComponent<RectTransform>().sizeDelta.y +
                            tran_Viewport.GetComponent<VerticalLayoutGroup>().spacing
                            ));
                        foreach (string str in op)
                        {
                            GameObject temp = Instantiate(gam_prefab_room, tran_Viewport);
                            string[] kl = str.Split(",");
                            if(kl.Length>=3)
                            temp.GetComponent<Room_item>().Initgam(kl[0], kl[1], kl[2], kl[0]);
                        }
                    }
                }
            }
            else if (ui_type == UI_type.makeroom)
            {
                if(result== Result.Success)
                {
                    Clintmode.Instance.roomowner_name = Clintmode.Instance.username;
                }
            }
            else if (ui_type == UI_type.joinroom)
            {
                if (result == Result.Success)
                {
                    panal_select.SetActive(false); panal_room.SetActive(true);
                    string[] op = str.Split(";");
                    string[] chara1 = op[0].Split(","); string[] chara2 = op[1].Split(",");
                    room1.GetComponent<Join_room>().Initgam(chara1[0], chara1[1], chara1[2]);
                    room2.GetComponent<Join_room>().Initgam(chara2[0], chara2[1], chara2[2]);
                    Clintmode.Instance.roomowner_name = chara1[0];
                }
            }
            else if (ui_type == UI_type.pipei)
            {
                string[] op=str.Split(';');
                string[] chara2 = op[1].Split(",");
                room2.GetComponent<Join_room>().Initgam(chara2[0], chara2[1], chara2[2]);
            }
            else if (ui_type == UI_type.exitroom)
            {
                panal_room.SetActive(false);panal_select.SetActive(true);
            }
            else if (ui_type == UI_type.back_owner)//成员接收到
            {
                panal_room.SetActive(false);panal_select.SetActive(true);
            }
            else if (ui_type == UI_type.back_joiner)//房主接收到
            {
                room2.GetComponent<Join_room>().Initgam("???", "??", "?");
            }
            else if (ui_type == UI_type.startchangetxt)
            {
                if (result == Result.Success)
                {
                    panal_room.gameObject.SetActive(false); txtnum.gameObject.SetActive(true);
                }
            }
            ui_type = UI_type.None;result= Result.None;
        }
    }
    #endregion
}
