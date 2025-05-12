using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour {
    public bool Active = true;
    public float move=0f;
    public float speed=5f;
    public float desp=7f;
    public float time=1.0f;
    public float oneTouch=1.0f;
    public float lastHealth=100.0f;
    public float health=100.0f;
    public float score=0f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        {
                Action.Edit("this.move","0",scopeList);
                Action.Animation("0",gameObject);
                Action.Edit("Camera.x","this.x",scopeList);
                Action.Edit("Camera.z","this.z-this.desp",scopeList);
        }
        if(Condition.Keyboard("RightArrow","Press")){
                Action.Edit("this.ry","90",scopeList);
                Action.Move("this.ry","this.speed",gameObject,scopeList);
                Action.Animation("1",gameObject);
        }
        if(Condition.Keyboard("LeftArrow","Press")){
                Action.Edit("this.ry","-90",scopeList);
                Action.Move("this.ry","this.speed",gameObject,scopeList);
                Action.Animation("1",gameObject);
        }
        if(Condition.Keyboard("UpArrow","Press")){
                Action.Edit("this.ry","0",scopeList);
                Action.Move("this.ry","this.speed",gameObject,scopeList);
                Action.Animation("1",gameObject);
        }
        if(Condition.Keyboard("DownArrow","Press")){
                Action.Edit("this.ry","180",scopeList);
                Action.Move("this.ry","this.speed",gameObject,scopeList);
                Action.Animation("1",gameObject);
        }
        if(Condition.Collision("Hellephant",gameObject)){
                Action.Edit("this.health","this.health-Hellephant.damage",scopeList);
                Action.PlaySound("PlayerHurt",gameObject);
        }
        if(Condition.Collision("ZomBear",gameObject)){
                Action.Edit("this.health","this.health-ZomBear.damage",scopeList);
                Action.PlaySound("PlayerHurt",gameObject);
        }
        if(Condition.Collision("ZomBunny",gameObject)){
                Action.Edit("this.health","this.health-ZomBunny.damage",scopeList);
                Action.PlaySound("PlayerHurt",gameObject);
        }
        if(Condition.Compare("this.health<0",scopeList)){
                Action.Edit("GameOver.Active","1",scopeList);
                Action.Edit("BulletSpawner.Active","0",scopeList);
                Action.StopSound("PlayerHurt",gameObject);
                Action.PlaySound("PlayerDeath",gameObject);
                Action.Animation("2",gameObject);
                Action.Edit("this.speed","0",scopeList);
        }
        if(Condition.Compare("this.health==this.lastHealth",scopeList)){
                Action.Edit("DamageCanvas.Active","0",scopeList);
        }
        if(Condition.Compare("this.health<this.lastHealth",scopeList)){
                Action.Edit("DamageCanvas.Active","1",scopeList);
                Action.Edit("this.lastHealth","this.health",scopeList);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.move,0);Edit(Camera.x,this.x);Edit(Camera.z,this.z-this.desp);Edit(this.ry,90);Move(this.ry,this.speed);Edit(this.ry,-90);Edit(this.ry,0);Edit(this.ry,180);Edit(this.health,this.health-Hellephant.damage);Edit(this.health,this.health-ZomBear.damage);Edit(this.health,this.health-ZomBunny.damage);this.health<0;Edit(GameOver.Active,1);Edit(BulletSpawner.Active,0);Edit(this.speed,0);this.health==this.lastHealth;Edit(DamageCanvas.Active,0);this.health<this.lastHealth;Edit(DamageCanvas.Active,1);Edit(this.lastHealth,this.health)");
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
        propertyList = Utils.CreateProperties("move=0;speed=5;desp=7;time=1.0;oneTouch=1.0;lastHealth=100.0;health=100.0;score=0");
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
