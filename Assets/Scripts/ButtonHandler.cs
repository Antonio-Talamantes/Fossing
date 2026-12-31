using Fossing.Combat;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ButtonHandler : MonoBehaviour
{
    public Button button;
    public Button button2;

    public Text bSpin;
    public Text wave;
    public Text heal;
    public Text run;

    public int total;
    public int eHp;
    public int hold;
    public int eAtk;
    public int ww;
    public int health;
    public int nextFight = BattleRules.NextFightStep;

    public ParticleSystem water;
    public ParticleSystem p;
    public ParticleSystem lavaBall;
    public ParticleSystem earthQ;
    public ParticleSystem grass;
    public ParticleSystem bspin;

    private PlayerController pController;
    private ButtonManager buttonManager;
    private TpBattle tp;

    public bool yourTurn = true;
    public bool isNotShowing1;
    public bool ran;
    public bool changeSize;
    public bool ded;
    private bool press = true;

    public void Start()
    {
        total = BattleRules.FirstEnemyHealth;
        eHp = total;
        ran = false;

        pController = GameObject.FindObjectOfType<PlayerController>();
        buttonManager = GameObject.FindObjectOfType<ButtonManager>();
        tp = GameObject.FindObjectOfType<TpBattle>();

        if (bSpin == null) bSpin = FindLabel("BallSpin");
        if (wave == null) wave = FindLabel("Wave");
        if (heal == null) heal = FindLabel("Heal");
        if (run == null) run = FindLabel("Run");
    }

    private static Text FindLabel(string objectName)
    {
        GameObject label = GameObject.Find(objectName);
        return label == null ? null : label.GetComponent<Text>();
    }

    public void Update()
    {
        if (pController == null)
        {
            HideBattleControls();
            return;
        }

        ded = pController.die;
        isNotShowing1 = pController.onOverWorld;
        show();
    }

    public void show()
    {
        if (isNotShowing1 || tp == null || buttonManager == null)
        {
            HideBattleControls();
            changeSize = false;
            return;
        }

        if (eHp > 0 && !changeSize && press && !tp.op)
        {
            buttonManager.AppearButton();
            changeSize = true;
        }
        else if (eHp <= 0 && changeSize && press && !tp.op)
        {
            buttonManager.HideButton();
            if (button2 != null) button2.transform.localScale = new Vector3(4, 4, 4);
            changeSize = false;
        }
        else if (ded)
        {
            press = false;
            HideBattleControls();
        }

        if (tp.op) HideBattleControls();
    }

    private void HideBattleControls()
    {
        if (buttonManager != null) buttonManager.HideButton();
        if (button2 != null) button2.transform.localScale = Vector3.zero;
    }

    public void Button1()
    {
        if (!TryBeginMove()) return;

        PlayEffect(bspin);
        DamageEnemy(BattleRules.BallSpinDamage);
        EndPlayerMove();
    }

    public void Button2()
    {
        if (!TryBeginMove()) return;

        PlayEffect(water);
        ww = Random.Range(0, BattleRules.WaveDamageExclusive);
        DamageEnemy(ww);
        EndPlayerMove();
    }

    public void Button3()
    {
        if (!TryBeginMove()) return;

        PlayEffect(p);
        health = Random.Range(BattleRules.MinimumHeal, BattleRules.HealExclusive);
        pController.playerHp += health;
        EndPlayerMove();
    }

    public void Button4()
    {
        if (yourTurn && pController != null) ran = true;
    }

    public void Button5()
    {
        nextFight -= BattleRules.NextFightStep;
        yourTurn = true;
        ShowMoveLabels();
    }

    private bool TryBeginMove()
    {
        if (!yourTurn || pController == null) return false;
        yourTurn = false;
        return true;
    }

    private static void PlayEffect(ParticleSystem effect)
    {
        if (effect != null) effect.Play();
    }

    private void DamageEnemy(int damage)
    {
        total = BattleRules.HealthAfterDamage(total, damage);
        eHp = total;
    }

    private void EndPlayerMove()
    {
        StartCoroutine(EnemyFire());
        if (bSpin != null) bSpin.text = "It's";
        if (wave != null) wave.text = "The";
        if (heal != null) heal.text = "opponent";
        if (run != null) run.text = "turn";
    }

    private void ShowMoveLabels()
    {
        if (bSpin != null) bSpin.text = "Ball Spin";
        if (wave != null) wave.text = "Water Wave";
        if (heal != null) heal.text = "Heal";
        if (run != null) run.text = "Run";
    }

    private IEnumerator EnemyFire()
    {
        if (!BattleRules.CanCounter(eHp)) yield break;

        // Roll before the delay so the order of random draws stays consistent.
        eAtk = Random.Range(0, BattleRules.CounterDamageExclusive);
        yield return new WaitForSeconds(2);

        if (pController == null) yield break;
        pController.playerHp = BattleRules.HealthAfterDamage(pController.playerHp, eAtk);
        yourTurn = true;
        PlayEffect(lavaBall);
        PlayEffect(earthQ);
        PlayEffect(grass);
        ShowMoveLabels();
    }
}
