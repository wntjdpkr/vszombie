using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// 좀비 AI 구현 (투명화 기능 포함)
public class Zombie : LivingEntity
{
    public LayerMask whatIsTarget; // 추적 대상 레이어

    private LivingEntity targetEntity; // 추적 대상
    private NavMeshAgent navMeshAgent; // 경로 계산 AI 에이전트

    public ParticleSystem hitEffect; // 피격 시 재생할 파티클 효과
    public AudioClip deathSound; // 사망 시 재생할 소리
    public AudioClip hitSound; // 피격 시 재생할 소리

    private Animator zombieAnimator; // 애니메이터 컴포넌트
    private AudioSource zombieAudioPlayer; // 오디오 소스 컴포넌트
    private Renderer zombieRenderer; // 렌더러 컴포넌트

    public float damage = 20f; // 공격력
    public float timeBetAttack = 0.5f; // 공격 간격
    private float lastAttackTime; // 마지막 공격 시점

    // 투명화 기능 관련
    private ZombieData currentData;
    private SkinnedMeshRenderer zombieSkinnedRenderer;
    private Material[] originalMaterials; // 원본 Material 저장

    // 아이스 효과 관련
    private bool isFrozen = false; // 정지 상태 여부
    private float originalSpeed; // 원래 속도 저장

    // 추적할 대상이 존재하는지 알려주는 프로퍼티
    private bool hasTarget
    {
        get
        {
            // 추적할 대상이 존재하고, 대상이 사망하지 않았다면 true
            if (targetEntity != null && !targetEntity.dead)
            {
                return true;
            }

            // 그렇지 않다면 false
            return false;
        }
    }

    private void Awake()
    {
        // 초기화
        // 게임 오브젝트로부터 사용할 컴포넌트들을 가져오기
        navMeshAgent = GetComponent<NavMeshAgent>();
        zombieAnimator = GetComponent<Animator>();
        zombieAudioPlayer = GetComponent<AudioSource>();

        // 렌더러 컴포넌트는 자식 게임 오브젝트에게 있으므로
        // GetComponentInChildren() 메서드를 사용
        zombieRenderer = GetComponentInChildren<Renderer>();
        zombieSkinnedRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
    }

    // 좀비 AI의 초기 스펙을 결정하는 셋업 메서드
    public void Setup(ZombieData zombieData)
    {
        // 현재 데이터 저장
        currentData = zombieData;

        // 체력 설정
        startingHealth = zombieData.health;
        health = zombieData.health;
        // 공격력 설정
        damage = zombieData.damage;
        // 내비메시 에이전트의 이동 속도 설정
        navMeshAgent.speed = zombieData.speed;
        originalSpeed = zombieData.speed; // 원래 속도 저장

        // ===== 수정: 색상 적용 방식 개선 =====
        ApplySkinColor(zombieData.skinColor);

        // 투명화 능력 초기화
        if (zombieData.hasStealth)
        {
            PrepareMaterialsForTransparency();
        }
    }

    // 피부색 적용 (개선된 버전)
    private void ApplySkinColor(Color color)
    {
        if (zombieSkinnedRenderer != null)
        {
            // Material 인스턴스 생성 (원본 보호)
            Material[] materials = zombieSkinnedRenderer.materials;
            originalMaterials = new Material[materials.Length];

            for (int i = 0; i < materials.Length; i++)
            {
                // 새 Material 인스턴스 생성
                materials[i] = new Material(materials[i]);
                originalMaterials[i] = materials[i];

                // 색상 적용
                materials[i].color = color;

                Debug.Log($"Material {i} color set to: {color}");
            }

            zombieSkinnedRenderer.materials = materials;
        }
        else
        {
            Debug.LogWarning("SkinnedMeshRenderer not found!");
        }
    }

    // Material을 Transparent 모드로 변경
    private void PrepareMaterialsForTransparency()
    {
        if (zombieSkinnedRenderer == null || originalMaterials == null) return;

        foreach (Material mat in originalMaterials)
        {
            // Standard Shader를 Transparent 모드로 설정
            mat.SetFloat("_Mode", 3); // 3 = Transparent
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }

        Debug.Log("Materials prepared for transparency");
    }

