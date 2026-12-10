using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
public class MAN_LevelSelector : MonoBehaviour
{
    [SerializeField] private int levelNumber;
    private Button button;
    Image buttonimage;
    [SerializeField] Sprite lockedSprite;
    [SerializeField] Sprite unlockedSprite;

    private void Awake()
    {
        button = GetComponent<Button>();
        buttonimage = GetComponent<Image>();
    }

    private void Start()
    {
        UpdateButton();

        button.onClick.AddListener(LoadLevel);
    }

    private void UpdateButton()
    {
        int unlockedLevel = MAN_LevelProgress.GetUnlockedLevel();

        bool isUnlocked = levelNumber <= unlockedLevel;

        button.interactable = isUnlocked;

        if (isUnlocked)
        {
            buttonimage.sprite = unlockedSprite;
        }
        else
        {
            buttonimage.sprite = lockedSprite;
        }
    }

    private void LoadLevel()
    {
        if (levelNumber <= MAN_LevelProgress.GetUnlockedLevel())
        {
            string sceneName = "SCE_Level" + levelNumber;
            SceneManager.LoadScene(sceneName);
        }
    }
}
