using UnityEngine;

public class TurretController : MonoBehaviour
{
    public Transform target; // Biến này để chứa mục tiêu
    public float turnSpeed = 5f;

    void Update()
    {
        if (target == null) return; // Nếu chưa gán target thì không làm gì cả

        // Tính vector hướng từ súng tới mục tiêu
        Vector3 direction = target.position - transform.position;
        
        // Dùng Quaternion.Slerp để xoay mượt mà
        Quaternion lookRot = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * turnSpeed);
    }
}