    private void Start()
    {
        // 게임 오브젝트 활성화와 동시에 AI의 추적 루틴 시작
        StartCoroutine(UpdatePath());

        // 투명화 능력 시작
        if (currentData != null && currentData.hasStealth)
        {
            StartCoroutine(StealthAbility());
        }
    }

    private void Update()
    {
        // 추적 대상의 존재 여부에 따라 다른 애니메이션 재생
        // 정지 상태가 아닐 때만 애니메이션 재생
        if (!isFrozen)
        {
            zombieAnimator.SetBool("HasTarget", hasTarget);
        }
    }

    // ===== 아이스 효과: 좀비 정지 =====
    public void Freeze(float duration)
    {
        if (!dead && !isFrozen)
        {
            StartCoroutine(FreezeCoroutine(duration));
        }
    }

    private IEnumerator FreezeCoroutine(float duration)
    {
        isFrozen = true;

        // AI 이동 중지
        navMeshAgent.isStopped = true;
        navMeshAgent.velocity = Vector3.zero;

        // 애니메이터 일시 정지
        zombieAnimator.speed = 0f;

        Debug.Log($"Zombie {gameObject.name} frozen for {duration} seconds");

        // 지정된 시간 대기
        yield return new WaitForSeconds(duration);

        // 사망하지 않았으면 정지 해제
        if (!dead)
        {
            isFrozen = false;
            navMeshAgent.isStopped = false;
            zombieAnimator.speed = 1f;

            Debug.Log($"Zombie {gameObject.name} unfrozen");
        }
    }

    // ===== 투명화 능력 =====
    private IEnumerator StealthAbility()
    {
        // 시작 시 약간 대기
        yield return new WaitForSeconds(2f);

        while (!dead)
        {
            // 일반 상태 대기
            yield return new WaitForSeconds(currentData.stealthInterval);

            // 투명해지기
            if (!dead)
            {
                Debug.Log("Zombie fading out");
                yield return StartCoroutine(FadeToAlpha(currentData.stealthAlpha));
            }

            // 투명 상태 유지
            yield return new WaitForSeconds(currentData.stealthDuration);

            // 다시 나타나기
            if (!dead)
            {
                Debug.Log("Zombie fading in");
                yield return StartCoroutine(FadeToAlpha(1f));
            }
        }
    }

    private IEnumerator FadeToAlpha(float targetAlpha)
    {
        if (zombieSkinnedRenderer == null || originalMaterials == null)
        {
            Debug.LogWarning("Cannot fade: renderer or materials not found");
            yield break;
        }

        float[] startAlphas = new float[originalMaterials.Length];

        // 현재 알파값 저장
        for (int i = 0; i < originalMaterials.Length; i++)
        {
            startAlphas[i] = originalMaterials[i].color.a;
        }

        float elapsed = 0f;
        float duration = 1f / currentData.stealthFadeSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            for (int i = 0; i < originalMaterials.Length; i++)
            {
                Color color = originalMaterials[i].color;
                color.a = Mathf.Lerp(startAlphas[i], targetAlpha, t);
                originalMaterials[i].color = color;
            }

            yield return null;
        }

        // 최종 알파값 설정
        for (int i = 0; i < originalMaterials.Length; i++)
        {
            Color color = originalMaterials[i].color;
            color.a = targetAlpha;
            originalMaterials[i].color = color;
        }

