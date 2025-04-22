using UnityEngine;
using System.Collections.Generic;

public class Bullet : MonoBehaviour {
    public bool Active = true;
    void FixedUpdate(){
        if(Condition.Collision("Hellephant",gameObject)){
                Action.Delete(gameObject);
        }
    }
    void Start() {
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public Dictionary<string,bool> Tags = new Dictionary<string,bool>{{"Hellephant", false }};
    void OnTriggerEnter (Collider other) {
        if (other.CompareTag("Hellephant")) Tags["Hellephant"]=true;
    }
    void OnTriggerExit (Collider other) {
        if (other.CompareTag("Hellephant")) Tags["Hellephant"]=false;
    }
}
