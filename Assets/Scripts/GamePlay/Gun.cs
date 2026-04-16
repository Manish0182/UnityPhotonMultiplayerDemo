using UnityEngine;
using Photon.Pun;

public class Gun : MonoBehaviourPun
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 10f;

    private void Start()
    {
        var posY = Launcher.MyDeviceId == 1
            ? photonView.IsMine ? 1 : -1
            : photonView.IsMine
                ? -1
                : 1;
        firePoint.localPosition = new Vector3(0, 0, posY);
    }

    private void Update()
    {
        if (GeneralDataManager.ActivePopUpObj || !photonView.IsMine) return;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
#else
        if (Input.touchCount <= 0) return;
        var touch = Input.GetTouch(0);
        if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(touch.fingerId)) return;
        if (touch.phase == TouchPhase.Began)
        {
            Shoot();
        }
#endif
    }

    private void Shoot()
    {
        photonView.RPC(nameof(ShootRPC), RpcTarget.All);
    }

    [PunRPC]
    private void ShootRPC()
    {
        var bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        var b = bullet.GetComponent<Bullet>();
        b.OwnerViewID = photonView.ViewID;
        var multiplier = Launcher.MyDeviceId == 1
            ? photonView.IsMine ? 1 : -1
            : photonView.IsMine
                ? -1
                : 1;
        b.HasHit = !photonView.IsMine;
        bullet.GetComponent<Rigidbody>().linearVelocity = firePoint.forward * bulletSpeed * (multiplier);
        Destroy(bullet, 3f);
    }
}