using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossEnemy : EnemyBase
{
    public enum BossState { Patrol, Chase, Search, Phase2Cutscene, Dead }

    [Header("Patrol")]
    [SerializeField] private float patrolDist = 4f;
    [SerializeField] private float arriveTol = 0.2f;

    [Header("Combat")]
    [SerializeField] private float detectRange = 15f;
    [SerializeField] private float attackRange = 14f;
    [SerializeField] private float turnMargin = 0.6f;
    [SerializeField] private float cdPhase1 = 1.6f;
    [SerializeField] private float cdPhase2 = 0.9f;
    [SerializeField] private float recoverTime = 0.45f;
    [SerializeField] private bool stopOnTouch = true;

    [Header("Needle Attack (Phase 2)")]
    [SerializeField] private bool needlePhase2 = true;
    [SerializeField] private Transform hitPoint;
    [SerializeField] private float hitDistX = 0.6f;
    [SerializeField] private float hitRadius = 0.65f;
    [SerializeField] private LayerMask playerMask;
    [SerializeField] private int needleDmg = 1;
    [SerializeField] private string atkTrigger = "attack";
    [SerializeField] private AudioSource sfxSrc;
    [SerializeField] private AudioClip needleClip;

    [Header("Hiding")]
    [SerializeField] private float searchTime = 3f;
    [SerializeField] private float searchSpd = 1.6f;

    [Header("Phases & UI")]
    [SerializeField] private int hp1 = 2;
    [SerializeField] private int hp2 = 6;
    [SerializeField] private float spd2 = 2.8f;
    [SerializeField] private VidaBossUI bossUi;

    [Header("Phase 2 Cutscene")]
    [SerializeField] private bool backStepFirst = false;
    [SerializeField] private float backStepTime = 0.5f;
    [SerializeField] private float backStepSpd = 1.8f;
    [SerializeField] private string deathState = "Dead";
    [SerializeField] private string deathTrigger = "";
    [SerializeField] private float deathSpd = 0.55f;
    [SerializeField] private float deathFallback = 1.2f;
    [SerializeField] private float waitToRev = 3f;
    [SerializeField] private string revTrigger = "morteInvertida";
    [SerializeField] private string revState = "";
    [SerializeField] private float revFallback = 1f;
    [SerializeField] private float waitToFx = 2f;
    [SerializeField] private float fxTime = 1.5f;
    [SerializeField] private float afterFxWait = 1f;
    [SerializeField] private string fxTrigger = "effect";
    [SerializeField] private string phase2Bool = "segundaFase";
    [SerializeField] private string endTrigger = "dead";

    [Header("Camera & Player Lock")]
    [SerializeField] private bool zoomCutscene = true;
    [SerializeField] private Transform zoomTarget;
    [SerializeField] private float zoomSize = 3f;
    [SerializeField] private float zoomSpd = 8f;
    [SerializeField] private float camSpd = 8f;
    [SerializeField] private Vector2 camOff = new Vector2(0f, 0.3f);
    [SerializeField] private bool pushPlayerBack = true;
    [SerializeField] private float pushTime = 0.75f;
    [SerializeField] private float pushSpd = 4f;
    [SerializeField] private string walkParam = "isWalking";
    [SerializeField] private string idleState = "";

    [Header("Flash")]
    [SerializeField] private Color flashCol = new Color(1f, 0.9f, 0.5f, 1f);
    [SerializeField] private float flashStep = 0.18f;

    [Header("End Scene")]
    [SerializeField] private string endScene = "CenaFinal";
    [SerializeField] private float endDelay = 1.5f;

    private static readonly FieldInfo HpField = typeof(EnemyBase).GetField("vidaAtual", BindingFlags.Instance | BindingFlags.NonPublic);
    private readonly Collider2D[] hits = new Collider2D[8];

    private Animator anim;
    private BossState state = BossState.Patrol;
    private float patrolCenterX;
    private bool goRight = true;
    private bool inPhase2;
    private bool dead;
    private float baseSpd;
    private Color baseCol;
    private Coroutine fxRun;

    private bool flashOn = true;
    private float nextFlash;
    private float atkReady;
    private float recEnd;
    private bool hidden;
    private Vector2 lastSpot;
    private float searchEnd;
    private bool hitTouch;

    private ContactFilter2D hitFilter;
    private bool zooming;
    private Camera mainCam;
    private float origCamSize;
    private int idleHash;

    private int TotalHp => Mathf.Max(1, hp1) + Mathf.Max(1, hp2);
    private float PatrolGoal => patrolCenterX + (goRight ? patrolDist : -patrolDist);

    protected override void Awake()
    {
        base.Awake();
        anim = GetComponent<Animator>();
        patrolCenterX = transform.position.x;

        if (sfxSrc == null)
            sfxSrc = GetComponent<AudioSource>();

        hitFilter = new ContactFilter2D { useLayerMask = true, layerMask = playerMask, useTriggers = true };

        if (velocidade > 2.2f)
            velocidade = 2.1f;
        baseSpd = velocidade;

        if (sr != null)
            baseCol = sr.color;

        if (!string.IsNullOrEmpty(idleState))
            idleHash = Animator.StringToHash(idleState);

        SetHp(TotalHp);

        if (bossUi == null)
            bossUi = GetComponentInChildren<VidaBossUI>(true) ?? gameObject.AddComponent<VidaBossUI>();

        SyncUi();
    }

    private void Update()
    {
        SyncHitPoint();
    }

    private void LateUpdate()
    {
        if (!zooming || mainCam == null)
            return;

        Transform tgt = zoomTarget != null ? zoomTarget : transform;
        Vector3 goal = new Vector3(tgt.position.x + camOff.x, tgt.position.y + camOff.y, mainCam.transform.position.z);
        mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, goal, 1f - Mathf.Exp(-camSpd * Time.deltaTime));

        if (mainCam.orthographic)
            mainCam.orthographicSize = Mathf.Lerp(mainCam.orthographicSize, zoomSize, 1f - Mathf.Exp(-zoomSpd * Time.deltaTime));
    }

    private void OnCollisionEnter2D(Collision2D col) { if (IsPlayer(col.gameObject)) hitTouch = true; }
    private void OnCollisionStay2D(Collision2D col) { if (IsPlayer(col.gameObject)) hitTouch = true; }
    private void OnCollisionExit2D(Collision2D col) { if (IsPlayer(col.gameObject)) hitTouch = false; }

    private bool IsPlayer(GameObject go)
    {
        if (go == null) return false;
        if (go.CompareTag("Player")) return true;
        if (jogador != null && (go.transform == jogador || go.transform.IsChildOf(jogador) || jogador.IsChildOf(go.transform))) return true;
        return go.GetComponentInParent<PlayerController>() != null;
    }

    private void SetHp(int val)
    {
        HpField?.SetValue(this, val);
    }

    private void SyncUi()
    {
        if (bossUi == null) return;

        int cur = !inPhase2 ? Mathf.Clamp(VidaAtual - hp2, 0, hp1) : Mathf.Clamp(VidaAtual, 0, hp2);
        int max = !inPhase2 ? hp1 : hp2;
        bossUi.ConfigurarFase(inPhase2 ? 2 : 1, cur, max);
    }

    private void SyncHitPoint()
    {
        if (hitPoint == null || sr == null) return;
        float x = sr.flipX ? -hitDistX : hitDistX;
        hitPoint.localPosition = new Vector3(x, hitPoint.localPosition.y, 0f);
    }

    private void DoNeedleAttack()
    {
        if (inPhase2 && needlePhase2 && hitPoint != null)
        {
            SyncHitPoint();
            if (anim != null && !string.IsNullOrEmpty(atkTrigger))
                anim.SetTrigger(atkTrigger);
            if (sfxSrc != null && needleClip != null)
                sfxSrc.PlayOneShot(needleClip);

            int n = Physics2D.OverlapCircle(hitPoint.position, hitRadius, hitFilter, hits);
            for (int i = 0; i < n; i++)
            {
                if (hits[i] != null && hits[i].TryGetComponent(out IDanificavel dmg))
                    dmg.ReceberDano(needleDmg);
            }
            return;
        }

        ataque?.TentarAtacar(jogador);
    }

    public void SetJogadorEscondido(bool hide)
    {
        hidden = hide;
        if (hide && jogador != null && !dead && state != BossState.Phase2Cutscene && state != BossState.Dead)
        {
            lastSpot = jogador.position;
            searchEnd = Time.time + searchTime;
            state = BossState.Search;
            ataque?.PararAtaque();
        }
    }

    public override void ReceberDano(int dano)
    {
        if (dead || state == BossState.Phase2Cutscene)
            return;

        base.ReceberDano(dano);
        SyncUi();

        if (VidaAtual <= 0)
        {
            EndFight();
            return;
        }

        if (!inPhase2 && VidaAtual <= Mathf.Max(1, hp2))
            StartPhase2();
    }

    private void StartPhase2()
    {
        if (dead) return;

        inPhase2 = true;
        velocidade = spd2;
        state = BossState.Phase2Cutscene;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        ataque?.PararAtaque();

        if (fxRun != null) StopCoroutine(fxRun);
        fxRun = StartCoroutine(Phase2Routine());
    }

    private IEnumerator Phase2Routine()
    {
        LockPlayer(true);
        SetCamZoom(true);
        flashOn = true;
        nextFlash = Time.time;

        yield return PushPlayerBack();
        if (dead) { ClearCutscene(); yield break; }

        if (backStepFirst)
        {
            float dir = jogador != null ? (jogador.position.x >= rb.position.x ? -1f : 1f) : (goRight ? -1f : 1f);
            if (sr != null) sr.flipX = dir < 0f;
            float endBack = Time.time + backStepTime;
            while (Time.time < endBack && !dead)
            {
                rb.linearVelocity = new Vector2(dir * backStepSpd, rb.linearVelocity.y);
                SetPlayerIdle();
                TickFlash();
                yield return new WaitForFixedUpdate();
            }
        }

        if (dead) { ClearCutscene(); yield break; }
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        float dSpd = Mathf.Max(0.05f, deathSpd);
        yield return PlayClipOnce(deathState, deathTrigger, dSpd, deathFallback / dSpd);
        if (dead) { ClearCutscene(); yield break; }

        yield return WaitHold(waitToRev);
        if (dead) { ClearCutscene(); yield break; }

        yield return PlayClipOnce(revState, revTrigger, 1f, revFallback);
        if (dead) { ClearCutscene(); yield break; }

        yield return WaitHold(waitToFx);
        if (dead) { ClearCutscene(); yield break; }

        SyncUi();
        if (anim != null)
        {
            anim.speed = 1f;
            if (!string.IsNullOrEmpty(phase2Bool)) anim.SetBool(phase2Bool, true);
            if (!string.IsNullOrEmpty(fxTrigger)) anim.SetTrigger(fxTrigger);
        }

        yield return WaitHold(fxTime);
        if (dead) { ClearCutscene(); yield break; }

        if (sr != null) sr.color = baseCol;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        ataque?.PararAtaque();

        if (afterFxWait > 0f) yield return new WaitForSeconds(afterFxWait);

        SetCamZoom(false);
        LockPlayer(false);
        fxRun = null;
        if (!dead) state = BossState.Chase;
    }

    private IEnumerator PlayClipOnce(string stateName, string trig, float spd, float fallback)
    {
        float len = fallback;
        if (anim != null)
        {
            anim.speed = spd;
            if (!string.IsNullOrEmpty(trig)) { anim.ResetTrigger(trig); anim.SetTrigger(trig); }
            if (!string.IsNullOrEmpty(stateName)) anim.Play(stateName, 0, 0f);
            yield return null;

            AnimatorStateInfo info = anim.GetCurrentAnimatorStateInfo(0);
            if (info.length > 0.01f) len = info.length / spd;
        }

        yield return WaitHold(len);
        if (anim != null) anim.speed = 1f;
    }

    private IEnumerator PushPlayerBack()
    {
        if (!pushPlayerBack || jogador == null || pushTime <= 0f) yield break;

        Rigidbody2D pRb = jogador.GetComponent<Rigidbody2D>();
        Animator pAnim = jogador.GetComponentInChildren<Animator>();
        float dir = jogador.position.x >= rb.position.x ? 1f : -1f;
        float end = Time.time + pushTime;

        SetPlayerWalk(pAnim, true);
        while (Time.time < end && !dead)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            SetPlayerWalk(pAnim, true);
            TickFlash();

            if (pRb != null) pRb.linearVelocity = new Vector2(dir * pushSpd, pRb.linearVelocity.y);
            else jogador.position += Vector3.right * (dir * pushSpd * Time.fixedDeltaTime);

            yield return new WaitForFixedUpdate();
        }
        SetPlayerIdle();
    }

    private IEnumerator WaitHold(float sec)
    {
        if (sec <= 0f) yield break;
        float end = Time.time + sec;
        while (Time.time < end && !dead)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            SetPlayerIdle();
            TickFlash();
            yield return null;
        }
    }

    private void TickFlash()
    {
        if (sr == null || Time.time < nextFlash) return;
        sr.color = flashOn ? flashCol : baseCol;
        flashOn = !flashOn;
        nextFlash = Time.time + flashStep;
    }

    private void SetCamZoom(bool on)
    {
        if (on)
        {
            if (!zoomCutscene || zooming) return;
            mainCam = Camera.main != null ? Camera.main : (CameraFollow.Instance != null ? CameraFollow.Instance.GetComponent<Camera>() : null);
            if (mainCam == null) return;
            origCamSize = mainCam.orthographicSize;
            if (CameraFollow.Instance != null) CameraFollow.Instance.enabled = false;
            zooming = true;
            return;
        }

        if (!zooming) return;
        zooming = false;
        if (mainCam != null && mainCam.orthographic && origCamSize > 0f) mainCam.orthographicSize = origCamSize;
        if (CameraFollow.Instance != null) { CameraFollow.Instance.enabled = true; CameraFollow.Instance.SaltarParaAlvo(); }
    }

    private void LockPlayer(bool locked)
    {
        PlayerController p = PlayerController.Instance != null ? PlayerController.Instance : (jogador != null ? jogador.GetComponent<PlayerController>() : null);
        if (p == null) return;
        if (locked) SetPlayerIdle();
        p.enabled = !locked;
    }

    private void SetPlayerWalk(Animator pAnim, bool walk)
    {
        if (pAnim != null && !string.IsNullOrEmpty(walkParam))
            pAnim.SetBool(walkParam, walk);
    }

    private void SetPlayerIdle()
    {
        Transform t = PlayerController.Instance != null ? PlayerController.Instance.transform : jogador;
        if (t == null) return;

        Rigidbody2D pRb = t.GetComponent<Rigidbody2D>();
        if (pRb != null) pRb.linearVelocity = new Vector2(0f, pRb.linearVelocity.y);

        Animator pAnim = t.GetComponentInChildren<Animator>();
        SetPlayerWalk(pAnim, false);
        if (pAnim != null && idleHash != 0 && pAnim.HasState(0, idleHash))
            pAnim.Play(idleHash, 0, 0f);
    }

    private void ClearCutscene()
    {
        if (anim != null) anim.speed = 1f;
        if (sr != null) sr.color = baseCol;
        SetCamZoom(false);
        LockPlayer(false);
    }

    private void EndFight()
    {
        if (dead) return;
        dead = true;
        hitTouch = false;
        state = BossState.Dead;
        ClearCutscene();

        if (fxRun != null) { StopCoroutine(fxRun); fxRun = null; }
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        ataque?.PararAtaque();

        if (anim != null && !string.IsNullOrEmpty(endTrigger))
        {
            anim.ResetTrigger(endTrigger);
            anim.SetTrigger(endTrigger);
        }

        if (!string.IsNullOrEmpty(endScene))
        {
            GameObject go = new GameObject("EndSceneBoss");
            DontDestroyOnLoad(go);
            go.AddComponent<EndSceneRunner>().Run(endScene, endDelay);
        }
    }

    protected override void ComportamentoEspecifico()
    {
        if (dead || VidaAtual <= 0 || state == BossState.Dead)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (state == BossState.Phase2Cutscene)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            ataque?.PararAtaque();
            return;
        }

        if (Time.time < recEnd)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float range = (inPhase2 && needlePhase2) ? hitRadius + hitDistX : attackRange;

        if (stopOnTouch && hitTouch)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (jogador != null) FaceX(jogador.position.x);
            if (jogador != null && ((Vector2)jogador.position - rb.position).sqrMagnitude <= range * range && Time.time >= atkReady)
                TriggerAtk();
            return;
        }

        float sqrDist = ((Vector2)jogador.position - rb.position).sqrMagnitude;

        switch (state)
        {
            case BossState.Patrol:
                PatrolStep();
                if (!hidden && sqrDist <= detectRange * detectRange) state = BossState.Chase;
                break;

            case BossState.Search:
                InvestigateSpot();
                if (!hidden && sqrDist <= detectRange * detectRange) state = BossState.Chase;
                else if (Time.time >= searchEnd) { state = BossState.Patrol; patrolCenterX = rb.position.x; }
                break;

            case BossState.Chase:
                if (hidden)
                {
                    lastSpot = jogador.position;
                    searchEnd = Time.time + searchTime;
                    state = BossState.Search;
                    ataque?.PararAtaque();
                    break;
                }
                ChaseTarget(sqrDist, range);
                float dropRange = detectRange * 1.5f;
                if (!inPhase2 && sqrDist > dropRange * dropRange)
                {
                    state = BossState.Patrol;
                    patrolCenterX = rb.position.x;
                    ataque?.PararAtaque();
                }
                break;
        }
    }

    private void PatrolStep()
    {
        float goal = PatrolGoal;
        MoverHorizontalmenteAte(goal);
        FaceX(goal);
        if (Mathf.Abs(rb.position.x - goal) < arriveTol) goRight = !goRight;
    }

    private void InvestigateSpot()
    {
        float prev = velocidade;
        velocidade = searchSpd;
        MoverHorizontalmenteAte(lastSpot.x);
        FaceX(lastSpot.x);
        velocidade = prev;
    }

    private void ChaseTarget(float sqrDist, float range)
    {
        MoverHorizontalmenteAte(jogador.position.x);
        FaceX(jogador.position.x);
        if (sqrDist <= range * range && Time.time >= atkReady) TriggerAtk();
        else if (sqrDist > range * range) ataque?.PararAtaque();
    }

    private void TriggerAtk()
    {
        DoNeedleAttack();
        atkReady = Time.time + (inPhase2 ? cdPhase2 : cdPhase1);
        recEnd = Time.time + recoverTime;
    }

    private void FaceX(float x)
    {
        if (Mathf.Abs(x - rb.position.x) >= turnMargin)
            VirarSpritePara(x);
    }

    protected override void ResetarComportamento()
    {
        if (fxRun != null) { StopCoroutine(fxRun); fxRun = null; }
        ClearCutscene();

        dead = false;
        inPhase2 = false;
        hidden = false;
        hitTouch = false;
        atkReady = 0f;
        recEnd = 0f;
        velocidade = baseSpd;
        state = BossState.Patrol;
        goRight = true;
        patrolCenterX = PosicaoInicial.x;

        if (anim != null && !string.IsNullOrEmpty(phase2Bool))
            anim.SetBool(phase2Bool, false);

        SetHp(TotalHp);
        SyncUi();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        if (hitPoint != null) { Gizmos.color = Color.cyan; Gizmos.DrawWireSphere(hitPoint.position, hitRadius); }
    }

    private sealed class EndSceneRunner : MonoBehaviour
    {
        public void Run(string scene, float delay) => StartCoroutine(Wait(scene, delay));

        private IEnumerator Wait(string scene, float delay)
        {
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene);
            Destroy(gameObject);
        }
    }
}