using C_desiger;
public class Clintmode:Singtanal<Clintmode>
{
    public string username;public int totalnum, winnum;
    public string roomowner_name;
    public void Initgam(string user,int to,int win)
    {
        username = user;totalnum = to;winnum = win;
    }
}
