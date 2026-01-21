using UnityEngine;
// BẮT BUỘC THÊM DÒNG NÀY ĐỂ DÙNG HỆ THỐNG MỚI
using UnityEngine.InputSystem; 

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float h = 0;
        float v = 0;

        // KIỂM TRA INPUT KIỂU MỚI
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed) h = -1;
            if (Keyboard.current.dKey.isPressed) h = 1;
            if (Keyboard.current.sKey.isPressed) v = -1;
            if (Keyboard.current.wKey.isPressed) v = 1;
        }

        Vector3 direction = new Vector3(h, 0, v);

        if (direction.magnitude > 1) 
        {
            direction.Normalize();
        }

        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, transform.forward * 2);
        Gizmos.DrawSphere(transform.position, 0.2f);
    }
}