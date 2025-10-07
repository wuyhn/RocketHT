using UnityEngine;

public class MobileInputManager : MonoBehaviour
{
    public static MobileInputManager Instance;

    [HideInInspector] public bool isFlying = false;
    [HideInInspector] public bool isTurningLeft = false;
    [HideInInspector] public bool isTurningRight = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // tồn tại xuyên màn
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Gọi khi nhấn nút bay
    public void OnFlyDown() { Debug.Log("Fly button pressed"); isFlying = true; }
    public void OnFlyUp() { isFlying = false; }

    // Gọi khi nhấn nút trái
    public void OnLeftDown() { Debug.Log("Fly button released"); isTurningLeft = true; }
    public void OnLeftUp() { isTurningLeft = false; }

    // Gọi khi nhấn nút phải
    public void OnRightDown() { isTurningRight = true; }
    public void OnRightUp() { isTurningRight = false; }
}
