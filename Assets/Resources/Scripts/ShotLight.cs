using UnityEngine;
using System.Collections.Generic;

public class ShotLight : MonoBehaviour {
    public bool Active = false;
    public float counter=0f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    public Dictionary<string, GameObject> objectList = new Dictionary<string, GameObject>();
    void FixedUpdate(){
        {
                Action.Edit("this.x","BulletSpawner.x",scopeList);
                Action.Edit("this.y","BulletSpawner.y",scopeList);
                Action.Edit("this.z","BulletSpawner.z",scopeList);
        }
        if(Condition.Compare("this.counter>=5",scopeList)){
                Action.Edit("this.Active","0",scopeList);
                Action.Edit("this.counter","0",scopeList);
        }
        if(Condition.Compare("this.counter<5",scopeList)){
                Action.Edit("this.counter","this.counter+1",scopeList);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.x,BulletSpawner.x);Edit(this.y,BulletSpawner.y);Edit(this.z,BulletSpawner.z);this.counter>=5;Edit(this.Active,0);Edit(this.counter,0);this.counter<5;Edit(this.counter,this.counter+1)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("counter=0");
    }
}
