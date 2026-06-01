using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class RoomManager : MonoBehaviour
{
    public Material[] roomMaterials;
    private int currentRoom = 0;

    void Start()
    {
        LoadRoom(0);
    }

    void Update()
    {
        // Press M for Main Menu
        if (Keyboard.current.mKey.wasPressedThisFrame)
            SceneManager.LoadScene("MainMenuScene");
        
        // Press C for Campus Tour    
        if (Keyboard.current.cKey.wasPressedThisFrame)
            SceneManager.LoadScene("CustomCampusTourScene");
    }

    public void GoToRoom(int roomIndex)
    {
        currentRoom = roomIndex;
        LoadRoom(currentRoom);
    }

    void LoadRoom(int index)
    {
        RenderSettings.skybox = roomMaterials[index];
        DynamicGI.UpdateEnvironment();
    }
}