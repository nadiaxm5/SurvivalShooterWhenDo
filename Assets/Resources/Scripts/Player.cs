using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour {
    public bool Active = true;
    public float move=0f;
    public float speed=3f;
    public float desp=7f;
    public float time=1.0f;
    public float oneTouch=1.0f;
    public float lastHealth=100.0f;
    public float playerHealth=100.0f;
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
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Keyboard("LeftArrow","Press")){
                Action.Edit("this.ry","-90",scopeList);
                Action.Move("this.ry","this.speed",gameObject,scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Keyboard("UpArrow","Press")){
                Action.Edit("this.ry","0",scopeList);
                Action.Move("this.ry","this.speed",gameObject,scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Keyboard("DownArrow","Press")){
                Action.Edit("this.ry","180",scopeList);
                Action.Move("this.ry","this.speed",gameObject,scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Collision("Hellephant",gameObject)){
                Action.Edit("this.playerHealth","this.playerHealth-0.1",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Collision("ZomBear",gameObject)){
                Action.Edit("this.playerHealth","this.playerHealth-0.1",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Compare("this.move==0",scopeList)){
                Action.Animation("0",gameObject);
        }
        if(Condition.Compare("this.move==1",scopeList)){
                Action.Animation("1",gameObject);
        }
        if(Condition.Compare("this.playerHealth<0",scopeList)){
                Action.Animation("2",gameObject);
        }
        if(Condition.Compare("this.playerHealth==this.lastHealth",scopeList)){
                Action.Edit("DamageCanvas.Active","0",scopeList);
        }
        if(Condition.Compare("this.playerHealth<this.lastHealth",scopeList)){
                Action.Edit("DamageCanvas.Active","1",scopeList);
                Action.Edit("this.lastHealth","this.playerHealth",scopeList);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.move,0);Edit(Camera.x,this.x);Edit(Camera.z,this.z-this.desp);Edit(this.ry,90);Move(this.ry,this.speed);Edit(this.move,1);Edit(this.ry,-90);Edit(this.ry,0);Edit(this.ry,180);Edit(this.playerHealth,this.playerHealth-0.1);this.move==0;this.move==1;this.playerHealth<0;this.playerHealth==this.lastHealth;Edit(DamageCanvas.Active,0);this.playerHealth<this.lastHealth;Edit(DamageCanvas.Active,1);Edit(this.lastHealth,this.playerHealth)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public Dictionary<string, HashSet<GameObject>> TagCollisions = new Dictionary<string, HashSet<GameObject>>();
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Hellephant")) TagCollisions["Hellephant"].Add(other.gameObject);
        if (other.CompareTag("ZomBear")) TagCollisions["ZomBear"].Add(other.gameObject);
    }
    void OnTriggerExit(Collider other) {
        if (other.CompareTag("Hellephant")) TagCollisions["Hellephant"].Remove(other.gameObject);
        if (other.CompareTag("ZomBear")) TagCollisions["ZomBear"].Remove(other.gameObject);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("move=0;speed=3;desp=7;time=1.0;oneTouch=1.0;lastHealth=100.0;playerHealth=100.0");
        TagCollisions["Hellephant"] = new HashSet<GameObject>();
        TagCollisions["ZomBear"] = new HashSet<GameObject>();
    }
}
