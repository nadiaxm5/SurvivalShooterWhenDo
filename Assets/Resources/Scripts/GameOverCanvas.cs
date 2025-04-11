using UnityEngine;
using System.Collections.Generic;

public class GameOverCanvas : MonoBehaviour {
    public bool Active = false;
    public float counter=0f;
    void FixedUpdate(){
        {
                Action.Animation("0",gameObject);
        }
        if(Condition.Compare("this.counter>=100",scopeList)){
                Action.Animation("1",gameObject);
        }
        if(Condition.Compare("this.counter<100",scopeList)){
                Action.Edit("this.counter","this.counter+1",scopeList);
        }
    }
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void Awake() {
        propertyList = Utils.CreateProperties("counter=0");
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"this.counter>=100;this.counter<100;Edit(this.counter,this.counter+1)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
