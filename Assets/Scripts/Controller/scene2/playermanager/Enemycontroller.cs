using UnityEngine;
public class Enemycontroller : MonoBehaviour
{
    private Animator animator;private GameObject gam_arrow;
    public void Initgam()
    {
        animator = GetComponent<Animator>();gam_arrow = Resources.Load<GameObject>("prefab/gam_arrow");
    }
    public void Set_pos(bool ismove,Vector3 pos)
    {
        animator.SetBool("Ismove", ismove);
        if (Vector3.Distance(transform .position, pos) > 1)
        {
            Vector3 dir = (pos - transform.position).normalized;
            transform.Translate(dir * Time.deltaTime*10, Space.World);
            transform.rotation = Quaternion.LookRotation(new Vector3(dir.x, 0, dir.z));
        }
    }
    public void Attack(Vector3 dir)
    {
        Game_commond.Instance.createarrow.Createarrow(gam_arrow, dir);
    }
}
