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
            Action.Animate("0",gameObject);
            Action.NavigateTo("this.speed","Player.x","Player.y","Player.z",gameObject,scopeList);
        }
        if(Condition.Compare("Compare(Player.health<0)",scopeList)){
            Action.Animate("1",gameObject);
            Action.Edit("this.speed","0",scopeList);
        }
        if(Condition.Collision("Bullet",gameObject)){
            Action.Edit("this.health","this.health-Bullet.damage",scopeList);
            Action.PlaySound("HellephantHurt",gameObject);
            Action.PlayParticles("HitParticles",gameObject);
        }
        if(Condition.Compare("Compare(this.health<=0)",scopeList)){
            Action.Edit("Player.score","Player.score+50",scopeList);
            Action.Spawn("HellephantDead", gameObject, "0", "0", "0", "0", "0", "0", scopeList);
            Action.Delete(gameObject);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"NavigateTo(this.speed,Player.x,Player.y,Player.z);Compare(Player.health<0);Edit(this.speed,0);Edit(this.health,this.health-Bullet.damage);Compare(this.health<=0);Edit(Player.score,Player.score+50)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public Dictionary<string, HashSet<GameObject>> TagCollisions = new Dictionary<string, HashSet<GameObject>>();
    void OnTriggerEnter(Collider other) {
        if (TagCollisions.ContainsKey(other.tag))
            TagCollisions[other.tag].Add(other.gameObject);
    }
    void OnTriggerExit(Collider other) {
        if (TagCollisions.ContainsKey(other.tag))
            TagCollisions[other.tag].Remove(other.gameObject);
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
        TagCollisions["Obstacle"] = new HashSet<GameObject>();
        TagCollisions["Hellephant"] = new HashSet<GameObject>();
        TagCollisions["ZomBear"] = new HashSet<GameObject>();
        TagCollisions["ZomBunny"] = new HashSet<GameObject>();
        TagCollisions["Bullet"] = new HashSet<GameObject>();
    }
}
