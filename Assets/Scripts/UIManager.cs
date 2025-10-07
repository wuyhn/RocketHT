//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class UIManager : MonoBehaviour
//{
//    public static UIManager Instance;

//    [Header("Rocket reference")]
//    public Movement rocketMovement;

//    private void Awake()
//    {
//        // Chỉ giữ 1 instance
//        if (Instance == null)
//        {
//            Instance = this;
//            DontDestroyOnLoad(gameObject);
//        }
//        else
//        {
//            Destroy(gameObject);
//            return;
//        }

//        // Đăng ký callback load scene
//        SceneManager.sceneLoaded += OnSceneLoaded;
//    }

//    private void OnDestroy()
//    {
//        SceneManager.sceneLoaded -= OnSceneLoaded;
//    }

//    // Khi load scene mới
//    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
//    {
//        // Tìm rocket mới trong scene
//        Movement rocket = FindObjectOfType<Movement>();
//        if (rocket != null)
//        {
//            rocketMovement = rocket;
//        }
//    }

//    // ==== Các hàm gọi từ Button UI ====
//    public void OnFlyButtonDown()
//    {
//        if (rocketMovement != null)
//            rocketMovement.OnFlyButtonDown();
//    }

//    public void OnFlyButtonUp()
//    {
//        if (rocketMovement != null)
//            rocketMovement.OnFlyButtonUp();
//    }

//    public void OnLeftButtonDown()
//    {
//        if (rocketMovement != null)
//            rocketMovement.OnLeftButtonDown();
//    }

//    public void OnLeftButtonUp()
//    {
//        if (rocketMovement != null)
//            rocketMovement.OnLeftButtonUp();
//    }

//    public void OnRightButtonDown()
//    {
//        if (rocketMovement != null)
//            rocketMovement.OnRightButtonDown();
//    }

//    public void OnRightButtonUp()
//    {
//        if (rocketMovement != null)
//            rocketMovement.OnRightButtonUp();
//    }
//}

using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public Movement rocketMovement; // gán rocket active trong scene đầu

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Tự động tìm rocket mới trong scene
        Movement rocket = FindObjectOfType<Movement>();
        if (rocket != null)
        {
            rocketMovement = rocket;
        }
    }

    // ----- Các hàm gọi từ UI Button -----
    public void OnFlyButtonDown() { if (rocketMovement != null) rocketMovement.OnFlyButtonDown(); }
    public void OnFlyButtonUp() { if (rocketMovement != null) rocketMovement.OnFlyButtonUp(); }

    public void OnLeftButtonDown() { if (rocketMovement != null) rocketMovement.OnLeftButtonDown(); }
    public void OnLeftButtonUp() { if (rocketMovement != null) rocketMovement.OnLeftButtonUp(); }

    public void OnRightButtonDown() { if (rocketMovement != null) rocketMovement.OnRightButtonDown(); }
    public void OnRightButtonUp() { if (rocketMovement != null) rocketMovement.OnRightButtonUp(); }
}


