using UnityEngine;
using System.Collections.Generic;

public class HellephantDead : MonoBehaviour {
    public bool Active = false;
    public float counter=30f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        {
                Action.Animation("2",gameObject);
                Action.Edit("this.counter","this.counter-1",scopeList);
                Action.PlaySound("HellephantDeath",gameObject);
                Action.PlayParticles("DeathParticles",gameObject);
        }
        if(Condition.Compare("this.counter<0",scopeList)){
                Action.Delete(gameObject);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.counter,this.counter-1);this.counter<0");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("counter=30");
    }
}
