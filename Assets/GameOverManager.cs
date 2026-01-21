using UnityEngine;
using UnityEngine.UI; // Để dùng UI

public class GameOverManager : MonoBehaviour
{
    public Text gameOverText; // Kéo cái chữ Game Over vào đây

    void Start()
    {
        // Mới vào game thì ẩn chữ Game Over đi
        if(gameOverText != null) 
            gameOverText.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        // Đăng ký lắng nghe sự kiện Chết
        PlayerHealth.OnPlayerDeath += XuLyThuaGame;
    }

    void OnDisable()
    {
        // Hủy đăng ký
        PlayerHealth.OnPlayerDeath -= XuLyThuaGame;
    }

    // Hàm này sẽ chạy khi nhân vật chết
    void XuLyThuaGame()
    {
        Debug.Log("GAME OVER!!!");
        
        // Hiện chữ Game Over lên
        if(gameOverText != null)
        {
            gameOverText.text = "GAME OVER";
            gameOverText.gameObject.SetActive(true); 
        }

        // (Tùy chọn) Dừng đứng game lại
        // Time.timeScale = 0; 
    }
}