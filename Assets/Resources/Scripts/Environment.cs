using UnityEngine;
using System.Collections.Generic;

public class Environment : MonoBehaviour {
    public bool Active = true;
    void FixedUpdate(){
        {
                Action.PlaySound("BackgroundMusic",gameObject);
        }
    }
    void Start() {
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
