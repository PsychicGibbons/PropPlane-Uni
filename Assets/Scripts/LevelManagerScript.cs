using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManagerScript : MonoBehaviour
{
    private int checkpointsTotal;
    [SerializeField] private List<GameObject> checkpoints = new List<GameObject>();
    private int checkpointsCollected = 0;
    [SerializeField] private List<GameObject> targets = new List<GameObject>();
    private int targetsCollected;
    private float elapsedTime = 0f;
    [SerializeField] private TMP_Text timer;
    [SerializeField] private TMP_Text targetText;
    [SerializeField] private TMP_Text checkpointText;

    public bool finished = false;
    [SerializeField] private Canvas levelDoneCanvas;
    [SerializeField] private Canvas deathCanvas;
    [SerializeField] private TMP_Text canvasText;
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private float SRankTime, ARankTime, BRankTime, CRankTime, DRankTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        checkpointsTotal = checkpoints.Count;
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = checkpoints.Count - 1; i >= 0; i--)
        {
            if (checkpoints[i] == null)
            {
                checkpointsCollected += 1;
                checkpoints.RemoveAt(i);
            }
        }
        for (int i = targets.Count - 1; i >= 0; i--)
        {
            if (targets[i] == null)
            {
                targetsCollected += 1;
                targets.RemoveAt(i);
            }
        }
        if (!finished)
        {
            elapsedTime += Time.deltaTime;
        }
        timer.text = (MathF.Round(elapsedTime*100)/100).ToString(); //round to 2 decimal places
        targetText.text = "Targets hit: " + targetsCollected;
        checkpointText.text = "Checkpoints collected: " + checkpointsCollected;
        if (finished)
        {
            levelDoneCanvas.enabled = true;
            float finalTime = (elapsedTime + ((checkpointsTotal-checkpointsCollected)*2)) - targetsCollected*1f;
            canvasText.text  = "Final Time: " + (MathF.Round(finalTime*100)/100).ToString() + "\n" + (MathF.Round(elapsedTime*100)/100).ToString() + "\n+ " + (checkpointsTotal-checkpointsCollected)*2 + "s (" + (checkpointsTotal-checkpointsCollected) + " checkpoints missed) \n- " + targetsCollected*0.5f + " (" + targetsCollected + " targets hit.)";
            if (finalTime < SRankTime)
            {
                rankText.text = "S";
                StringBuilder levelUnlock = new StringBuilder(PlayerPrefs.GetString("UnlockedLevels"));  //this function, and idea of using stringbuilder found here https://stackoverflow.com/questions/3306568/how-do-i-set-a-character-at-an-index-in-a-string-in-c
                levelUnlock[SceneManager.GetActiveScene().buildIndex] = '1';
                PlayerPrefs.SetString("UnlockedLevels", levelUnlock.ToString());
            }
            else if (finalTime < ARankTime)
            {
                rankText.text = "A";
                string temp = PlayerPrefs.GetString("UnlockedLevels");
                Debug.Log(temp);
                StringBuilder levelUnlock = new StringBuilder(temp);  //this function, and idea of using stringbuilder found here https://stackoverflow.com/questions/3306568/how-do-i-set-a-character-at-an-index-in-a-string-in-c
                Debug.Log(levelUnlock);
                int currentScene = SceneManager.GetActiveScene().buildIndex;
                levelUnlock[currentScene] = '1';
                PlayerPrefs.SetString("UnlockedLevels", levelUnlock.ToString());
            }
            else if (finalTime < BRankTime)
            {
                rankText.text = "B";
                string temp = PlayerPrefs.GetString("UnlockedLevels");
                Debug.Log(temp);
                StringBuilder levelUnlock = new StringBuilder(temp);  //this function, and idea of using stringbuilder found here https://stackoverflow.com/questions/3306568/how-do-i-set-a-character-at-an-index-in-a-string-in-c
                Debug.Log(levelUnlock);
                int currentScene = SceneManager.GetActiveScene().buildIndex;
                levelUnlock[currentScene] = '1';
                PlayerPrefs.SetString("UnlockedLevels", levelUnlock.ToString());
            }
            else if (finalTime < CRankTime)
            {
                rankText.text = "C";
            }
            else if (finalTime < DRankTime)
            {
                rankText.text = "D";
            }
            else
            {
                rankText.text = "F";
            }
        }
    }
    public void RetryButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void MainMenuButton()
    {
        SceneManager.LoadScene(0);
    }
    public void Death()
    {
        Invoke("OpenDeathCanvas", 0.8f);
    }
    private void OpenDeathCanvas()
    {
        deathCanvas.enabled = true;
    }
}