        Debug.Log($"Fade complete. Alpha: {targetAlpha}");
    }

    // 주기적으로 추적할 대상의 위치를 찾아 경로 갱신
    private IEnumerator UpdatePath()
    {
        // 살아 있는 동안 무한 루프
        while (!dead)
        {
            // 정지 상태가 아닐 때만 경로 갱신
            if (!isFrozen)
            {
                if (hasTarget)
                {
                    // 추적대상존재: 경로를갱신하고AI 이동을계속진행
                    navMeshAgent.isStopped = false;
                    navMeshAgent.SetDestination(targetEntity.transform.position);
                }
                else
                {
                    // 추적 대상 없음 : AI 이동 중지
                    navMeshAgent.isStopped = true;
                    // 20 유닛의 반지름을 가진 가상의 구를 그렸을때, 구와 겹치는 모든 콜라이더를 가져옴
                    // 단, whatIsTarget 레이어를 가진 콜라이더만 가져오도록 필터링
                    Collider[] colliders = Physics.OverlapSphere(transform.position, 20f, whatIsTarget);
                    // 모든 콜라이더들을 순회하면서, 살아있는 LivingEntity 찾기
                    for (int i = 0; i < colliders.Length; i++)
                    {
                        // 콜라이더로부터 LivingEntity 컴포넌트 가져오기
                        LivingEntity livingEntity = colliders[i].GetComponent<LivingEntity>();
                        // LivingEntity 컴포넌트가 존재하며, 해당 LivingEntity가 살아있다면,
                        if (livingEntity != null && !livingEntity.dead)
                        {
                            // 추적 대상을 해당 LivingEntity로 설정
                            targetEntity = livingEntity;
                            // for문 루프 즉시 정지
                            break;
                        }
                    }
                }
            }

            // 0.25초 주기로 처리 반복
            yield return new WaitForSeconds(0.25f);
        }
    }

    // 데미지를 입었을 때 실행할 처리
    public override void OnDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (!dead)
        {
            // 공격 받은 지점과 방향으로 파티클 효과를 재생
            hitEffect.transform.position = hitPoint;
            hitEffect.transform.rotation = Quaternion.LookRotation(hitNormal);
            hitEffect.Play();
            // 피격 효과음 재생
            zombieAudioPlayer.PlayOneShot(hitSound);
        }
        // LivingEntity의 OnDamage()를 실행하여 데미지 적용
        base.OnDamage(damage, hitPoint, hitNormal);
    }

    // 사망 처리
    public override void Die()
    {
        // LivingEntity의Die()를실행하여기본사망처리실행
        base.Die();

        // 모든 코루틴 중지
        StopAllCoroutines();

        // 정지 상태 해제
        isFrozen = false;

        // 투명 효과 제거 (완전히 보이게)
        if (originalMaterials != null)
        {
            for (int i = 0; i < originalMaterials.Length; i++)
            {
                Color color = originalMaterials[i].color;
                color.a = 1f;
                originalMaterials[i].color = color;
            }
        }

        // 다른AI들을방해하지않도록자신의모든콜라이더들을비활성화
        Collider[] zombieColliders = GetComponents<Collider>();
        for (int i = 0; i < zombieColliders.Length; i++)
        {
            zombieColliders[i].enabled = false;
        }
        // AI 추적을중지하고내비메쉬컴포넌트를비활성화
        navMeshAgent.isStopped = true;
        navMeshAgent.enabled = false;
        // 사망애니메이션재생
        zombieAnimator.SetTrigger("Die");
        // 사망효과음재생
        zombieAudioPlayer.PlayOneShot(deathSound);
    }

    private void OnTriggerStay(Collider other)
    {
        // 정지 상태가 아니고, 자신이사망하지않았으며,
        // 최근공격시점에서timeBetAttack이상시간이지났다면공격가능
        if (!isFrozen && !dead && Time.time >= lastAttackTime + timeBetAttack)
        {
            // 상대방으로부터LivingEntity타입을가져오기시도
            LivingEntity attackTarget = other.GetComponent<LivingEntity>();
            // 상대방의LivingEntity가자신의추적대상이라면공격실행
            if (attackTarget != null && attackTarget == targetEntity)
            {
                // 최근공격시간을갱신
                lastAttackTime = Time.time;
                // 상대방의피격위치와피격방향을근삿값으로계산
                Vector3 hitPoint = other.ClosestPoint(transform.position);
                Vector3 hitNormal = transform.position - other.transform.position;
                // 공격실행
                attackTarget.OnDamage(damage, hitPoint, hitNormal);

                Debug.Log($"Zombie attacked! Damage: {damage}");
            }
        }
    }

    // 디버그용
    private void OnDrawGizmosSelected()
    {
        // 감지 범위 표시
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 20f);
    }
}