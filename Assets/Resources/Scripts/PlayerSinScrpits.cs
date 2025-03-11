using UnityEngine;
using System.Collections.Generic;

public class PlayerSinScrpits : MonoBehaviour {
    public bool Active = true;
    public float move=0f;
    public float delta=0.02f;
    public float desp=7f;
    public float time=1.0f;
    public float oneTouch=1.0f;
    void FixedUpdate(){
        {
                Action.Edit("this.move","0",scopeList);
                Action.Edit("Camera.x","this.x",scopeList);
                Action.Edit("Camera.z","this.z-this.desp",scopeList);
        }
        if(Condition.Keyboard("RightArrow","Press")){
                Action.Edit("this.x","this.x+this.delta",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Keyboard("LeftArrow","Press")){
                Action.Edit("this.x","this.x-this.delta",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Keyboard("UpArrow","Press")){
                Action.Edit("this.z","this.z+this.delta",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
        if(Condition.Keyboard("DownArrow","Press")){
                Action.Edit("this.z","this.z-this.delta",scopeList);
                Action.Edit("this.move","1",scopeList);
        }
    }
    public Dictionary<string, float> propertyList = new Dictionary<string, float>();
    void Awake() {
        propertyList = Utils.CreateProperties("move=0;delta=0.02;desp=7;time=1.0;oneTouch=1.0");
    }
    public Dictionary<string, GameObject> scopeList = new Dictionary<string, GameObject>();
    void Start() {
        scopeList = Utils.CreateScope(gameObject.GetInstanceID(),"Edit(this.move,0);Edit(Camera.x,this.x);Edit(Camera.z,this.z-this.desp);Edit(this.x,this.x+this.delta);Edit(this.move,1);Edit(this.x,this.x-this.delta);Edit(this.move,1);Edit(this.z,this.z+this.delta);Edit(this.move,1);Edit(this.z,this.z-this.delta);Edit(this.move,1)");
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
