using UnityEngine;
using UnityEngine.UI; // Cần cái này để dùng UI

public class HealthUI : MonoBehaviour
{
    Text textComp;

    void Awake()
    {
        textComp = GetComponent<Text>();
    }

    // Lắng nghe khi bật
    void OnEnable()
    {
        PlayerHealth.OnHealthChanged += HienThiMau;
    }

    // Ngừng lắng nghe khi tắt (Rất quan trọng)
    void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= HienThiMau;
    }

    // Hàm này sẽ tự chạy khi nhận được sự kiện
    void HienThiMau(int mauMoi)
    {
        textComp.text = "HP: " + mauMoi;
    }
}