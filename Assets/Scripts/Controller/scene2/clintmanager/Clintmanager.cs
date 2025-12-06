using Commond;
using System;
using C_desiger;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Reflection;
using System.Diagnostics;
public class Clintmanager
{
    private Socket clintsocket;private Msg msg;
    public Socket GetSocket()
    {
        return clintsocket;
    }
    public Clintmanager()
    {
        msg = new Msg();
        clintsocket=new Socket(AddressFamily.InterNetwork,SocketType.Stream, ProtocolType.Tcp);
        IPAddress address = IPAddress.Parse(msg.ip);
        Tool.Tool_debug(msg.ip + ":" + msg.port);
        IPEndPoint point = new IPEndPoint(address, msg.port);
        clintsocket.Connect(point);
        clintsocket.BeginReceive(msg.bytes,msg.cur_index,msg.Get_size(),SocketFlags.None, Asyncreceive,null);
    }

    private void Asyncreceive(IAsyncResult ar)
    {
        if(clintsocket==null||clintsocket.Connected==false ) return;
       int count=clintsocket.EndReceive(ar);
        msg.Handle_str(count, Handlestr);
        clintsocket.BeginReceive(msg.bytes, msg.cur_index, msg.Get_size(), SocketFlags.None, Asyncreceive, null);
    }

    private void Handlestr(Actioncode actioncode, string data,Result result)
    {
        //Tool.Tool_debug(actioncode.ToString() + ";" + result.ToString());
        string str= Enum.GetName(typeof(Actioncode), actioncode);
        MethodInfo method=Requestmodel.Instance.GetType().GetMethod(str);
        object[] obj = new object[] {result,data };
        object kl=method.Invoke(Requestmodel.Instance,obj);
        if(kl==null|string.IsNullOrEmpty(kl as string))
        {
            return;
        }
        else
        {
            //处理客户端
        }
    }
    public void Send(string str,Requestcode re,Actioncode act)
    {
        byte[] temp = Encoding.UTF8.GetBytes(str); 
        byte[] kl = BitConverter.GetBytes((int)re);
        byte[] nm=BitConverter.GetBytes((int)act);
        int count = temp.Length + kl.Length + nm.Length;
        byte[] co = BitConverter.GetBytes(count);
        clintsocket.Send(co.Concat(kl).ToArray<byte>().
            Concat(nm).ToArray<byte>().Concat(temp).ToArray<byte>());
    }
}
