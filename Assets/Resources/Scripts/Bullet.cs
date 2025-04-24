using UnityEngine;
using System.Collections.Generic;

public class Bullet : MonoBehaviour {
    public bool Active = true;
    void FixedUpdate(){
        if(Condition.Collision("Hellephant",gameObject)){
                Action.Remove(gameObject);
        }
    }
    void Start() {
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public Dictionary<string, HashSet<GameObject>> TagCollisions = new Dictionary<string, HashSet<GameObject>>();
    void AwakeCollisions() {
        TagCollisions["Hellephant"] = new HashSet<GameObject>();
    }
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Hellephant")) TagCollisions["Hellephant"].Add(other.gameObject);
    }
    void OnTriggerExit(Collider other) {
        if (other.CompareTag("Hellephant")) TagCollisions["Hellephant"].Remove(other.gameObject);
    }
    void Awake() {
        AwakeCollisions();
    }
}
