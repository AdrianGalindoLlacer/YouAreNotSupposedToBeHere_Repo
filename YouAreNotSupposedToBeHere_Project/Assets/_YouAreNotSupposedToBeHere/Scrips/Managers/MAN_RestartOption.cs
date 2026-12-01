using UnityEngine;

public class MAN_RestartOption : MonoBehaviour
{

    private PSC_PlayerShoot2 PS;

    [Header("Restart")]
    [Tooltip("Referencia al botón que permite reiniciar la partida.")]
    [SerializeField] GameObject RestartButton;

    [Tooltip("Cantidad de errores permitidos antes de mostrar el botón de reinicio.")]
    [SerializeField] int SIP = 0;

    [Tooltip("cantidad que se actualiza en vivo para comprobar los errores que lleva el jugador")]
    public int currentSIP;

    [Tooltip("Cantidad de lugares y botones que el jugador debe accionar o pisar")]
    [SerializeField] int ChSIP = 0;

    private void Awake()
    {
        PS = FindFirstObjectByType<PSC_PlayerShoot2>();
    }

    private void Update()
    {
        if (currentSIP > SIP)
        {
            RestartButton.SetActive(true);
        }
        if (ChSIP > PS.Ammo)
        {
            RestartButton.SetActive(true);

        }
    }
}
