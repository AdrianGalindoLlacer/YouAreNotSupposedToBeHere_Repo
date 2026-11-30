using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_P1 : MonoBehaviour
{
    private PSC_PlayerShoot1 PShoot;
    private PSC_PlayerController1 PControl;
    [SerializeField] Image Frame;
    [SerializeField] Sprite RobotSprite;
    [SerializeField] Sprite[] RobotWalk;
    [SerializeField] float framerate = 1;
    private float timer;
    private int currentFrame;

    private void Awake()
    {
        PShoot = GetComponent<PSC_PlayerShoot1>();
        PControl = GetComponent<PSC_PlayerController1>();
    }


    private void Update()
    {
        if (!PShoot.HoldRobot)
            Frame.color = Color.gray;
        else
        {
            Frame.color = Color.white;
        }
        if (!PShoot.WalkRobot)
        {
            Frame.sprite = RobotSprite;
        }
        if (PShoot.WalkRobot)
        {
            timer += Time.deltaTime;
            float frameDuration = 1f / framerate;

            if (timer >= frameDuration)
            {
                timer -= frameDuration;
                currentFrame++;

                if (currentFrame >= RobotWalk.Length) currentFrame = 0;
            }
            Frame.sprite = RobotWalk[currentFrame];
        }
    }
}