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
                Action.Edit("this.health","this.health-0.002",scopeList);
        }
        if(Condition.Collision("ZomBear",gameObject)){
                Action.Edit("this.health","this.health-0.001",scopeList);
        }
        if(Condition.Collision("ZomBunny",gameObject)){
                Action.Edit("this.health","this.health-0.001",scopeList);
        }
        if(Condition.Compare("this.health<0",scopeList)){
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
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.move,0);Edit(Camera.x,this.x);Edit(Camera.z,this.z-this.desp);Edit(this.ry,90);Move(this.ry,this.speed);Edit(this.ry,-90);Edit(this.ry,0);Edit(this.ry,180);Edit(this.health,this.health-0.002);Edit(this.health,this.health-0.001);this.health<0;Edit(this.speed,0);this.health==this.lastHealth;Edit(DamageCanvas.Active,0);this.health<this.lastHealth;Edit(DamageCanvas.Active,1);Edit(this.lastHealth,this.health)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public Dictionary<string, HashSet<GameObject>> TagCollisions = new Dictionary<string, HashSet<GameObject>>();
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Hellephant")) TagCollisions["Hellephant"].Add(other.gameObject);
        if (other.CompareTag("ZomBear")) TagCollisions["ZomBear"].Add(other.gameObject);
        if (other.CompareTag("ZomBunny")) TagCollisions["ZomBunny"].Add(other.gameObject);
    }
    void OnTriggerExit(Collider other) {
        if (other.CompareTag("Hellephant")) TagCollisions["Hellephant"].Remove(other.gameObject);
        if (other.CompareTag("ZomBear")) TagCollisions["ZomBear"].Remove(other.gameObject);
        if (other.CompareTag("ZomBunny")) TagCollisions["ZomBunny"].Remove(other.gameObject);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("move=0;speed=5;desp=7;time=1.0;oneTouch=1.0;lastHealth=100.0;health=100.0;score=0");
        TagCollisions["Hellephant"] = new HashSet<GameObject>();
        TagCollisions["ZomBear"] = new HashSet<GameObject>();
        TagCollisions["ZomBunny"] = new HashSet<GameObject>();
    }
}
