using UnityEngine;
using Cinemachine;
using UnityEditor.Experimental.GraphView;
public class MapTransition : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] PolygonCollider2D mapBoundry;
    CinemachineConfiner confiner;
    [SerializeField] Direction direction;
    [SerializeField] float distance;
    enum Direction { up,down, left, right };
    private void Awake()
    {
        confiner = FindObjectOfType<CinemachineConfiner>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            confiner.m_BoundingShape2D = mapBoundry;
            UpdatePlayerPosition(collision.gameObject);
        }
    }
    private void UpdatePlayerPosition(GameObject player)
    {
        Vector3 playerPosition = player.transform.position;
        switch (direction)
        {
            case Direction.up:
                playerPosition.y += distance;
                break;
            case Direction.down:
                playerPosition.y -= distance;
                break;
            case Direction.left:
                playerPosition.x += distance;
                break;
            case Direction.right:
                playerPosition.x -= distance;
                break;
        }
        player.transform.position = playerPosition;
    }
}
