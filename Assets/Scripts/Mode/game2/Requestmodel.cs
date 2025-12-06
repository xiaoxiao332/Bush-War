using C_desiger;
using Commond;
using System;
public class Requestmodel : Singtanal<Requestmodel>
{
    public Action<Result, string> login, register, makeroom, joinroom, refreshroom, exitroom, pipei,
        back_owner, back_joiner, changetxt, getpos, gamestart, startchangetxt, attack;
    public void Login(Result re, string str)
    {
        login?.Invoke(re, str);
    }
    public void Register(Result re, string str)
    {
        register?.Invoke(re, str);
    }
    public void Makeroom(Result re, string str)
    {
        makeroom?.Invoke(re, str);
    }
    public void Joinroom(Result re, string str)
    {
        joinroom?.Invoke(re, str);
    }
    public void Refreshroom(Result re, string str)
    {
        refreshroom?.Invoke(re, str);
    }
    public void Exitroom(Result re, string str)
    {
        exitroom?.Invoke(re, str);
    }
    public void Pipei(Result re, string str)
    {
        pipei?.Invoke(re, str);
    }
    public void Back_owner(Result re, string str)
    {
        back_owner?.Invoke(re, str);
    }
    public void Back_joiner(Result re, string str)
    {
        back_joiner?.Invoke(re, str);
    }
    public void Gamestart(Result re,string str)
    { 
        gamestart?.Invoke(re, str);
    }
    public void Getpos(Result re, string str)
    {
        getpos?.Invoke(re, str);
    }
    public void Startchangetxt(Result re,string str)
    {
        startchangetxt?.Invoke(re, str);
    }
    public void Changetxt(Result re,string str)
    {
        changetxt?.Invoke(re, str);
    }
    public void Attack(Result re,string str)
    {
        attack?.Invoke(re, str);
    }
}
