using UnityEngine;
using UnityEngine.UI;

public class BoneCount : MonoBehaviour
{
    [SerializeField] private Text text;

    void Update()
    {
        GameObject player = GameObject.FindWithTag("Player");

        text.text = $"x {player.GetComponent<CharacterControl>().boneCount}";
    }
}
