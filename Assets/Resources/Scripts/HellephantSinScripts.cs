using UnityEngine;
using System.Collections.Generic;

public class HellephantSinScripts : MonoBehaviour {
    public bool Active = true;
    public float delta=0.02f;
    public float speed=5.0f;
    public float currentHealth=100.0f;
    public float playerX=1.0f;
    public float playerZ=2.0f;
    void FixedUpdate(){
        {
                Action.NavigateTo("playerX","playerZ","this.speed",gameObject,scopeList);
        }
    }
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void Awake() {
        propertyList = Utils.CreateProperties("delta=0.02;speed=5.0;currentHealth=100.0;playerX=1.0;playerZ=2.0");
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"NavigateTo(playerX,playerZ,this.speed)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
