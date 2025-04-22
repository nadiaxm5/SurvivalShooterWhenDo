using UnityEngine;
using System.Collections.Generic;

public class Hellephant : MonoBehaviour {
    public bool Active = true;
    public float speed=4f;
    public float hellephantHealth=100f;
    void FixedUpdate(){
        {
                Action.Animation("0",gameObject);
                Action.NavigateTo("Player.x","Player.z","this.speed",gameObject,scopeList);
        }
        if(Condition.Compare("Player.playerHealth<0",scopeList)){
                Action.Animation("1",gameObject);
        }
        if(Condition.Collision("Bullet",gameObject)){
                Action.Edit("this.hellephantHealth","this.hellephantHealth-50",scopeList);
            Tags["Bullet"] = false;
        }
    }
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void Awake() {
        propertyList = Utils.CreateProperties("speed=4;hellephantHealth=100");
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"NavigateTo(Player.x,Player.z,this.speed);Player.playerHealth<0;Edit(this.hellephantHealth,this.hellephantHealth-50)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public Dictionary<string,bool> Tags = new Dictionary<string,bool>{{"Bullet", false }};
    void OnTriggerEnter (Collider other) {
        if (other.CompareTag("Bullet")) Tags["Bullet"]=true;
    }
    private void OnCollisionExit(Collision collision)
    {

    }
    void OnTriggerExit (Collider other) {
        if (other.CompareTag("Bullet")) Tags["Bullet"]=false;
    }
}
