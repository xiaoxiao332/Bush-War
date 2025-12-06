using UnityEngine;
public class Arrow : MonoBehaviour
{
    private Rigidbody rig;private ParticleSystem particl;
    public void Initgam(Vector3 dir)
    {
        rig = GetComponent<Rigidbody>();
        particl = transform.Find("expol").GetComponent<ParticleSystem>();
        particl.Stop();
        rig.velocity = new Vector3(dir.x, 0, dir.z)*8;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other != null)
        {
            particl.Play();
            Destroy(gameObject);
        }
    }
}
