using UnityEngine;

public class MAN_Finish : MonoBehaviour
{
    private PSC_PlayerShoot1 P1Shoot;
    private int count = 0;
    private MAN_SceneManager Manager;

    private void Awake()
    {
        P1Shoot = FindFirstObjectByType<PSC_PlayerShoot1>();
        Manager = FindFirstObjectByType<MAN_SceneManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            count++;
            if (count == 2 && P1Shoot.HoldRobot)
            {
                Manager.NextScene();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            count--;
            if (count <= 0)
            {
                count = 0;
            }
        }
    }
}
