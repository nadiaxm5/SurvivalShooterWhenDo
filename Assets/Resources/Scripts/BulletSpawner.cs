using UnityEngine;
using System.Collections.Generic;

public class BulletSpawner : MonoBehaviour {
    public bool Active = true;
    public float desp=0.28f;
    public float despY=0.3f;
    public float despZ=0.7f;
    public float shoot=0f;
    void FixedUpdate(){
        {
                Action.Edit("this.shoot","0",scopeList);
                Action.Edit("this.x","Player.x+this.desp",scopeList);
                Action.Edit("this.y","Player.y",scopeList);
                Action.Edit("this.y","this.y+this.despY",scopeList);
                Action.Edit("this.z","Player.z",scopeList);
                Action.Edit("this.z","this.z+this.despZ",scopeList);
                Action.Edit("this.ry","Player.ry",scopeList);
        }
        if(Condition.Mouse("Press")){
                Action.Spawn(objectList["Bullet"],gameObject);
        }
    }
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    public Dictionary<string, GameObject> objectList = new Dictionary<string, GameObject>();
    void Awake() {
        propertyList = Utils.CreateProperties("desp=0.28;despY=0.3;despZ=0.7;shoot=0");
        objectList = Utils.CreateObjectList("Bullet, BulletSpawner");
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.shoot,0);Edit(this.x,Player.x+this.desp);Edit(this.y,Player.y);Edit(this.y,this.y+this.despY);Edit(this.z,Player.z);Edit(this.z,this.z+this.despZ);Edit(this.ry,Player.ry)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public bool MousePress = false;
    void OnMousePress(){
        MousePress=true;
    }
}
