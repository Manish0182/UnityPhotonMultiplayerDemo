using UnityEngine;
using Photon.Pun;

public class PlayerController : MonoBehaviourPun
{
    public float speed = 5f;
    public Renderer playerRenderer;

    private void Start()
    {
        playerRenderer.material = Resources.Load<Material>(photonView.IsMine ? "PlayerMat" : "EnemyMat");
    }

    private void Update()
    {
        if (GeneralDataManager.ActivePopUpObj || !photonView.IsMine) return;

        float h = 0;
        float v = 0;

#if UNITY_EDITOR || UNITY_STANDALONE
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");
#else
        h = GamePlayUi.Inst.joystick.Horizontal;
        v = GamePlayUi.Inst.joystick.Vertical;
#endif

        transform.Translate(new Vector3(h, 0, v) * (speed * Time.deltaTime));

        var pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -6f, 6f);
        pos.z = Mathf.Clamp(pos.z, -1.5f, 26f);
        transform.position = pos;
    }
}