using UnityEngine;

public class AngleDetector : MonoBehaviour
{
    public Transform target;

    void Update()
    {
        if (target == null) return;

        Vector3 targetDir = target.position - transform.position;
        
        // Tính góc giữa hướng trước mặt (forward) và hướng tới target
        // Trục xoay là trục Y (Vector3.up)
        float angle = Vector3.SignedAngle(transform.forward, targetDir, Vector3.up);

        Debug.Log("Góc: " + (int)angle); // Log ra số nguyên cho dễ đọc
    }
}