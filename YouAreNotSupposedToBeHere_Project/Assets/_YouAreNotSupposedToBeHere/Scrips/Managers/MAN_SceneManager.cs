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
    [Tooltip("Referencia al objeto del menú de pausa que se activa al pausar el juego.")]
    [SerializeField] GameObject PauseMenu;

    [Tooltip("Referencia a la interfaz principal del juego que se oculta al pausar.")]
    [SerializeField] GameObject UI;

    [Tooltip("Indica si el juego se encuentra actualmente pausado.")]
    private bool Paused = false;

    [Tooltip("Nombre de la escena del menú principal a la que se accede al salir.")]
    private string exit = "SCE_Menu";

    [Header("Referencias Players")]
    [Tooltip("Referencia al GameObject del jugador 1.")]
    private GameObject Player1;

    [Tooltip("Referencia al GameObject del jugador 2.")]
    private GameObject Player2;

    [Tooltip("Referencia al componente de control del jugador 1.")]
    private PSC_PlayerController1 P1Controller;

    [Tooltip("Referencia al componente de control del jugador 2.")]
    private PSC_PlayerController2 P2Controller;

    [Tooltip("Referencia al componente de disparo del jugador 1.")]
    private PSC_PlayerShoot1 P1Shoot;

    [Tooltip("Referencia al componente de disparo del jugador 2.")]
    private PSC_PlayerShoot2 P2Shoot;

    [Header("GameOver")]
    [Tooltip("CanvasGroup encargado de controlar la visibilidad y la interacción de la pantalla de Game Over.")]
    [SerializeField] CanvasGroup GameoverCanva;

    [Tooltip("Tiempo que tarda la pantalla de Game Over en aparecer completamente mediante el fundido.")]
    [SerializeField] float GameFadeIn = 1f;

    [Tooltip("Tiempo que permanece visible la pantalla de Game Over antes de reiniciar la escena.")]
    [SerializeField] float GameOverDuration = 1f;

    [Tooltip("Contador del tiempo transcurrido durante el fundido de entrada de Game Over.")]
    private float GOtime = 0f;

    [Tooltip("Contador del tiempo que permanece activa la pantalla de Game Over.")]
    private float GOduration = 0f;

    [Tooltip("Cuenta el número de jugadores que han entrado en la zona de finalización.")]
    private int count;

    [Header("Restart")]
    [Tooltip("Referencia al botón que permite reiniciar la partida.")]
    [SerializeField] GameObject RestartButton;

    [Tooltip("Cantidad de munición necesaria para permitir el reinicio de la partida.")]
    [SerializeField] int SIP = 0;

    [Tooltip("Copia del valor SIP utilizada para comprobar si se cumplen las condiciones para mostrar el botón de reinicio.")]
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
        P1Controller.Block = true;
        P2Controller.Block = true;

        P1Controller.enabled = false;
        P2Controller.enabled = false;

        P1Shoot.enabled = false;
        P2Shoot.enabled = false;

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
