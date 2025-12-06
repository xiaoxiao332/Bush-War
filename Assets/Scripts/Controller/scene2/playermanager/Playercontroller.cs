using UnityEngine;

public class Playercontroller : MonoBehaviour
{
    private bool cancontroller;private Animator animator;
    private float moveX, moveZ;private bool canfire;private Vector3 attack_dir;
    private GameObject gam_arrow;
    public void Initgam()
    {
        cancontroller = true;
        animator = GetComponent<Animator>();
        gam_arrow = Resources.Load<GameObject>("prefab/gam_arrow");
    }
    public void Set_state(float x,float z)
    {
        moveX = x;moveZ = z;
    }
    public void Attack(Vector3 dir)
    {
        canfire = true;attack_dir = dir;
    }
    void FixedUpdate()
    {
        if (cancontroller)
        {
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
            {
                if (moveX != 0 || moveZ != 0)
                {
                    transform.Translate(new Vector3(moveX, 0, moveZ) * Time.deltaTime, Space.World);
                    transform.rotation = Quaternion.LookRotation(new Vector3(moveX, 0, moveZ));
                    animator.SetBool("Ismove", true);
                }else
                {
                    animator.SetBool("Ismove", false);
                }
                if (canfire)
                {
                    canfire = false;
                    Game_commond.Instance.createarrow.Createarrow(gam_arrow, attack_dir);
                }
            }
        }
    }
}
