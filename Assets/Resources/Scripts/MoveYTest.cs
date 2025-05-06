using UnityEngine;
using System.Collections.Generic;

public class MoveYTest : MonoBehaviour {
    public bool Active = true;
    public float counter=100f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        if(Condition.Compare("this.counter>0",scopeList)){
                Action.Edit("this.y","this.y-0.01",scopeList);
                Action.Edit("this.counter","this.counter-1",scopeList);
        }
        if(Condition.Compare("this.counter<0",scopeList)){
                Action.Delete(gameObject);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"this.counter>0;Edit(this.y,this.y-0.01);Edit(this.counter,this.counter-1);this.counter<0");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("counter=100");
    }
}
