using Fossing.Combat;
using UnityEngine;

public class TpBattle : MonoBehaviour
{
    public int enemyhp;

    public GameObject player;
    public GameObject enemy1;
    public GameObject enemy2;
    public GameObject enemy3;
    public GameObject battleplane1;
    public GameObject battleplane2;
    public GameObject battleplane3;
    public GameObject overworld1;

    public ButtonHandler bHandler;
    public PlayerController playerC;

    public bool enemyDefeated;
    public bool lavaEnemy;
    public bool stoneEnemy;
    public bool grassEnemy;
    public bool op = false;

    public ParticleSystem boom1;
    public ParticleSystem boom2;
    public ParticleSystem boom3;

    void Start()
    {
        if (bHandler == null) bHandler = GameObject.FindObjectOfType<ButtonHandler>();
        if (playerC == null) playerC = GameObject.FindObjectOfType<PlayerController>();
        enemyDefeated = false;
        lavaEnemy = false;
        stoneEnemy = false;
        grassEnemy = false;
    }

    void Update()
    {
        if (bHandler == null || playerC == null || player == null) return;

        enemyhp = bHandler.eHp;
        if (bHandler.nextFight == 0) enemyDefeated = true;

        if (enemyDefeated) ResolveVictory();
        if (bHandler.ran) ResolveEscape();
    }

    void OnCollisionEnter(Collision collision)
    {
        switch (collision.gameObject.tag)
        {
            case "enemy1": MoveToBattle(battleplane1, enemy1); break;
            case "enemy2": MoveToBattle(battleplane2, enemy2); break;
            case "enemy3": MoveToBattle(battleplane3, enemy3); break;
            case "battlePlane1": lavaEnemy = true; break;
            case "battlePlane2": stoneEnemy = true; break;
            case "battlePlane3": grassEnemy = true; break;
        }
    }

    private void MoveToBattle(GameObject plane, GameObject enemy)
    {
        if (player == null || plane == null || enemy == null)
        {
            Debug.LogError("Battle placement needs a player, battle plane and enemy.", this);
            return;
        }

        Vector3 position = plane.transform.position + new Vector3(0, 0.5f, 0);
        player.transform.position = position;
        enemy.transform.position = position + new Vector3(0, 0.5f, 10);
    }

    private void ResolveVictory()
    {
        if (lavaEnemy)
        {
            if (enemy1 != null) enemy1.SetActive(false);
            PrepareNextFight(nextHealth: BattleRules.SecondEnemyHealth, xBound: 17, zBound: 10);
            bHandler.yourTurn = true;
            lavaEnemy = false;
        }
        else if (stoneEnemy)
        {
            if (enemy2 != null) enemy2.SetActive(false);
            PrepareNextFight(nextHealth: BattleRules.FinalEnemyHealth, xBound: 21, zBound: 14);
            stoneEnemy = false;
        }
        else if (grassEnemy)
        {
            if (enemy3 != null) enemy3.SetActive(false);
            op = true;
        }
    }

    private void PrepareNextFight(int nextHealth, float xBound, float zBound)
    {
        enemyDefeated = false;
        player.transform.position = playerC.startPos;
        bHandler.total = nextHealth;
        playerC.gZBound = zBound;
        playerC.gXBound = xBound;
        playerC.playerHp = BattleRules.StartingHealth;
        bHandler.nextFight = BattleRules.NextFightStep;
    }

    private void ResolveEscape()
    {
        if (lavaEnemy)
            ReturnToOverworld(enemy1, new Vector3(-5, 2, 5), baseHealth: BattleRules.FirstEnemyHealth, bonusExclusive: 3);
        else if (stoneEnemy)
            ReturnToOverworld(enemy2, new Vector3(0, 1, 5), baseHealth: BattleRules.SecondEnemyHealth, bonusExclusive: 3);
        else if (grassEnemy)
            ReturnToOverworld(enemy3, new Vector3(5, 1, 5), baseHealth: BattleRules.FinalEnemyHealth, bonusExclusive: 2);
    }

    private void ReturnToOverworld(GameObject enemy, Vector3 offset, int baseHealth, int bonusExclusive)
    {
        if (overworld1 == null || enemy == null)
        {
            // Consume this request once without partially resetting the encounter.
            bHandler.ran = false;
            Debug.LogError("Escape needs an overworld anchor and the active enemy.", this);
            return;
        }

        enemy.transform.position = overworld1.transform.position + offset;
        player.transform.position = playerC.startPos;
        bHandler.ran = false;
        playerC.playerHp = BattleRules.StartingHealth;
        bHandler.total = baseHealth + Random.Range(0, bonusExclusive);
    }
}
