using UnityEngine;
// Cần thêm thư viện này nếu muốn load Scene (Start Game)
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    // Tạo một biến để chứa cái bảng Options
    public GameObject optionsPanel;

    public void OnStartClick()
    {
        Debug.Log("Bắt đầu vào game thực sự!");
        // Code ví dụ để chuyển Scene: 
        // SceneManager.LoadScene("Ten_Scene_Cua_Ban"); 
    }

    public void OnOptionsClick()
    {
        // Bật cái bảng Options lên
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(true);
        }
    }

    public void OnCloseOptionsClick()
    {
        // Tắt cái bảng Options đi
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
        }
    }

    public void OnExitClick()
    {
        Debug.Log("Thoát game!");
        Application.Quit(); // Lệnh này chỉ chạy khi bạn build game ra file .exe
    }
}