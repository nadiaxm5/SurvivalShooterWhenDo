using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour {
    public bool Active = true;
    public float move=0f;
    public float delta=0.05f;
    public float desp=7f;
    public float time=1.0f;
    public float oneTouch=1.0f;
    public float playerHealth=100.0f;
    public float funciono=0f;
    void FixedUpdate(){
        {
                Action.Edit("this.move","0",scopeList);
                Action.Animation("0",gameObject);
                Action.Edit("Camera.x","this.x",scopeList);
                Action.Edit("Camera.z","this.z-this.desp",scopeList);
                Action.Edit("this.funciono","0",scopeList);
        }
        if(Condition.Keyboard("RightArrow","Press")){
                Action.Edit("this.x","this.x+this.delta",scopeList);
                Action.Edit("this.ry","90",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Keyboard("LeftArrow","Press")){
                Action.Edit("this.x","this.x-this.delta",scopeList);
                Action.Edit("this.ry","-90",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Keyboard("UpArrow","Press")){
                Action.Edit("this.z","this.z+this.delta",scopeList);
                Action.Edit("this.ry","0",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Keyboard("DownArrow","Press")){
                Action.Edit("this.z","this.z-this.delta",scopeList);
                Action.Edit("this.ry","180",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Collision("Hellephant",gameObject)){
                Action.Edit("this.playerHealth","this.playerHealth-0.1",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Compare("this.move==0",scopeList)){
                Action.Animation("0",gameObject);
        }
        if(Condition.Compare("this.move==1",scopeList)){
                Action.Animation("1",gameObject);
        }
        if(Condition.Compare("this.playerHealth<0",scopeList)){
                Action.Animation("2",gameObject);
                Action.Active(objectList["Dead"]);
                Action.Active(objectList["GameOverCanvas"]);
        }
    }
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    public Dictionary<string, GameObject> objectList = new Dictionary<string, GameObject>();
    void Awake() {
        propertyList = Utils.CreateProperties("move=0;delta=0.05;desp=7;time=1.0;oneTouch=1.0;playerHealth=100.0;funciono=0");
        objectList = Utils.CreateObjectList("Dead,GameOverCanvas");
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.move,0);Edit(Camera.x,this.x);Edit(Camera.z,this.z-this.desp);Edit(this.funciono,0);Edit(this.x,this.x+this.delta);Edit(this.ry,90);Edit(this.move,1);Edit(this.x,this.x-this.delta);Edit(this.ry,-90);Edit(this.move,1);Edit(this.z,this.z+this.delta);Edit(this.ry,0);Edit(this.move,1);Edit(this.z,this.z-this.delta);Edit(this.ry,180);Edit(this.move,1);Edit(this.playerHealth,this.playerHealth-0.1);Edit(this.move,1);this.move==0;this.move==1;this.playerHealth<0");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
    public Dictionary<string,bool> Tags = new Dictionary<string,bool>{{"Hellephant", false }};
    void OnTriggerEnter (Collider other) {
        if (other.CompareTag("Hellephant")) Tags["Hellephant"]=true;
    }
    void OnTriggerExit (Collider other) {
        if (other.CompareTag("Hellephant")) Tags["Hellephant"]=false;
    }
}
