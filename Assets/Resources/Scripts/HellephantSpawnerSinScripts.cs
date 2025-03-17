using UnityEngine;
using System.Collections.Generic;

public class HellephantSpawnerSinScripts : MonoBehaviour {
    public bool Active = true;
    public float spawnTime=150f;
    public float currentTime=0f;
    void FixedUpdate(){
        {
                Action.Edit("this.currentTime","this.currentTime+1",scopeList);
        }
        if(Condition.Compare("this.currentTime==this.spawnTime",scopeList)){
                Action.Edit("this.currentTime","0",scopeList);
                Action.Spawn(objectList["HellephantSinScripts"],gameObject);
        }
    }
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    public Dictionary<string, GameObject> objectList = new Dictionary<string, GameObject>();
    void Awake() {
        propertyList = Utils.CreateProperties("spawnTime=150;currentTime=0");
        objectList = Utils.CreateObjectList("HellephantSinScripts, HellephantSpawnerSinScripts");
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.currentTime,this.currentTime+1);this.currentTime==this.spawnTime;Edit(this.currentTime,0)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
