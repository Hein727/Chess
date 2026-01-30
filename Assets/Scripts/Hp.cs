using UnityEngine;
using UnityEngine.UI;

public class Hp : MonoBehaviour
{
    public RawImage[] rawImages;
    private int amount = 0;

    private void Update()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        amount = player.GetComponent<CharacterControl>().hp;
        switch (amount)
        {
            case 3:
                rawImages[0].enabled = true;
                rawImages[1].enabled = true;
                rawImages[2].enabled = true;
                break;
            case 2:
                rawImages[0].enabled = true;
                rawImages[1].enabled = true;
                rawImages[2].enabled = false;
                break;
            case 1:
                rawImages[0].enabled = true;
                rawImages[1].enabled = false;
                rawImages[2].enabled = false;
                break;
            case 0:
                rawImages[0].enabled = false;
                rawImages[1].enabled = false;
                rawImages[2].enabled = false;
                break;
        }

    }
}
