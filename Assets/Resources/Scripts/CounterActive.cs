using UnityEngine;
using System.Collections.Generic;

public class CounterActive : MonoBehaviour {
    public bool Active = true;
    public float counter=0f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        if(Condition.Compare("this.counter==150",scopeList)){
            Action.Edit("CheckActive.Active","1",scopeList);
        }
        if(Condition.Compare("this.counter<=150",scopeList)){
            Action.Edit("this.counter","this.counter+1",scopeList);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"this.counter==150;Edit(CheckActive.Active,1);this.counter<=150;Edit(this.counter,this.counter+1)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("counter=0");
    }
}
