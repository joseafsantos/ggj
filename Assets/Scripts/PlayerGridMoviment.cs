using System.Collections;
using UnityEngine;

public class PlayerGridMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;

    private Vector2 currentGridPosition;
    private bool isMoving;

    private GridManager gridManager;

    [System.Obsolete]
    void Start()
    {
        gridManager = FindObjectOfType<GridManager>();

        // Garante alinhamento perfeito ao grid
        currentGridPosition = new Vector2(
            Mathf.Round(transform.position.x),
            Mathf.Round(transform.position.y)
        );

        transform.position = new Vector3(
            currentGridPosition.x,
            currentGridPosition.y,
            0
        );
    }

    void Update()
    {
        if (isMoving) return;

        Vector2 direction = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.W)) direction = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.S)) direction = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.A)) direction = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.D)) direction = Vector2.right;

        if (direction != Vector2.zero)
        {
            Vector2 targetGridPos = currentGridPosition + direction;

            // Usa o GridManager exatamente como ele já existe
            Tile targetTile = gridManager.getTilePosition(targetGridPos);

            if (targetTile != null)
            {
                StartCoroutine(MoveToTile(targetGridPos));
            }
        }
    }

    IEnumerator MoveToTile(Vector2 targetGridPos)
    {
        isMoving = true;

        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(targetGridPos.x, targetGridPos.y, 0);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        transform.position = endPos;
        currentGridPosition = targetGridPos;
        isMoving = false;
    }
}
