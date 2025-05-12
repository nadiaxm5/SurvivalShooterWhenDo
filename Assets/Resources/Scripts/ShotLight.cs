using UnityEngine;
using System.Collections.Generic;

public class ShotLight : MonoBehaviour {
    public bool Active = false;
    void FixedUpdate(){
        {
                Action.Edit("this.x","BulletSpawner.x",scopeList);
                Action.Edit("this.y","BulletSpawner.y",scopeList);
                Action.Edit("this.z","BulletSpawner.z",scopeList);
                Action.Edit("this.Active","0",scopeList);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.x,BulletSpawner.x);Edit(this.y,BulletSpawner.y);Edit(this.z,BulletSpawner.z);Edit(this.Active,0)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
