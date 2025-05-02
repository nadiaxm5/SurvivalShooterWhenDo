using UnityEngine;
using System.Collections.Generic;

public class BulletSpawner : MonoBehaviour {
    public bool Active = true;
    public float desp=0.28f;
    public float despAltura=0.3f;
    public float despCuerpo=0.7f;
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    public Dictionary<string, GameObject> objectList = new Dictionary<string, GameObject>();
    void FixedUpdate(){
        if(Condition.Mouse("Down")){
                Action.Spawn(objectList["Bullet"],gameObject);
                Action.Edit("ShotLight.Active","1",scopeList);
        }
        if(Condition.Compare("Player.ry==90",scopeList)){
                Action.Edit("this.x","Player.x+this.despCuerpo",scopeList);
                Action.Edit("this.y","Player.y+this.despAltura",scopeList);
                Action.Edit("this.z","Player.z-this.desp",scopeList);
                Action.Edit("this.ry","Player.ry",scopeList);
        }
        if(Condition.Compare("Player.ry==270",scopeList)){
                Action.Edit("this.x","Player.x-this.despCuerpo",scopeList);
                Action.Edit("this.y","Player.y+this.despAltura",scopeList);
                Action.Edit("this.z","Player.z+this.desp",scopeList);
                Action.Edit("this.ry","Player.ry",scopeList);
        }
        if(Condition.Compare("Player.ry==0",scopeList)){
                Action.Edit("this.x","Player.x+this.desp",scopeList);
                Action.Edit("this.y","Player.y+this.despAltura",scopeList);
                Action.Edit("this.z","Player.z+this.despCuerpo",scopeList);
                Action.Edit("this.ry","Player.ry",scopeList);
        }
        if(Condition.Compare("Player.ry==180",scopeList)){
                Action.Edit("this.x","Player.x-this.desp",scopeList);
                Action.Edit("this.y","Player.y+this.despAltura",scopeList);
                Action.Edit("this.z","Player.z-this.despCuerpo",scopeList);
                Action.Edit("this.ry","Player.ry",scopeList);
        }
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(ShotLight.Active,1);Player.ry==90;Edit(this.x,Player.x+this.despCuerpo);Edit(this.y,Player.y+this.despAltura);Edit(this.z,Player.z-this.desp);Edit(this.ry,Player.ry);Player.ry==270;Edit(this.x,Player.x-this.despCuerpo);Edit(this.z,Player.z+this.desp);Player.ry==0;Edit(this.x,Player.x+this.desp);Edit(this.z,Player.z+this.despCuerpo);Player.ry==180;Edit(this.x,Player.x-this.desp);Edit(this.z,Player.z-this.despCuerpo)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    void Awake() {
        propertyList = Utils.CreateProperties("desp=0.28;despAltura=0.3;despCuerpo=0.7");
        objectList = Utils.CreateObjectList("Bullet, BulletSpawner");
    }
    public bool MouseDown = false;
    void OnMouseDown(){
        MouseDown=true;
    }
}
