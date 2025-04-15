using UnityEngine;

namespace CompleteProject
{
    public class HellephantSpawnerScript : MonoBehaviour
    {
        public GameObject player;               // Reference to the player's position.
        public PlayerScript playerHealth;       // Reference to the player's heatlh.
        public GameObject hellephant;                // The enemy prefab to be spawned.
        float spawnTime = 3f;            // How long between each spawn.
        Transform spawnPoint;            //The spawn point this enemy can spawn from.

        void Awake()
        {
            // Set up the references.
            player = GameObject.FindGameObjectWithTag("Player");
            playerHealth = player.GetComponent<PlayerScript>();
            spawnPoint = transform;
        }

        void Start ()
        {
            // Call the Spawn function after a delay of the spawnTime and then continue to call after the same amount of time.
            InvokeRepeating ("Spawn", spawnTime, spawnTime);
        }


        void Spawn ()
        {
            // If the player has no health left...
            if(playerHealth.currentHealth <= 0f)
            {
                // ... exit the function.
                return;
            }

            // Create an instance of the enemy prefab at the randomly selected spawn point's position and rotation.
            Instantiate (hellephant, spawnPoint.position, spawnPoint.rotation);
        }
    }
}