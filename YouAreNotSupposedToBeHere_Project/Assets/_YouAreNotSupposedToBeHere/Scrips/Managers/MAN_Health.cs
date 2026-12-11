using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class MAN_Health : MonoBehaviour
{
    [Tooltip("Array de sprites que forman la animación de la pantalla de Game Over.")]
    [SerializeField] Sprite[] GOframes;

    [Tooltip("Velocidad de reproducción de la animación de Game Over, expresada en fotogramas por segundo.")]
    [SerializeField] float framerate;

    [Tooltip("Indica si el proceso de Game Over ya se ha iniciado para evitar que se ejecute varias veces.")]
    private bool Dcount = false;

    [Tooltip("Cantidad de vida actual del equipo. Cuando llega a cero o menos, se activa el Game Over.")]
    public float Health = 1f;

    [Tooltip("Referencia al gestor de escenas encargado de ejecutar el proceso de Game Over.")]
    [SerializeField] MAN_SceneManager manager;

    [Tooltip("Imagen de la interfaz que representa la barra de vida del equipo.")]
    [SerializeField] Image image;

    [Tooltip("Imagen de la interfaz utilizada para mostrar la animación de Game Over.")]
    [SerializeField] Image GO;

    [Tooltip("Índice del sprite que se está mostrando actualmente en la animación de Game Over.")]
    private int currentFrame;

    [Tooltip("Temporizador que controla el intervalo de tiempo entre los fotogramas de la animación.")]
    public float timer;

    [Tooltip("Referencia al controlador de sonido encargado de reproducir el efecto de Game Over.")]
    [SerializeField] MAN_SoundController soundC;

    [Header("Players")]

    [Tooltip("Referencia al GameObject del jugador 1.")]
    private GameObject Player1;

    [Tooltip("Referencia al GameObject del jugador 2.")]
    private GameObject Player2;

    [Tooltip("Referencia al componente de control del jugador 1.")]
    private PSC_PlayerController1 P1;

    [Tooltip("Referencia al componente de control del jugador 2.")]
    private PSC_PlayerController2 P2;

    [Tooltip("Referencia al Animator del jugador 1, utilizado para activar su animación de Game Over.")]
    private Animator anim1;

    [Tooltip("Referencia al Animator del jugador 2, utilizado para activar su animación de Game Over.")]
    [SerializeField]private Animator anim2;

    private void Awake()
    {
        Player1 = FindFirstObjectByType<PSC_PlayerController1>().gameObject;
        Player2 = FindFirstObjectByType<PSC_PlayerController2>().gameObject;

        P1 = Player1.GetComponent<PSC_PlayerController1>();
        P2 = Player2.GetComponent<PSC_PlayerController2>();

        anim1 = Player1.GetComponent<Animator>();
        anim2 = Player2.GetComponent<Animator>();
    }

    private void Update()
    {
        image.fillAmount = Health;
        if (Health <= 0)
        {
            if (!Dcount)
            {
                Dcount = true;
                anim1.SetTrigger("GameOver");
                soundC.playGO();
                anim2.SetTrigger("GameOver");
                manager.gameover();
            }
            timer += Time.deltaTime;
            float frameDuration = 1f / framerate;

            if (timer >= frameDuration)
            {
                timer -= frameDuration;
                currentFrame++;

                if (currentFrame >= GOframes.Length) currentFrame = 0;
            }
            GO.sprite = GOframes[currentFrame];
        }
    }

}
