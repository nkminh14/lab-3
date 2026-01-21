using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem; // BẮT BUỘC: Thêm dòng này để dùng Input System mới

public class UnityEventHealth : MonoBehaviour
{
    // List sự kiện hiển thị trong Inspector
    public UnityEvent<float> OnHealthChanged; 

    public float currentHealth = 1.0f; // Slider chạy từ 0 đến 1

    void Update()
    {
        // SỬA ĐOẠN NÀY: Thay Input.GetKeyDown bằng Keyboard.current...
        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            currentHealth -= 0.1f;
            
            // Kích hoạt sự kiện
            OnHealthChanged?.Invoke(currentHealth);
        }
    }
}