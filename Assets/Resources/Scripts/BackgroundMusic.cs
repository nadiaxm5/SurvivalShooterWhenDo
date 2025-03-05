using UnityEngine;
using System.Collections.Generic;

public class BackgroundMusic : MonoBehaviour {
    public bool Active = true;
    void FixedUpdate(){
    }
    void Start() {
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
