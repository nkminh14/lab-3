using UnityEngine;
using System;
using UnityEngine.InputSystem; // Dùng cho Input System mới

public class PlayerHealth : MonoBehaviour
{
    // Sự kiện 1: Thay đổi máu (Gửi kèm số máu hiện tại)
    public static event Action<int> OnHealthChanged;
    
    // Sự kiện 2: Chết (Không cần gửi số gì cả, chỉ báo là chết thôi) - MỚI
    public static event Action OnPlayerDeath;

    public int currentHealth = 100;

    void Update()
    {
        // Code test giảm máu
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentHealth -= 10;
            
            // 1. Bắn tin cập nhật UI
            OnHealthChanged?.Invoke(currentHealth);

            // 2. Kiểm tra xem chết chưa - MỚI
            if (currentHealth <= 0)
            {
                Debug.Log("Nhân vật đã hẹo!");
                OnPlayerDeath?.Invoke(); // Bắn tin "Tao chết rồi"
            }
        }
    }
}