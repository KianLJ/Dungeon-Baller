using UnityEngine;

public class RoomDetection : MonoBehaviour
{
    [SerializeField] private EnemySpawner enemySpawner;
    private Camera _camera;
    private RoomSwitch roomSwitch;

    private void Awake()
    {
        //Initialising some variables
        _camera = FindFirstObjectByType<Camera>();
        roomSwitch = _camera.GetComponent<RoomSwitch>();
        enemySpawner = this.GetComponent<EnemySpawner>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //If the player is found, begin spawning
        if (other.CompareTag("Player"))
        {
            //roomSwitch.targetPosition = transform.position;
            enemySpawner.playerInRoom = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        //Stop spawning if the player somehow exits the room (Not using anymore)
        if (other.CompareTag("Player"))
        {
            enemySpawner.playerInRoom = false;
            enemySpawner.timer = 0f;    
        }
        
    }
}
