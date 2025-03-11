using UnityEngine;

namespace CompleteProject
{
    public class HUDCanvas : MonoBehaviour
    {
        public PlayerScript playerScript;       
        Animator anim;                          
        GameObject player;                          

        void Awake ()
        {
            anim = GetComponent <Animator> ();
            player = GameObject.FindGameObjectWithTag("Player");
            playerScript = player.GetComponent<PlayerScript>();
        }

        void Update ()
        {
            if(playerScript.currentHealth <= 0)
            {
                anim.SetTrigger ("GameOver");
            }
        }
    }
}