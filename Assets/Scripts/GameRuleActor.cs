using UnityEngine;
using System.Collections.Generic;

public class GameRuleActor : MonoBehaviour, IGameRuleActor {
    public bool Active = true;
    public float Health=100.0f;
    public float maxHealth=100.0f;
    public float speed=1f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    private Dictionary<string, float> timers = new Dictionary<string, float>();
    public void EvalFixedUpdate(){
        if(Condition.Compare("this.Health>0",scopeList)){
            Action.Edit("this.Health","this.Health-1",scopeList);
        }
        if(Condition.Timer("2",gameObject)){
            Action.Edit("this.Health","this.maxHealth",scopeList);
        }
        {
            Action.Move("this.speed","0","90","0",gameObject,scopeList);
        }
    }
    public void EvalUpdate(){
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Compare(this.Health>0);Edit(this.Health,this.Health-1);Timer(2);Edit(this.Health,this.maxHealth);Move(this.speed,0,90,0)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("Health=100.0;maxHealth=100.0;speed=1");
    }
}
