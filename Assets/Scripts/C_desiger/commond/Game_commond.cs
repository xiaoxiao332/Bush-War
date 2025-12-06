using C_desiger;
using UnityEngine;

public class Game_commond:Singtanal<Game_commond>
{
   public struct Create_arrow
    {
        public GameObject Createarrow(GameObject gam,Vector3 dir)
        {
            GameObject temp=Object.Instantiate(gam);
            temp.transform.LookAt(new Vector3(dir.x, gam.transform.position.y, dir.z));
            temp.GetComponent<Arrow>().Initgam(dir);
            return temp;
        }
    }
    public Create_arrow createarrow=new Create_arrow();
}
