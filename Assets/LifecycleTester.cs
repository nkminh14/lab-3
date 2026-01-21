using UnityEngine;

public class LifecycleLogger : MonoBehaviour
{
    void Awake() => Debug.Log("1. Awake: Chạy ngay khi object được sinh ra.");
    void OnEnable() => Debug.Log("2. OnEnable: Chạy khi Object được Active.");
    void Start() => Debug.Log("3. Start: Chạy 1 lần trước frame đầu tiên.");
    
    void Update() 
    { 
        // Update chạy liên tục, mình không log ở đây để tránh spam
    }

    void OnDisable() => Debug.Log("4. OnDisable: Chạy khi tắt tick script hoặc tắt Object.");
    void OnDestroy() => Debug.Log("5. OnDestroy: Chạy khi xóa Object.");
}