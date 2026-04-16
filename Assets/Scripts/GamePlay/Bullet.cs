using UnityEngine;
using Photon.Pun;

public class Bullet : MonoBehaviour
{
    internal int OwnerViewID;
    internal bool HasHit;

    private void OnCollisionEnter(Collision col)
    {
        if (HasHit)
        {
            Destroy(gameObject);
            return;
        }

        HasHit = true;

        var target = col.gameObject.GetComponent<PhotonView>();

        if (target != null && target.ViewID != OwnerViewID)
        {
            target.RPC("TakeDamage", RpcTarget.All, 20);
        }

        Destroy(gameObject);
    }
}