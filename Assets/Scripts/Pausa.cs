using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Pausa : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    private bool paused = true;
    private void Start()
    {
        pauseMenu.SetActive(false);//asegurar desaativar el menú
        paused = false;
    }
    public void Pause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            DisplayPauseMenu();
        }
    }
    private void DisplayPauseMenu()
    {
       paused = !paused;
       pauseMenu.SetActive(paused);
       Time.timeScale = paused ? 0 : 1;
       
    }
}
