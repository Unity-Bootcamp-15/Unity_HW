using UnityEngine;

public class HelicopterStarter : MonoBehaviour
{
    
    public Transform propeller_main;
    public Transform propeller_tail;
    public float maxPropSpeed = 1000f;
    public float acceleration = 200f;

    
    public float verticalMaxSpeed = 7f; // 최대 상승/하강 속도
    public float verticalSmoothness = 2f; // 움직임 부드러움 정도 (높을수록 부드러움)
    public float turnSpeed = 60f;

    private Rigidbody rb;
    private float hoverForce;
    private float targetVerticalVelocity = 0f;

    
    public float currentPropSpeed = 0f;
    public bool isEngineOn = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        hoverForce = rb.mass * Physics.gravity.magnitude;

        // 자연스러운 감속을 위해 물리적 저항 설정
        rb.linearDamping = 1.5f;
        rb.angularDamping = 2f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            isEngineOn = !isEngineOn;

        if (isEngineOn)
            currentPropSpeed = Mathf.Min(currentPropSpeed + acceleration * Time.deltaTime, maxPropSpeed);
        else
            currentPropSpeed = Mathf.Max(currentPropSpeed - acceleration * Time.deltaTime, 0f);

        propeller_main.Rotate(Vector3.up * currentPropSpeed * Time.deltaTime);
        propeller_tail.Rotate(Vector3.forward * currentPropSpeed * Time.deltaTime);
    }

    void FixedUpdate()
    {
        if (currentPropSpeed >= maxPropSpeed * 0.8f)
        {
            // 수평 유지 (기울기 보정)
            // 즉각적인 고정보다는 부드럽게 수평을 맞추고 싶다면 아래처럼 Lerp를 쓸 수 있습니다.
            Quaternion targetRot = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.fixedDeltaTime * 5f);

            ApplyHovering();
            HandleFlightInput();
        }
    }

    void ApplyHovering()
    {
        // 중력 상쇄 힘 적용
        rb.AddForce(Vector3.up * hoverForce, ForceMode.Force);
    }

    void HandleFlightInput()
    {
        // 목표 속도 결정
        float input = 0;
        // W/D 상승 하강
        if (Input.GetKey(KeyCode.W)) input = 1;
        else if (Input.GetKey(KeyCode.S)) input = -1;

        // 목표 속도로 서서히 변화
        float desiredVelocity = input * verticalMaxSpeed;
        targetVerticalVelocity = Mathf.Lerp(rb.linearVelocity.y, desiredVelocity, Time.fixedDeltaTime * verticalSmoothness);

        // 속도 적용 (X, Z는 관성을 유지하도록 내버려둠)
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, targetVerticalVelocity, rb.linearVelocity.z);

        // A/D 회전
        if (Input.GetKey(KeyCode.A))
            transform.Rotate(Vector3.up * -turnSpeed * Time.fixedDeltaTime);
        if (Input.GetKey(KeyCode.D))
            transform.Rotate(Vector3.up * turnSpeed * Time.fixedDeltaTime);
    }
}