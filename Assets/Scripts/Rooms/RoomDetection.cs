using UnityEngine;

public class RoomDetection : MonoBehaviour
{
    [SerializeField] private EnemySpawner enemySpawner;
    private Camera _camera;
    private RoomSwitch roomSwitch;

    private void Awake()
    {
        _camera = FindFirstObjectByType<Camera>();
        roomSwitch = _camera.GetComponent<RoomSwitch>();
        enemySpawner = this.GetComponent<EnemySpawner>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //roomSwitch.targetPosition = transform.position;
            enemySpawner.playerInRoom = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemySpawner.playerInRoom = false;
            enemySpawner.timer = 0f;    
        }
        
    }
}
