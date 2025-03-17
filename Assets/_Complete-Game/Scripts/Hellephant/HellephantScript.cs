using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CompleteProject
{
    public class HellephantScript : MonoBehaviour
    {
        //General
        GameObject player;               
        PlayerScript playerHealth;      
        UnityEngine.AI.NavMeshAgent nav;
        Animator anim;
        AudioSource hellephantAudio;
        ParticleSystem hitParticles;
        CapsuleCollider capsuleCollider;

        //Attack
        public float timeBetweenAttacks = 0.5f;
        float timer;
        public int attackDamage = 30;                                                  
        bool playerInRange;                                     

        //Health
        public int startingHealth = 300;            
        public int currentHealth;                  
        public float sinkSpeed = 2.5f;             
        public int scoreValue = 50;                 
        public AudioClip deathClip;
        bool isDead;
        bool isSinking;                        


        void Awake()
        {
            player = GameObject.FindGameObjectWithTag("Player");
            playerHealth = player.GetComponent<PlayerScript>();
            nav = GetComponent<UnityEngine.AI.NavMeshAgent>();
            anim = GetComponent<Animator>();
            hellephantAudio = GetComponent<AudioSource>();
            hitParticles = GetComponentInChildren<ParticleSystem>();
            capsuleCollider = GetComponent<CapsuleCollider>();

            currentHealth = startingHealth; // Setting the current health when the enemy first spawns.
        }


        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == player)
            {
                playerInRange = true;
            }
        }


        void OnTriggerExit(Collider other)
        {
            if (other.gameObject == player)
            {
                playerInRange = false;
            }
        }


        void Update()
        {
            timer += Time.deltaTime;

            //En JSON no ataca, por colision resta desde player
            if (timer >= timeBetweenAttacks && playerInRange && currentHealth > 0)
            {
                Attack();
            }

            //En JSON creo que lo ignoro
            if (playerHealth.currentHealth <= 0)
            {
                anim.SetTrigger("PlayerDead");
            }

            if (isSinking)
            {
                transform.Translate(-Vector3.up * sinkSpeed * Time.deltaTime);
            }

            if (currentHealth > 0 && playerHealth.currentHealth > 0)
            {
                nav.SetDestination(player.transform.position);
            }

            else if (currentHealth <= 0 || playerHealth.currentHealth <= 0) 
            {
                nav.enabled = false;
            }
        }

        void Attack()
        {
            timer = 0f;

            if (playerHealth.currentHealth > 0)
            {
                playerHealth.TakeDamage(attackDamage);
            }
        }

        public void TakeDamage(int amount, Vector3 hitPoint)
        {
            if (isDead)
                return;

            hellephantAudio.Play();

            currentHealth -= amount;

            hitParticles.transform.position = hitPoint;
            hitParticles.Play();

            if (currentHealth <= 0)
            {
                Death();
            }
        }


        void Death()
        {
            isDead = true;
            capsuleCollider.isTrigger = true;

            anim.SetTrigger("Dead");

            // Change the audio clip of the audio source to the death clip and play it (this will stop the hurt clip playing).
            hellephantAudio.clip = deathClip;
            hellephantAudio.Play();
        }


        public void StartSinking()
        {
            GetComponent<UnityEngine.AI.NavMeshAgent>().enabled = false;
            GetComponent<Rigidbody>().isKinematic = true; //Make the rigidbody kinematic (since we use Translate to sink the enemy).
            isSinking = true;

            ScoreManager.score += scoreValue;

            Destroy(gameObject, 2f);
        }
    }
}