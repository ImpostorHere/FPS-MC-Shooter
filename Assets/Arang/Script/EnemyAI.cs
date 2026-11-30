using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform rayOrigin;
    public Animator animator;
    public HitboxChecker hitboxChecker;
    public int maxAmmo;
    public int currentAmmo;
    public int damage;
    public LayerMask raycastLayer;
    public GameObject hitFxPrefab;
    public NavMeshAgent enemyAI;
    //public Transform agentTarget;

    [Min(0)]
    public float recoil;

    public float CurrentHp => hitboxChecker.currentHp;
    Vector3 _initialPosition;

    #region STATE MACHINE

    [Header("State Machine")]
    public EnemyAiState CurrentState = EnemyAiState.Idle;
    public float idle_minDuration = 0;
    public float idle_maxDuration = 5;
    float idle_currentDuration;
    //public float patrol_minDuration = 0;
    //public float patrol_maxDuration = 5;
    //public float patrol_radius = 5;
    //float patrol_currentDuration;

    public void TransitionTo(EnemyAiState nextState)
    {
        if (CurrentState == EnemyAiState.Idle)
            IdleExit();
        else if (CurrentState == EnemyAiState.Patrol)
            PatrolExit();

        CurrentState = nextState;

        if (CurrentState == EnemyAiState.Idle)
            IdleEnter();
        else if (CurrentState == EnemyAiState.Patrol)
            PatrolEnter();
    }

    private void IdleEnter()
    {
        idle_currentDuration = Random.Range(idle_minDuration, idle_maxDuration);

        animator.SetBool("Idle", true);
    }
    private void IdleUpdate()
    {
        idle_currentDuration -= Time.deltaTime;
        if (idle_currentDuration <= 0)
        {
            TransitionTo(EnemyAiState.Patrol);
        }
    }
    private void IdleExit()
    {
        idle_currentDuration = 0;

        animator.SetBool("Idle", false);
    }

    private void PatrolEnter()
    {
        //patrol_currentDuration = Random.Range(patrol_minDuration, idle_maxDuration);
        
        Vector3 targetPosition = AreaPoints.Instance.GetRandomEnemyPatrolPoint().position;
        enemyAI.SetDestination(targetPosition);

        animator.SetBool("Run", true);
    }
    private void PatrolUpdate()
    {
        if (enemyAI.velocity.sqrMagnitude <= 0)
        {
            //Vector3 targetPosition = GetRectangleRandomPosition(_initialPosition, patrol_radius);
            //enemyAI.SetDestination(targetPosition);

            TransitionTo(EnemyAiState.Idle);
        }

        //patrol_currentDuration -= Time.deltaTime;
        //if (patrol_currentDuration <= 0)
        //{
            //TransitionTo(EnemyAiState.Idle);
        //}
    }
    private void PatrolExit()
    {
        animator.SetBool("Run", false);
    }

    Vector3 GetRectangleRandomPosition(Vector3 origin, float radius)
    {
        Vector3 randomPos = new Vector3(Random.Range(-radius, radius), 0, Random.Range(-radius, radius));
        origin.x += randomPos.x;
        origin.z += randomPos.z;

        return origin;
    }

    Vector3 GetCircleRandomPosition(Vector3 origin, float radius)
    {
        Vector3 randomDir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
        return origin + (randomDir * Random.Range(-radius, radius));
    }

    void Update()
    {
        if (CurrentState == EnemyAiState.Idle)
            IdleUpdate();
        else if (CurrentState == EnemyAiState.Patrol)
            PatrolUpdate();
    }

    #endregion

    void Start()
    {
        currentAmmo = maxAmmo;
        _initialPosition = transform.position;

        TransitionTo(EnemyAiState.Idle);
    }

    void DoFire()
    {
        if (currentAmmo <= 0)
        {
            // Do no ammo SFX
            return;
        }

        TriggerMuzzleFlash();

        float recoilX = Random.Range(-recoil, recoil);
        float recoilY = Random.Range(-recoil, recoil);

        Ray ray = new Ray();
        ray.origin = rayOrigin.position;
        ray.direction = transform.forward;

        if (Physics.Raycast(ray, out RaycastHit hitInfo, float.PositiveInfinity, raycastLayer))
        {
            Vector3 hitPos = hitInfo.point;
            GameObject spawnedFx = Instantiate(hitFxPrefab, hitPos, Quaternion.identity);

            var hitbox = hitInfo.collider.GetComponent<HitboxChecker>();
            if (hitbox != null)
            {
                hitbox.RemoveHp(damage);
            }

            Destroy(spawnedFx, 2);
        }

        currentAmmo--;
    }

    private void TriggerMuzzleFlash()
    {
    }
}

public enum EnemyAiState
{
    Idle,
    Patrol,
    Chase,
    Attack,
    Observe,
}