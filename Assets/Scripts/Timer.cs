using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 300f;
    public Text textout;

    private void Update()
    {
        if(timeRemaining <= 0)
            SceneManager.LoadScene("GameOver");

        timeRemaining -= Time.deltaTime;

        textout.text = Mathf.Ceil(timeRemaining).ToString();
    }

    public void AddTime(float amount)
    {
        timeRemaining += amount;
    }
}
