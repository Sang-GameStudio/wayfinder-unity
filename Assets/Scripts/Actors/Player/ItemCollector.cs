using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem vật va chạm có mang Tag là "Fruit" không
        if (collision.gameObject.CompareTag("Fruit"))
        {
            // 1. Tăng điểm số trong GameData
            if (GameData.instance != null)
            {
                GameData.instance.Score++;
            }
            else
            {
                Debug.LogWarning("Không tìm thấy GameData instance trong Scene!");
            }

            // 2. Xóa vật phẩm khỏi Scene
            Destroy(collision.gameObject);
            
            // 3. Log để kiểm tra
            Debug.Log($"Đã nhặt trái cây! Điểm hiện tại: {GameData.instance.Score}");
        }
    }
}
