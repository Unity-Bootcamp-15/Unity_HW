using UnityEngine;

public class AutoTurret : MonoBehaviour
{
   
    public float turretRange = 10f; 
    public float turretAngle = 60f; 
    public Vector3 fixedLookDirection = Vector3.forward; 
    public float patrolSpeed = 80f;
    public float traceSpeed = 10f; 

   
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;
    public float fireRate = 0.5f;
    private float nextFireTime = 0f;

    private Transform target;

    void Update()
    {
        FindTarget();

        if (target != null)
        {
            Attack();
        }
        else
        {
            Patrol();
        }
    }

   
    void FindTarget()
    {
                                     // OverlapSphere 적 탐색
        Collider[] enemies = Physics.OverlapSphere(transform.position, turretRange);
        float shortestDistance = Mathf.Infinity; // 가장 가까운 적을 찾기 위한 비교용 변수
        Transform nearestEnemy = null;

        // 월드 좌표 기준으로 고정된 방향 벡터 (Y값은 무시)
        Vector3 fixedDir = fixedLookDirection.normalized;

        foreach (Collider enemy in enemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                // 터렛에서 적을 향하는 방향 벡터를 구하기
                Vector3 directionToEnemy = (enemy.transform.position - transform.position).normalized;
                directionToEnemy.y = 0;

                // 기준 방향(fixedDir)과 적 사이의 각도측정
                float angleToEnemy = Vector3.Angle(fixedDir, directionToEnemy);

                // 만약 그 각도가 설정한 시야각(60도)의 절반(30도) 이내라면? (즉, 부채꼴 안에 있다면)
                if (angleToEnemy <= turretAngle * 0.5f)
                {
                    float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
                    // 그중에서 가장 가까운 녀석이 타겟
                    if (distanceToEnemy < shortestDistance)
                    {
                        shortestDistance = distanceToEnemy;
                        nearestEnemy = enemy.transform;
                    }
                }
            }
        }
        target = nearestEnemy; // 최종 결정된 적을 저장
    }

    void Patrol()
    {   // Y축 기준으로 계속 회전
        transform.Rotate(Vector3.up, patrolSpeed * Time.deltaTime);
    }

    void Attack()
    {
        // 적을 향한 방향을 계산
        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0;

        // 적을 바라보는 회전값을 계산하고, 부드럽게 고개 돌리기
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * traceSpeed);

        firePoint.LookAt(target.position + Vector3.up * 0.5f);

        if (Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Fire()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = false;
            rb.linearVelocity = firePoint.forward * bulletSpeed;
        }
        Destroy(bullet, 3f);
    }

    // 씬 뷰에서 '고정된' 영역 표시
    void OnDrawGizmos()
    {
        // 전체 사거리를 흰색으로
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, turretRange);

        // fixedLookDirection 기준 부채꼴 계산
        Vector3 fixedDir = fixedLookDirection.normalized;
        Vector3 leftBoundary = Quaternion.Euler(0, -turretAngle / 2, 0) * fixedDir;
        Vector3 rightBoundary = Quaternion.Euler(0, turretAngle / 2, 0) * fixedDir;

        Gizmos.color = Color.cyan; // 고정 영역은 하늘색으로 표시
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary * turretRange);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary * turretRange);

        // 부채꼴 호 그리기 
        int segments = 10;
        Vector3 prevPoint = transform.position + leftBoundary * turretRange;
        for (int i = 1; i <= segments; i++)
        {
            float currAngle = -turretAngle / 2 + (turretAngle / segments) * i;
            Vector3 currDir = Quaternion.Euler(0, currAngle, 0) * fixedDir;
            Vector3 currPoint = transform.position + currDir * turretRange;
            Gizmos.DrawLine(prevPoint, currPoint);
            prevPoint = currPoint;
        }
    }
}