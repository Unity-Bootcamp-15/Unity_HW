using Unity.Mathematics;
using UnityEngine;

public class MathTest : MonoBehaviour
{
    public GameObject Target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawLine(transform.position, transform.position + transform.forward * 3f, Color.yellowNice);

        Vector3 distanceVec = Target.transform.position - transform.position;
        Debug.DrawLine(transform.position, transform.position + distanceVec, Color.darkGreen);

        //내적 값을 구해서 로그 찍기
        float dot = Vector3.Dot(transform.forward, distanceVec);
        Debug.Log($"{dot}");

        if (dot > 0)
        {
            Debug.Log("앞");
        }
        else
        {
            Debug.Log("뒤");
        }

    }
}
