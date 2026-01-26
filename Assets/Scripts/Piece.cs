using UnityEngine;

public class Piece : MonoBehaviour
{
    public Vector2Int boardPos;
    bool selected;

    void OnMouseDown()
    {
        selected = true;
    }

    void Update()
    {
        if (!selected) return;

        Vector2Int dir = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.W)) dir = Vector2Int.up;
        if (Input.GetKeyDown(KeyCode.S)) dir = Vector2Int.down;
        if (Input.GetKeyDown(KeyCode.A)) dir = Vector2Int.left;
        if (Input.GetKeyDown(KeyCode.D)) dir = Vector2Int.right;

        if (dir != Vector2Int.zero)
        {
            BoardManager.Instance.MovePiece(this, dir);
        }
    }
}