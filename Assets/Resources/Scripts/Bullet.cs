using UnityEngine;
using System.Collections.Generic;

public class Bullet : MonoBehaviour {
    public bool Active = false;
    public float speed=20f;
    public float damage=10f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        {
                Action.Move("this.ry","this.speed",gameObject,scopeList);
        }
        if(Condition.Collision("Hellephant",gameObject)){
                Action.Delete(gameObject);
        }
        if(Condition.Collision("ZomBear",gameObject)){
                Action.Delete(gameObject);
        }
        if(Condition.Collision("ZomBunny",gameObject)){
                Action.Delete(gameObject);
        }
        if(Condition.Collision("Obstacle",gameObject)){
                Action.Delete(gameObject);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Move(this.ry,this.speed)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public Dictionary<string, HashSet<GameObject>> TagCollisions = new Dictionary<string, HashSet<GameObject>>();
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Untagged")) TagCollisions["Untagged"].Add(other.gameObject);
        if (other.CompareTag("Respawn")) TagCollisions["Respawn"].Add(other.gameObject);
        if (other.CompareTag("Finish")) TagCollisions["Finish"].Add(other.gameObject);
        if (other.CompareTag("EditorOnly")) TagCollisions["EditorOnly"].Add(other.gameObject);
        if (other.CompareTag("MainCamera")) TagCollisions["MainCamera"].Add(other.gameObject);
        if (other.CompareTag("Player")) TagCollisions["Player"].Add(other.gameObject);
        if (other.CompareTag("GameController")) TagCollisions["GameController"].Add(other.gameObject);
        if (other.CompareTag("Canvas")) TagCollisions["Canvas"].Add(other.gameObject);
        if (other.CompareTag("Bullet")) TagCollisions["Bullet"].Add(other.gameObject);
        if (other.CompareTag("ZomBunny")) TagCollisions["ZomBunny"].Add(other.gameObject);
        if (other.CompareTag("ZomBear")) TagCollisions["ZomBear"].Add(other.gameObject);
        if (other.CompareTag("Hellephant")) TagCollisions["Hellephant"].Add(other.gameObject);
        if (other.CompareTag("Obstacle")) TagCollisions["Obstacle"].Add(other.gameObject);
    }
    void OnTriggerExit(Collider other) {
        if (other.CompareTag("Untagged")) TagCollisions["Untagged"].Remove(other.gameObject);
        if (other.CompareTag("Respawn")) TagCollisions["Respawn"].Remove(other.gameObject);
        if (other.CompareTag("Finish")) TagCollisions["Finish"].Remove(other.gameObject);
        if (other.CompareTag("EditorOnly")) TagCollisions["EditorOnly"].Remove(other.gameObject);
        if (other.CompareTag("MainCamera")) TagCollisions["MainCamera"].Remove(other.gameObject);
        if (other.CompareTag("Player")) TagCollisions["Player"].Remove(other.gameObject);
        if (other.CompareTag("GameController")) TagCollisions["GameController"].Remove(other.gameObject);
        if (other.CompareTag("Canvas")) TagCollisions["Canvas"].Remove(other.gameObject);
        if (other.CompareTag("Bullet")) TagCollisions["Bullet"].Remove(other.gameObject);
        if (other.CompareTag("ZomBunny")) TagCollisions["ZomBunny"].Remove(other.gameObject);
        if (other.CompareTag("ZomBear")) TagCollisions["ZomBear"].Remove(other.gameObject);
        if (other.CompareTag("Hellephant")) TagCollisions["Hellephant"].Remove(other.gameObject);
        if (other.CompareTag("Obstacle")) TagCollisions["Obstacle"].Remove(other.gameObject);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("speed=20;damage=10");
        TagCollisions["Untagged"] = new HashSet<GameObject>();
        TagCollisions["Respawn"] = new HashSet<GameObject>();
        TagCollisions["Finish"] = new HashSet<GameObject>();
        TagCollisions["EditorOnly"] = new HashSet<GameObject>();
        TagCollisions["MainCamera"] = new HashSet<GameObject>();
        TagCollisions["Player"] = new HashSet<GameObject>();
        TagCollisions["GameController"] = new HashSet<GameObject>();
        TagCollisions["Canvas"] = new HashSet<GameObject>();
        TagCollisions["Bullet"] = new HashSet<GameObject>();
        TagCollisions["ZomBunny"] = new HashSet<GameObject>();
        TagCollisions["ZomBear"] = new HashSet<GameObject>();
        TagCollisions["Hellephant"] = new HashSet<GameObject>();
        TagCollisions["Obstacle"] = new HashSet<GameObject>();
    }
}
