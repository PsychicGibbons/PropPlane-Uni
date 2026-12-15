using System.ComponentModel.Design;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{   
    [SerializeField] private GameObject[] levelButtons;
    [SerializeField] private GameObject[] levelBlockedImages;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string levelCheck = PlayerPrefs.GetString("UnlockedLevels", "10000");
        Debug.Log(levelCheck);
        for (int i = 0; i <5; i++)
        {
            if (levelCheck[i].ToString() == "0")
            {
                levelButtons[i].SetActive(false);
                if (levelBlockedImages[i] != null)
                {
                    levelBlockedImages[i].SetActive(true);
                }
            }
        }
        PlayerPrefs.SetString("UnlockedLevels", levelCheck);
        PlayerPrefs.Save();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OpenLevel(int level)
    {
        SceneManager.LoadScene(level);
    }
}
