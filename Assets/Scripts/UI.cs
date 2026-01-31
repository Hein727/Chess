using UnityEngine;
using System.Collections;

public class UI : MonoBehaviour
{
    public GameObject changeUIPrefab; // 已經在場景中但隱藏的第二個UI
    public float countdowntime = 3f;

    void Start()
    {
        Destroy(gameObject, countdowntime);

    }



    
    
}