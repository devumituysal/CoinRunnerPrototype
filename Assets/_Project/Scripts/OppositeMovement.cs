using UnityEngine;

public class OppositeMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;

    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;
    [SerializeField] private float minY = -4f;
    [SerializeField] private float maxY = 4f;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector3 oppositeDirection = new Vector3(-horizontalInput, -verticalInput, 0f).normalized;

        transform.position += oppositeDirection * moveSpeed * Time.deltaTime;

        ClampPosition();
    }

    private void ClampPosition()
    {
        Vector3 currentPosition = transform.position;

        currentPosition.x = Mathf.Clamp(currentPosition.x, minX, maxX);
        currentPosition.y = Mathf.Clamp(currentPosition.y, minY, maxY);

        transform.position = currentPosition;
    }
}