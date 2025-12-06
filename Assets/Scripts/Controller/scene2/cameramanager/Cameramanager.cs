using UnityEngine;
using DG.Tweening;
public class Cameramanager : MonoBehaviour
{
    private Transform tran_reach;private Vector3 dis;private float lerp;
    private Vector3 rota;private bool canfollow;
    public void Initgam(Transform tran)
    {
        tran_reach = tran;dis = new Vector3(0.8f,17,-15);lerp = 0.7f;
        rota = new Vector3(41, -0.6f, 0);
        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOMove(tran_reach.position + dis,1)).SetEase(Ease.OutSine);
        sequence.Join(transform.DORotate(rota, 1));
        sequence.OnComplete(() => { canfollow = true; });
    }
   
    // Update is called once per frame
    void Update()
    {
        if (canfollow)
        {
            if(Vector3.Distance(transform .position ,tran_reach.position )>1)
            transform.position = Vector3.Lerp(transform.position, dis + tran_reach.position, lerp*Time.deltaTime);
        }
    }
}
