using C_desiger;
using Commond;
using System;
using System.Text;
public class Msg
{
    public string ip = "192.168.1.2"; public int port = 88;
    public byte[] bytes = new byte[1024];
    public int cur_index;
    public int Get_size()
    {
        return bytes.Length - cur_index;
    }
    public void Handle_str(int amount, Action<Actioncode, string,Result> op)
    {
        cur_index += amount;
        while (true)
        {
            if (cur_index <= 4)
            {
                break;
            }
            int count = BitConverter.ToInt32(bytes, 0);
            if (count >= cur_index - 4)
            {
                Actioncode act = (Actioncode)BitConverter.ToInt32(bytes, 4);
                Result result=(Result)BitConverter.ToInt32(bytes, 8);
                string str = Encoding.UTF8.GetString(bytes, 12, count);
                op.Invoke(act, str,result);
                Array.Copy(bytes, count + 4, bytes, 0, cur_index - 4 - count);
                cur_index -= (4 + count);
            }
            else
            {
                break;
            }
        }
    }
}
