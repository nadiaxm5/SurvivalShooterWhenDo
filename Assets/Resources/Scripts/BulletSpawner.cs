using UnityEngine;
using System.Collections.Generic;

public class BulletSpawner : MonoBehaviour {
    public bool Active = true;
    public float despX=0.28f;
    public float despY=0.3f;
    public float despZ=0.3f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void FixedUpdate(){
        {
                Action.Edit("this.x","Player.x",scopeList);
                Action.Edit("this.y","Player.y",scopeList);
                Action.Edit("this.z","Player.z",scopeList);
                Action.Edit("this.ry","Player.ry",scopeList);
        }
        if(Condition.Mouse("Toggle")){
                Action.Spawn("Bullet", gameObject, "this.despX", "this.despY", "this.despZ", "this.ry", scopeList);
                Action.Spawn("Laser", gameObject, "this.despX", "this.despY", "this.despZ", "this.ry", scopeList);
                Action.Edit("ShotLight.Active","1",scopeList);
                Action.PlaySound("PlayerGunShot",gameObject);
                Action.PlayParticles("BulletSpawner",gameObject);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.x,Player.x);Edit(this.y,Player.y);Edit(this.z,Player.z);Edit(this.ry,Player.ry);Edit(ShotLight.Active,1)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("despX=0.28;despY=0.3;despZ=0.3");
    }
    public bool MouseToggle = false;
    void OnMouseToggle(){
        MouseToggle=true;
    }
}
