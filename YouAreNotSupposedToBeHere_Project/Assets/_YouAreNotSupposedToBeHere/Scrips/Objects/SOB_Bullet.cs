using UnityEngine;

public class SOB_Bullet : MonoBehaviour
{
    private MAN_BulletSoundController soundC;
    [SerializeField] float speed = 3f;
    private MAN_Health Health;
    private MAN_SceneManager Manager;
    private MAN_RestartOption points;
    public bool Move = false;
    //public ImpactBurstQuad impactRobot;
    //public GameObject impactButton;

    private void Awake()
    {
        soundC = FindFirstObjectByType<MAN_BulletSoundController>();
        Health = FindFirstObjectByType<MAN_Health>();
        Manager = FindFirstObjectByType<MAN_SceneManager>();
        points = FindFirstObjectByType<MAN_RestartOption>();
    }

    private void Update()
    {
            transform.Translate(speed * Time.deltaTime * Vector3.forward);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Wall") || other.gameObject.CompareTag("Obstacle"))
        {
                soundC.playImpact();
            gameObject.SetActive(false);
            points.currentSIP++;

        }
        if (other.gameObject.CompareTag("Buttons"))
        {
            soundC.playImpact();
            gameObject.SetActive(false);
            //Instantiate(impactButton, transform.position + Vector3.up, Quaternion.identity);
        }
        if (other.gameObject.CompareTag("Robot"))
        {
            soundC.playImpact();
            gameObject.SetActive(false);
            //Instantiate(impactRobot, transform.position + Vector3.up, Quaternion.identity);

        }
        if (other.gameObject.CompareTag("Guard"))
        {
            Health.Health = 0;
            soundC.playImpact();
            Manager.gameover();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            soundC.playImpact();
            gameObject.SetActive(false);
        }

    }
}
