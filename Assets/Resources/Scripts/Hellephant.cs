using UnityEngine;
using System.Collections.Generic;

public class Hellephant : MonoBehaviour {
    public bool Active = true;
    public float delta=0.02f;
    public float speed=4.0f;
    public float hellephantHealth=100.0f;
    void FixedUpdate(){
        {
                Action.NavigateTo("Player.x","Player.z","this.speed",gameObject,scopeList);
        }
    }
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void Awake() {
        propertyList = Utils.CreateProperties("delta=0.02;speed=4.0;hellephantHealth=100.0");
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"NavigateTo(Player.x,Player.z,this.speed)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
