using UnityEngine;
using System.Collections.Generic;

public class GameOver : MonoBehaviour {
    public bool Active = false;
    public float counter=0f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        {
                Action.Animation("0",gameObject);
        }
        if(Condition.Compare("this.counter==100",scopeList)){
                Action.Animation("1",gameObject);
        }
        if(Condition.Compare("this.counter==150",scopeList)){
                Action.LoadScene();
        }
        if(Condition.Compare("this.counter<=150",scopeList)){
                Action.Edit("this.counter","this.counter+1",scopeList);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"this.counter==100;this.counter==150;this.counter<=150;Edit(this.counter,this.counter+1)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("counter=0");
    }
}
