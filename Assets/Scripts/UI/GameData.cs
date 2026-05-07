using UnityEngine;
using Unity.Properties;
using System; // Thêm dòng này

public class GameData : MonoBehaviour
{
    public static GameData instance;
    public static event Action OnScoreChanged; // Sự kiện thông báo thay đổi điểm

    [SerializeField] private int m_Score;

    [CreateProperty]
    public int Score
    {
        get => m_Score;
        set
        {
            m_Score = value;
            OnScoreChanged?.Invoke(); // Kích hoạt sự kiện khi điểm thay đổi
        }
    }

    private void Awake()
    {
        if (instance == null) instance = this;
    }
}