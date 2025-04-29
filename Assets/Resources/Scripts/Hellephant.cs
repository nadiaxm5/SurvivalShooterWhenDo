using UnityEngine;
using System.Collections.Generic;

public class Hellephant : MonoBehaviour {
    public bool Active = true;
    public float speed=1f;
    public float hellephantHealth=100f;
    public float delta=0.05f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        {
                Action.Animation("0",gameObject);
                Action.NavigateTo("Player.x","Player.z","this.speed",gameObject,scopeList);
        }
        if(Condition.Compare("Player.playerHealth<0",scopeList)){
                Action.Animation("1",gameObject);
        }
        if(Condition.Collision("Bullet",gameObject)){
                Action.Edit("this.hellephantHealth","this.hellephantHealth-50",scopeList);
        }
        if(Condition.Compare("this.hellephantHealth<=0",scopeList)){
                Action.Animation("2",gameObject);
                Action.Edit("this.speed","0",scopeList);
                Action.Edit("this.y","this.y-1",scopeList);
        }
        if(Condition.Compare("this.y<-10",scopeList)){
                Action.Remove(gameObject);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"NavigateTo(Player.x,Player.z,this.speed);Player.playerHealth<0;Edit(this.hellephantHealth,this.hellephantHealth-50);this.hellephantHealth<=0;Edit(this.speed,0);Edit(this.y,this.y-1);this.y<-10");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public Dictionary<string, HashSet<GameObject>> TagCollisions = new Dictionary<string, HashSet<GameObject>>();
    void AwakeCollisions() {
        TagCollisions["Bullet"] = new HashSet<GameObject>();
    }
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Bullet")) TagCollisions["Bullet"].Add(other.gameObject);
    }
    void OnTriggerExit(Collider other) {
        if (other.CompareTag("Bullet")) TagCollisions["Bullet"].Remove(other.gameObject);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("speed=1;hellephantHealth=100;delta=0.05");
        AwakeCollisions();
    }
}
