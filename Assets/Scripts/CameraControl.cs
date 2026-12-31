using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public GameObject player;
    public GameObject battleCam1;
    private Vector3 offsetOverWorld = new Vector3(0, 5, -4);
    private Vector3 offsetBattle = new Vector3(0, 25, 0);
    private PlayerController playerController;

    public bool backVeiw;

    public float speed = 1;
    public float battleRotation = 10;

    void Start()
    {
        if (player != null)
            transform.position = player.transform.position + offsetOverWorld;
        playerController = GameObject.FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        if (playerController == null || player == null) return;

        backVeiw = playerController.onOverWorld;
        if (backVeiw)
        {
            Transform target = player.transform;
            transform.rotation = target.rotation;
            Quaternion orbit = Quaternion.Euler(-30, target.eulerAngles.y, 0);
            transform.position = target.position + orbit * offsetOverWorld;
        }
        else if (battleCam1 != null)
        {
            Transform battleCamera = battleCam1.transform;
            battleCamera.position = player.transform.position + offsetBattle;
            battleCamera.Rotate(Vector3.forward, battleRotation * Time.fixedDeltaTime);
        }
    }
}
