using UnityEngine;
using System.Collections.Generic;

public class HellephantSpawner : MonoBehaviour {
    public bool Active = true;
    public float spawnTime=1000.0f;
    public float currentTime=0.0f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        {
                Action.Edit("this.currentTime","this.currentTime+1",scopeList);
        }
        if(Condition.Compare("this.currentTime==this.spawnTime",scopeList)){
                Action.Edit("this.currentTime","0",scopeList);
                Action.Spawn("Hellephant", gameObject);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.currentTime,this.currentTime+1);this.currentTime==this.spawnTime;Edit(this.currentTime,0)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("spawnTime=1000.0;currentTime=0.0");
    }
}
