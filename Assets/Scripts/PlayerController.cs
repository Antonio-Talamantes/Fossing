using Fossing.Combat;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private const float Speed = 20.0f;
    private const float RotationSpeed = 5;
    public int playerHp;

    public float gZBound = 6;
    public float gXBound = 13;

    public bool onOverWorld;
    public bool die = false;
    public bool boomPlay = false;

    public GameObject me;
    public GameObject smoke;

    public UnityEngine.Camera camera1;
    public UnityEngine.Camera camera2;

    public Vector3 startPos;

    public ParticleSystem boom;

    public ButtonHandler bHandler;

    private bool defeatStarted;

    void Start()
    {
        playerHp = BattleRules.StartingHealth;
        startPos = transform.position;
        if (smoke != null) smoke.SetActive(false);
    }

    void Update()
    {
        if (playerHp <= 0 && !defeatStarted)
        {
            defeatStarted = true;
            die = true;
            StartCoroutine(PlayDefeat());
        }

        if (!onOverWorld) return;

        MovePlayer();
        ConstrainPlayerPosition();
    }

    private void MovePlayer()
    {
        float turn = Input.GetAxis("Horizontal");
        float forward = Input.GetAxis("Vertical");
        transform.Rotate(Vector3.up * RotationSpeed * turn);
        transform.Translate(Vector3.forward * Time.deltaTime * Speed * forward);
    }

    private void OnCollisionEnter(Collision land)
    {
        onOverWorld = land.gameObject.tag == "overworld";
        if (camera1 != null) camera1.enabled = onOverWorld;
        if (camera2 != null) camera2.enabled = !onOverWorld;
    }

    private void ConstrainPlayerPosition()
    {
        Vector3 position = transform.position;
        float x = Mathf.Clamp(position.x, -gXBound, gXBound);
        float z = Mathf.Clamp(position.z, -gZBound, gZBound);
        if (x != position.x || z != position.z)
            transform.position = new Vector3(x, position.y, z);
    }

    private IEnumerator PlayDefeat()
    {
        yield return new WaitForSeconds(1);
        if (boom != null) boom.Play();
        if (me != null) Destroy(me);
    }
}
