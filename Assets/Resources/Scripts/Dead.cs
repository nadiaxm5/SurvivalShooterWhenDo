using UnityEngine;
using System.Collections.Generic;

public class Dead : MonoBehaviour {
    public bool Active = false;
    public float counter=0f;
    void FixedUpdate(){
        if(Condition.Compare("this.counter>=200",scopeList)){
                Action.LoadScene();
        }
        if(Condition.Compare("this.counter<200",scopeList)){
                Action.Edit("this.counter","this.counter+1",scopeList);
        }
    }
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void Awake() {
        propertyList = Utils.CreateProperties("counter=0");
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"this.counter>=200;this.counter<200;Edit(this.counter,this.counter+1)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
