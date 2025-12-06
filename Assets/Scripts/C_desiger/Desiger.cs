using System;
using UnityEngine;

namespace C_desiger
{
    public class Desiger
    {

    }
    #region 单例基类
    public class Singtanal<T> where T:Singtanal<T>,new()
    {
        private static T instance;
        public static T Instance
        {
            get { if (instance == null) { instance = new T(); }return instance; }
        }
    }
    #endregion
    #region 工具基类
    public class Tool : MonoBehaviour
    {
        public static void Tool_debug(string str)
        {
            Debug.Log(str);
        }
    }
    #endregion
    #region 事件基类
    public struct Event_T<T>
    {
        public event Action<T> action;
        public void Remove_action(Action<T> op)
        {
            action -= op;
        }
        public void Add_action(Action<T> op)
        {
            action += op;
        }
        public void Trigger_action(T op)
        {
            action?.Invoke(op);
        }
    }
    public struct Event_
    {
        public event Action action;
        public void Remove_action(Action op)
        {
            action -= op;
        }
        public void Add_action(Action op)
        {
            action += op;
        }
        public void Trigger_action()
        {
            action?.Invoke();
        }
    }
    #endregion
    #region Modle基类
    public class Commond_T<T>
    {
        private T data;
        public Event_T<T> action;
        public Commond_T()
        {
            action=new Event_T<T>();
        }
        public T Get_data{
            get { return data; }
            set { data = value;action.Trigger_action(data); }
        }
    }
    public class Commond_<T>
    {
        private T data;
        public Event_ action;
        public Commond_()
        {
            action = new Event_();
        }
        public T Get_data
        {
            get { return data; }
            set { data = value; action.Trigger_action(); }
        }
    }

    #endregion
    #region Commond基类
    public interface ICommond
    {
        public void Excute();
    }
    #endregion
}
