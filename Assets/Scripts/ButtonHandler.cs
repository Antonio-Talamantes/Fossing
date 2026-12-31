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
    public int nextFight = 50;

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
        total = 10;
        eHp = total;
        ran = false;

        pController = GameObject.FindObjectOfType<PlayerController>();
        buttonManager = GameObject.FindObjectOfType<ButtonManager>();
        tp = GameObject.FindObjectOfType<TpBattle>();

        bSpin = GameObject.Find("BallSpin").GetComponent<Text>();
        wave = GameObject.Find("Wave").GetComponent<Text>();
        heal = GameObject.Find("Heal").GetComponent<Text>();
        run = GameObject.Find("Run").GetComponent<Text>();
    }

    public void Update()
    {
        ded = pController.die;
        isNotShowing1 = pController.onOverWorld;
        show();
    }

    public void show()
    {
        if (isNotShowing1)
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
            button2.transform.localScale = new Vector3(4, 4, 4);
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
        buttonManager.HideButton();
        button2.transform.localScale = Vector3.zero;
    }

    public void Button1()
    {
        if (!TryBeginMove()) return;

        PlayEffect(bspin);
        DamageEnemy(2);
        EndPlayerMove();
    }

    public void Button2()
    {
        if (!TryBeginMove()) return;

        PlayEffect(water);
        ww = Random.Range(0, 5);
        DamageEnemy(ww);
        EndPlayerMove();
    }

    public void Button3()
    {
        if (!TryBeginMove()) return;

        PlayEffect(p);
        health = Random.Range(1, 5);
        pController.playerHp += health;
        EndPlayerMove();
    }

    public void Button4()
    {
        if (yourTurn) ran = true;
    }

    public void Button5()
    {
        nextFight -= 50;
        yourTurn = true;
        ShowMoveLabels();
    }

    private bool TryBeginMove()
    {
        if (!yourTurn) return false;
        yourTurn = false;
        return true;
    }

    private static void PlayEffect(ParticleSystem effect)
    {
        if (effect != null) effect.Play();
    }

    private void DamageEnemy(int damage)
    {
        total -= damage;
        eHp = total;
    }

    private void EndPlayerMove()
    {
        StartCoroutine(EnemyFire());
        bSpin.text = "It's";
        wave.text = "The";
        heal.text = "opponent";
        run.text = "turn";
    }

    private void ShowMoveLabels()
    {
        bSpin.text = "Ball Spin";
        wave.text = "Water Wave";
        heal.text = "Heal";
        run.text = "Run";
    }

    private IEnumerator EnemyFire()
    {
        if (eHp <= 0) yield break;

        // Roll before the delay so the order of random draws stays consistent.
        eAtk = Random.Range(0, 6);
        yield return new WaitForSeconds(2);

        pController.playerHp -= eAtk;
        yourTurn = true;
        PlayEffect(lavaBall);
        PlayEffect(earthQ);
        PlayEffect(grass);
        ShowMoveLabels();
    }
}
