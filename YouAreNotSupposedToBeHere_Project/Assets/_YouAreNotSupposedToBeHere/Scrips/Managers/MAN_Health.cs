using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class MAN_Health : MonoBehaviour
{
    [Header("GameOver")]
    [SerializeField] Sprite[] GOframes;
    [SerializeField] float framerate;
    public bool Dcount = false;
    public float Health = 1f;
    [SerializeField] MAN_SceneManager manager;
    [SerializeField] Image image;
    [SerializeField] Image GO;
    private int currentFrame;
    public float timer;
    private MAN_SoundController soundC;

    [Header("Players")]
    private GameObject Player1;
    private GameObject Player2;
    private PSC_PlayerController1 P1;
    private PSC_PlayerController2 P2;
    private Animator anim1;
    private Animator anim2;

    private void Awake()
    {
        Player1 = FindFirstObjectByType<PSC_PlayerController1>().gameObject;
        Player2 = FindFirstObjectByType<PSC_PlayerController2>().gameObject;
        P1 = Player1.GetComponent<PSC_PlayerController1>();
        P2 = Player2.GetComponent<PSC_PlayerController2>();
        anim1 = Player1.GetComponent<Animator>();
        anim2 = Player2.GetComponent<Animator>();
        manager = GetComponent<MAN_SceneManager>();
    }

    private void Update()
    {
        image.fillAmount = Health;
        if (Health <= 0 && !Dcount)
        {
            Dcount = true;
            anim1.SetTrigger("GameOver");
            anim2.SetTrigger("GameOver");
            soundC.playGO();
            manager.gameover();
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
