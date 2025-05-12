using UnityEngine;
using System.Collections.Generic;

public class Hellephant : MonoBehaviour {
    public bool Active = false;
    public float speed=2f;
    public float health=300f;
    public float damage=0.3f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        {
                Action.Animation("0",gameObject);
                Action.NavigateTo("Player.x","Player.z","this.speed",gameObject,scopeList);
        }
        if(Condition.Compare("Player.health<0",scopeList)){
                Action.Animation("1",gameObject);
                Action.Edit("this.speed","0",scopeList);
        }
        if(Condition.Collision("Bullet",gameObject)){
                Action.Edit("this.health","this.health-Bullet.damage",scopeList);
                Action.PlaySound("HellephantHurt",gameObject);
        }
        if(Condition.Compare("this.health<=0",scopeList)){
                Action.Edit("Player.score","Player.score+50",scopeList);
                Action.Spawn("HellephantDead", gameObject);
                Action.Delete(gameObject);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"NavigateTo(Player.x,Player.z,this.speed);Player.health<0;Edit(this.speed,0);Edit(this.health,this.health-Bullet.damage);this.health<=0;Edit(Player.score,Player.score+50)");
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
        propertyList = Utils.CreateProperties("speed=2;health=300;damage=0.3");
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
