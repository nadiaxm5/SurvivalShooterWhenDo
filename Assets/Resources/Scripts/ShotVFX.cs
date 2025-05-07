using UnityEngine;
using System.Collections.Generic;

public class ShotVFX : MonoBehaviour {
    public bool Active = false;
    public float counter=0f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        {
                Action.Edit("this.x","BulletSpawner.x",scopeList);
                Action.Edit("this.y","BulletSpawner.y",scopeList);
                Action.Edit("this.z","BulletSpawner.z",scopeList);
                Action.Delete(gameObject);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.x,BulletSpawner.x);Edit(this.y,BulletSpawner.y);Edit(this.z,BulletSpawner.z)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("counter=0");
    }
}
