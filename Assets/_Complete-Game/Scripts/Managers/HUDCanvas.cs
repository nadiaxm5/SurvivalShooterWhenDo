using UnityEngine;

namespace CompleteProject
{
    public class HUDCanvas : MonoBehaviour
    {
        public PlayerScript playerHealth;       // Reference to the player's health.


        Animator anim;                          // Reference to the animator component.
        GameObject player;                          // Reference to the player GameObject.


        void Awake ()
        {
            // Set up the reference.
            anim = GetComponent <Animator> ();
            player = GameObject.FindGameObjectWithTag("Player");
            playerHealth = player.GetComponent<PlayerScript>();
        }


        void Update ()
        {
            // If the player has run out of health...
            if(playerHealth.currentHealth <= 0)
            {
                // ... tell the animator the game is over.
                anim.SetTrigger ("GameOver");
            }
        }
    }
}