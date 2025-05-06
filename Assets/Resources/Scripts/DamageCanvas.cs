using UnityEngine;
using System.Collections.Generic;

public class DamageCanvas : MonoBehaviour {
    public bool Active = false;
    void FixedUpdate(){
    }
    void Start() {
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
