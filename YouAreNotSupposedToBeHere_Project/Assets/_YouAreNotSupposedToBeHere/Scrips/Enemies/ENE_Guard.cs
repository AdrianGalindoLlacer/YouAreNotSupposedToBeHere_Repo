using UnityEngine;
using static UnityEngine.UI.Image;

public class ENE_Guard : MonoBehaviour
{
    [Header("Sound and animation Management")]
    [Tooltip("Referencia al controlador encargado de gestionar los sonidos del guardia.")]
    private MAN_GuardSoundController soundC;

    [Tooltip("Activa o desactiva la reproducción de sonidos del guardia.")]
    [SerializeField] private bool soundenabled;

    [Tooltip("Indica si el guardia está ejecutando una animación que controla los sonidos.")]
    private bool animationSenable;

    [Tooltip("Controlador de animaciones del guardia.")]
    Animator anim;

    [Header("Movement and behavior")]
    [Tooltip("Velocidad a la que se desplaza el guardia.")]
    [SerializeField] float speed = 4f;

    [Tooltip("Velocidad de rotación del guardia al orientarse hacia un objetivo.")]
    [SerializeField] float Rotate = 2f;

    [Tooltip("Activa o desactiva el comportamiento de patrulla del guardia.")]
    [SerializeField] bool patrol = false;

    [Tooltip("Activa o desactiva el comportamiento de persecución del robot.")]
    [SerializeField] bool chase = false;

    [Tooltip("Indica si el guardia está transportando un robot hacia el estante.")]
    [SerializeField] bool Hold = false;

    [Tooltip("Bloquea o permite el movimiento y comportamiento del guardia.")]
    [SerializeField] bool Block = false;

    [Tooltip("Guarda el estado inicial de patrulla para restaurarlo cuando el guardia regrese a su posición.")]
    private bool patrolstate;

    [Tooltip("Dirección hacia la que debe orientarse el guardia para alcanzar su objetivo.")]
    private Vector3 direccion;

    [Header("References")]
    [Tooltip("Referencia al objeto del robot que el guardia sostiene en sus manos.")]
    [SerializeField] GameObject RobotHold;

    [Tooltip("Referencia al robot que el guardia debe perseguir cuando se activa la persecución.")]
    private GameObject RobotTarget;

    [Tooltip("Referencia al objeto del estante donde el guardia dejará el robot.")]
    private GameObject RobotStand;

    [Tooltip("Referencia al robot que se encuentra colocado en el estante.")]
    [SerializeField] GameObject StandRobot;

    [Tooltip("Objeto que representa el rango de detección o daño del guardia.")]
    [SerializeField] GameObject Vision;

    [Tooltip("Referencia a la posición de origen del robot, utilizada para recolocarlo.")]
    private GameObject ROrigin;

    [Tooltip("Referencia a la posición inicial del guardia, a la que regresará después de completar su comportamiento.")]
    [SerializeField] GameObject GOrigin;

    [Tooltip("Componente del robot objetivo utilizado para consultar y modificar sus estados.")]
    private SOB_Robot Target;

    private void Awake()
    {
        soundC = FindFirstObjectByType<MAN_GuardSoundController>();
        RobotStand = FindFirstObjectByType<LOC_Shelf>().gameObject;
        //StandRobot = RobotStand;
        ROrigin = FindFirstObjectByType<LOC_ROrigin>().gameObject;
        RobotTarget = FindFirstObjectByType<SOB_Robot>().gameObject;
        anim = GetComponent<Animator>();
        Target = RobotTarget.GetComponent<SOB_Robot>();
        patrolstate = patrol;
    }

    private void Update()
    {
        if (!soundenabled)
        {
            soundC.StopSound();
        }
        if (Block) return;
        if (Target.sound)
        {
            direccion = RobotTarget.transform.position - transform.position;
            Quaternion rotacionObj = Quaternion.LookRotation(direccion);
            if (soundenabled && !animationSenable)
            {
                soundC.playWalk();
            }
            anim.SetBool("Walk", true);
            patrol = false;
            chase = true;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotacionObj, Rotate * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, RobotTarget.transform.position, speed * Time.deltaTime);

        }
        else if (Hold)
        {
            direccion = RobotStand.transform.position - transform.position;
            Quaternion rotacionObj = Quaternion.LookRotation(direccion);
            if (soundenabled && !animationSenable)
            {
                soundC.playWalk();
            }
            anim.SetBool("Walk", true);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotacionObj, Rotate * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, RobotStand.transform.position, speed * Time.deltaTime);
        }
        else if (patrol)
        {
            if (soundenabled && !animationSenable)
            {
                soundC.playWalk();
            }
            //logica de patrulla
            anim.SetBool("Walk", true);
        }
        else
        {
            direccion = GOrigin.transform.position - transform.position;
            Quaternion rotacionObj = Quaternion.LookRotation(direccion);
            if (transform.position == GOrigin.transform.position)
            {
                soundC.StopSound();
                anim.SetBool("Walk", false);
                patrol = patrolstate;
                soundenabled = true;
                Vision.SetActive(true);
                return;
            }
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotacionObj, Rotate * Time.deltaTime);
            if (soundenabled && !animationSenable)
            {
                soundC.playWalk();
            }
            transform.position = Vector3.MoveTowards(transform.position, GOrigin.transform.position, speed * Time.deltaTime);
            anim.SetBool("Walk", true);
        }
    }
    private void Pick()
    {
        soundenabled = true;
        soundC.playGrab();
        animationSenable = false;
        Target.sound = false;
        RobotHold.SetActive(true);
        RobotTarget.transform.position = ROrigin.transform.position;
    }

    private void Lay()
    {
        soundenabled = true;
        soundC.playLay();
        animationSenable = false;
        RobotHold.SetActive(false);
        StandRobot.SetActive(true);
        Hold = false;
    }

    void Blocked()
    {
        if (Block)
        {
            Block = false;
            return;
        }
        else
        {
            Block = true;
            return;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Robot") && patrol)
        {
            Blocked();
            anim.SetBool("Walk", false);
            soundenabled = false;
            animationSenable = true;
            patrol = false;
            Vision.SetActive(false);
            anim.SetTrigger("Trip");
        }
        else if (collision.gameObject.CompareTag("Stand") && Hold)
        {
            Blocked();
            anim.SetBool("Walk", false);
            soundenabled = false;
            animationSenable = true;
            anim.SetTrigger("Lay");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Robot") && chase)
        {
            anim.SetBool("Walk", false);
            soundenabled = false;
            animationSenable = true;
            Blocked();
            Vision.SetActive(false);
            anim.SetTrigger("Pick");
            Hold = true;
            chase = false;
        }
    }
}
