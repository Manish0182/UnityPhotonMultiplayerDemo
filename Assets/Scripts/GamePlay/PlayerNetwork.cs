using UnityEngine;
using Photon.Pun;

public class PlayerNetwork : MonoBehaviourPun, IPunObservable
{
    private Vector3 _networkPosition;
    private Quaternion _networkRotation;

    private void Update()
    {
        if (photonView.IsMine) return;
        transform.position = Vector3.Lerp(transform.position, _networkPosition, Time.deltaTime * 10);
        transform.rotation = Quaternion.Lerp(transform.rotation, _networkRotation, Time.deltaTime * 10);
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(transform.position);
            stream.SendNext(transform.rotation);
            return;
        }

        _networkPosition = (Vector3)stream.ReceiveNext();
        _networkRotation = (Quaternion)stream.ReceiveNext();
    }
}