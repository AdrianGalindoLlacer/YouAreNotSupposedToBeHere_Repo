using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.GraphView.GraphView;

public class MAN_SceneManager : MonoBehaviour
{
    [Header("Pause")]
    [SerializeField] GameObject PauseMenu;
    [SerializeField] GameObject UI;
    private bool Paused = false;
    private string exit = "SCE_Menu";

    [Header("Referencias Players")]
    private GameObject Player1;
    private GameObject Player2;
    private PSC_PlayerController1 P1Controller;
    private PSC_PlayerController2 P2Controller;
    private PSC_PlayerShoot1 P1Shoot;
    private PSC_PlayerShoot2 P2Shoot;

    [Header("GameOver")]
    [SerializeField] CanvasGroup GameoverCanva;
    [SerializeField] float GameFadeIn = 1f;
    [SerializeField] float GameOverDuration = 1f;
    private float GOtime = 0f;
    private float GOduration = 0f;
    private int count;

    [Header("Restart")]
    [SerializeField] GameObject RestartButton;
    [SerializeField] int SIP = 0;
    private int currentSIP = 0;

    private void Awake()
    {
        currentSIP = SIP;
        Player1 = FindFirstObjectByType<PSC_PlayerController1>().gameObject;
        Player2 = FindFirstObjectByType<PSC_PlayerController2>().gameObject;
        P1Controller = Player1.GetComponent<PSC_PlayerController1>();
        P2Controller = Player2.GetComponent<PSC_PlayerController2>();
        P1Shoot = Player1.GetComponent<PSC_PlayerShoot1>();
        P2Shoot = Player2.GetComponent<PSC_PlayerShoot2>();
    }

    private void Update()
    {
        if (currentSIP > P2Shoot.Ammo)
        {
            RestartButton.SetActive(false);
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }
        else
        {
            RestartButton.SetActive(true);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void Restart()
    {
        Scene Actual = SceneManager.GetActiveScene();
        SceneManager.LoadScene(Actual.name);
        Time.timeScale = 1;
        P1Controller.enabled = true;
        P2Controller.enabled = true;
    }
    public void NextScene()
    {
        Scene Actual = SceneManager.GetActiveScene();
        int NextIndex = Actual.buildIndex + 1;
        SceneManager.LoadScene(NextIndex);
    }

    public void Pause()
    {
        PauseMenu.SetActive(true);
        UI.SetActive(false);
        Time.timeScale = 0;
        P1Controller.enabled = false;
        P2Controller.enabled = false;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        Paused = true;
    }

    public void gameover()
    {
        P1Controller.Block = false;
        P2Controller.Block = false;
        P1Controller.enabled = false;
        P2Controller.enabled = false;
        StartCoroutine(GameOverFade());
    }

    private IEnumerator GameOverFade()
    {
        GameoverCanva.interactable = true;
        GameoverCanva.blocksRaycasts = true;


        while (GOtime < GameFadeIn)
        {
            GOtime += Time.deltaTime;
            GameoverCanva.alpha = Mathf.Clamp01(GOtime / GameFadeIn);
            yield return null;
        }
        while (GOduration < GameOverDuration)
        {
            GOduration += Time.deltaTime;
            yield return null;
        }
        Restart();
    }

    public void Resume()
    {
        PauseMenu.SetActive(false);
        UI.SetActive(true);
        Time.timeScale = 1;
        P1Controller.enabled = true;
        P2Controller.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Paused = false;
    }

    public void Exit()
    {
        SceneManager.LoadScene(exit);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            count++;
            if (count == 2 && P1Shoot.HoldRobot)
            {
                NextScene();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            count--;
            if(count <= 0)
            {
                count = 0;
            }
        }
    }
    #region Input Methods
    public void OnPause(InputAction.CallbackContext context)
    {
        if (!Paused) Pause();
        else Resume();
    }
    #endregion
}
