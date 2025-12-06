using Commond;
using System;
using Unity.VisualScripting;
using UnityEngine;

public class Game2 : MonoBehaviour
{
    private GameObject gam_player1, gam_palyer2;private Transform tran_player1, tran_player2;
    public static Game2 Instance;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);return;
        }
        Instance = this;
    }
    //系统注册
    private Cameramanager cameramanger;
    private Playermanager playermanager;
    private Uimanager uimanager;
    private Clintmanager clintmangaer;
    private Playercontroller cur_controller;private Enemycontroller enemy_controller;
    //data
    private string data;private Result result;
    //player
    private int move_X,move_Y; private int ismove;
    //线程
    private enum Game_state
    {
        None,Start
    }
    private Game_state gamestate=Game_state.None;private float send_time=1;
    private bool getpos;private string str_pos;private bool canattack;private Vector3 attack_pos;
    // Start is called before the first frame update
    void Start()
    {
        Application.runInBackground = true;
        cameramanger = FindAnyObjectByType<Cameramanager>();
        playermanager = FindAnyObjectByType<Playermanager>();
        uimanager = FindAnyObjectByType<Uimanager>();
        clintmangaer = new Clintmanager();
        Requestmodel.Instance.getpos += Getpos;Requestmodel.Instance.attack += Getattack;
        //mode注册
        Requestmodel.Instance.gamestart += Gamestart;
        gam_player1 = Resources.Load<GameObject>("prefab/red");
        gam_palyer2 = Resources.Load<GameObject>("prefab/blue");
        tran_player1 = GameObject.Find("point1").transform;
        tran_player2 = GameObject.Find("point2").transform;
    }
    public void Getpos(Result re, string str)//敌人同步
    {
        getpos = true;
        str_pos = str;
    }
    public void Getattack(Result re,string str)
    {
        canattack = true;string[] op=str.Split(',');
        attack_pos = new Vector3(float.Parse(op[0]), float.Parse(op[1]), float.Parse(op[2]));
    }
    private void FixedUpdate()
    {
        if (getpos)
        {
            string[] op = str_pos.Split(',');
            bool ismove = int.Parse(op[0]) == 1;
            if (enemy_controller != null)
                enemy_controller.Set_pos(ismove, new Vector3(float.Parse(op[1]), 0, float.Parse(op[2])));
            getpos = false;
        }
        if (canattack)
        {
            if (enemy_controller != null)
            {
                enemy_controller.Attack(attack_pos);canattack = false;
            }
        }
    }
    private void Update()//player同步
    {
        Create_chara();
        if (cur_controller != null)
        {
            move_X = (int)Input.GetAxisRaw("Horizontal");move_Y = (int)Input.GetAxisRaw("Vertical");
            cur_controller.Set_state(move_X, move_Y);
            ismove = move_X != 0 || move_Y != 0 ? 1 : 0;
            if (Input.GetMouseButtonDown(0)) 
            { 
                Ray ray=Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                Physics.Raycast(ray,out hit);
                if (hit.collider != null)
                {
                    Vector3 point=new Vector3(hit.point .x,cur_controller.transform .position .y,hit.point .z);
                    Vector3 dir =(point - cur_controller.transform.position).normalized;
                    cur_controller.Attack(dir);
                    Game2.Instance.Sendinfo($"{dir.x},{dir.y},{dir.z}", Requestcode.Playermanager, Actioncode.Attack);
                }
            }
            if (send_time > 0)
            {
                send_time -= Time.deltaTime;
            }
            else
            {
                send_time =0.01f;
                Game2.Instance.Sendinfo(Clintmode.Instance.roomowner_name + ',' + Clintmode.Instance.username + ";" +
                    ismove.ToString()+',' + cur_controller.transform.position.x.ToString() + ',' +
                    cur_controller.transform.transform.position.z.ToString(),
                    Requestcode.Playermanager, Actioncode.Getpos);
            }
        }
    }

    public void Sendinfo(string v, Requestcode re, Actioncode act)
    {
        clintmangaer.Send(v, re, act);
    }

    private void Create_chara()
    {
        if (gamestate == Game_state.Start)
        {
            if (result == Result.Success)
            {
                string[] op = data.Split(",");
                if (int.Parse(op[0]) == 0)//主角,red
                {
                    GameObject gam = Instantiate(gam_player1);
                    gam.transform.position = tran_player1.position;
                    cur_controller = gam.AddComponent<Playercontroller>();
                    cur_controller.GetComponent<Playercontroller>().Initgam();
                    Cameramanager nm = Camera.main.AddComponent<Cameramanager>();
                    nm.Initgam(gam.transform);
                    GameObject gamm = Instantiate(gam_palyer2);
                    gamm.transform.position = tran_player2.position;
                    enemy_controller = gamm.AddComponent<Enemycontroller>();
                    enemy_controller.GetComponent<Enemycontroller>().Initgam();
                }
                else
                {
                    GameObject gam = Instantiate(gam_palyer2);
                    gam.transform.position = tran_player2.position;
                    cur_controller = gam.AddComponent<Playercontroller>();
                    cur_controller.GetComponent<Playercontroller>().Initgam();
                    Cameramanager nm = Camera.main.AddComponent<Cameramanager>();
                    nm.Initgam(gam.transform);
                    GameObject gamm = Instantiate(gam_player1);
                    gamm.transform.position = tran_player1.position;
                    enemy_controller = gamm.AddComponent <Enemycontroller>();
                    enemy_controller.GetComponent<Enemycontroller>().Initgam();
                }
                result = Result.None; gamestate = Game_state.None;
            }
        }
    }
    public void Gamestart(Result re,string str)
    {
        result = re;data = str;gamestate = Game_state.Start;
    }
}
