using System.Collections;
using Photon.Pun;
using UnityEngine;

public class Health : MonoBehaviourPun
{
    public int health = 100;

    private IEnumerator Start()
    {
        yield return new WaitUntil(() => GeneralDataManager.ActiveScreen == GeneralDataManager.Screens.GamePlay);
        yield return new WaitUntil(() => GamePlayUi.Inst != null);
        yield return new WaitForSeconds(0.2f);
        GamePlayUi.Inst.photonView.RPC("SyncHealth", RpcTarget.All, photonView.Owner.ActorNumber, health);
    }

    [PunRPC]
    public void TakeDamage(int damage)
    {
        if (health <= 0) return;
        health -= damage;
        var actorNumber = photonView.Owner.ActorNumber;
        GamePlayUi.Inst.photonView.RPC("SyncHealth", RpcTarget.All, actorNumber, health);
        if (health > 0) return;
        GamePlayUi.Inst.photonView.RPC("OnPlayerDied", RpcTarget.All, actorNumber);
    }
}