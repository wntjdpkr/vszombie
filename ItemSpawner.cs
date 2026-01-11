using UnityEngine;
using UnityEngine.AI; // 내비메쉬 관련 코드

// 주기적으로 아이템을 플레이어 근처에 생성하는 스크립트
public class ItemSpawner : MonoBehaviour
{
    public GameObject[] items; // 생성할 아이템들
    public Transform playerTransform; // 플레이어의 트랜스폼

    public float maxDistance = 5f; // 플레이어 위치로부터 아이템이 배치될 최대 반경

    public float timeBetSpawnMax = 2f; // 최대 시간 간격
    public float timeBetSpawnMin = 0.5f; // 최소 시간 간격
    private float timeBetSpawn; // 생성 간격

    private float lastSpawnTime; // 마지막 생성 시점

    // 디버그 모드 (Inspector에서 체크 가능)
    public bool debugMode = false;

    private void Start()
    {
        // 생성 간격과 마지막 생성 시점 초기화
        timeBetSpawn = Random.Range(timeBetSpawnMin, timeBetSpawnMax);
        lastSpawnTime = 0;

        // 디버그: 초기 설정 확인
        if (debugMode)
        {
            Debug.Log("=== ItemSpawner 초기화 ===");
            Debug.Log($"아이템 개수: {(items != null ? items.Length : 0)}");
            Debug.Log($"플레이어 Transform: {(playerTransform != null ? "설정됨" : "NULL!")}");
            Debug.Log($"첫 생성 시간: {timeBetSpawn}초 후");

            if (items != null && items.Length > 0)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    Debug.Log($"  - 아이템 [{i}]: {(items[i] != null ? items[i].name : "NULL!")}");
                }
            }
            else
            {
                Debug.LogWarning("⚠️ Items 배열이 비어있습니다! Inspector에서 아이템 프리팹을 추가하세요.");
            }

            if (playerTransform == null)
            {
                Debug.LogError("❌ Player Transform이 설정되지 않았습니다!");
            }
        }
    }

    // 주기적으로 아이템 생성 처리 실행
    private void Update()
    {
        // 디버그: items 배열이나 playerTransform이 없으면 경고
        if (items == null || items.Length == 0)
        {
            if (debugMode && Time.frameCount % 300 == 0) // 5초마다 한 번씩만 출력
            {
                Debug.LogWarning("⚠️ ItemSpawner: Items 배열이 비어있습니다!");
            }
            return;
        }

        if (playerTransform == null)
        {
            if (debugMode && Time.frameCount % 300 == 0)
            {
                Debug.LogWarning("⚠️ ItemSpawner: Player Transform이 설정되지 않았습니다!");
            }
            return;
        }

        // 현재 시점이 마지막 생성 시점에서 생성 주기 이상 지남
        // && 플레이어 캐릭터가 존재함
        if (Time.time >= lastSpawnTime + timeBetSpawn)
        {
            if (debugMode)
            {
                Debug.Log($"[{Time.time:F1}s] 아이템 생성 시도!");
            }

            // 마지막 생성 시간 갱신
            lastSpawnTime = Time.time;
            // 생성 주기를 랜덤으로 변경
            timeBetSpawn = Random.Range(timeBetSpawnMin, timeBetSpawnMax);

            if (debugMode)
            {
                Debug.Log($"  다음 생성 시간: {timeBetSpawn:F1}초 후");
            }

            // 아이템 생성 실행
            Spawn();
        }
    }

    // 실제 아이템 생성 처리
    private void Spawn()
    {
        // 아이템 배열이 비어있으면 생성 불가
        if (items == null || items.Length == 0)
        {
            Debug.LogError("❌ ItemSpawner.Spawn(): Items 배열이 비어있습니다!");
            return;
        }

        // 플레이어 근처에서 내비메시 위의 랜덤 위치 가져오기
        Vector3 spawnPosition = GetRandomPointOnNavMesh(playerTransform.position, maxDistance);

        // 바닥에서 0.5만큼 위로 올리기
        spawnPosition += Vector3.up * 0.5f;

        // 아이템 중 하나를 무작위로 골라 랜덤 위치에 생성
        int randomIndex = Random.Range(0, items.Length);
        GameObject selectedItem = items[randomIndex];

        if (selectedItem == null)
        {
            Debug.LogError($"❌ ItemSpawner.Spawn(): Items[{randomIndex}]가 NULL입니다!");
            return;
        }

        GameObject item = Instantiate(selectedItem, spawnPosition, Quaternion.identity);

        if (debugMode)
        {
            Debug.Log($"✅ 아이템 생성 성공!");
            Debug.Log($"  - 아이템: {selectedItem.name}");
            Debug.Log($"  - 위치: {spawnPosition}");
            Debug.Log($"  - 플레이어로부터 거리: {Vector3.Distance(playerTransform.position, spawnPosition):F2}m");
        }

        // 생성된 아이템을 5초 뒤에 파괴
        Destroy(item, 5f);
    }

    // 내비메시 위의 랜덤한 위치를 반환하는 메서드
    // center를 중심으로 distance 반경 안에서 랜덤한 위치를 찾는다
    private Vector3 GetRandomPointOnNavMesh(Vector3 center, float distance)
    {
        // center를 중심으로 반지름이 maxDistance인 구 안에서의 랜덤한 위치 하나를 저장
        // Random.insideUnitSphere는 반지름이 1인 구 안에서의 랜덤한 한 점을 반환하는 프로퍼티
        Vector3 randomPos = Random.insideUnitSphere * distance + center;

        // 내비메시 샘플링의 결과 정보를 저장하는 변수
        NavMeshHit hit;

        // maxDistance 반경 안에서, randomPos에 가장 가까운 내비메시 위의 한 점을 찾음
        bool foundPosition = NavMesh.SamplePosition(randomPos, out hit, distance, NavMesh.AllAreas);

        if (debugMode && !foundPosition)
        {
            Debug.LogWarning($"⚠️ NavMesh 위치를 찾을 수 없습니다! 중심: {center}, 거리: {distance}");
            Debug.LogWarning("   NavMesh가 씬에 구워져(Bake) 있는지 확인하세요!");
        }

        // 찾은 점 반환
        return hit.position;
    }

    // 디버그용: Gizmos로 생성 범위 표시
    private void OnDrawGizmosSelected()
    {
        if (playerTransform != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(playerTransform.position, maxDistance);
        }
    }
}