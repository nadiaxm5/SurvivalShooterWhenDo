using UnityEngine;
using System.Collections.Generic;

public class Laser : MonoBehaviour {
    public bool Active = false;
    void FixedUpdate(){
        {
                Action.Delete(gameObject);
        }
    }
    void Start() {
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
