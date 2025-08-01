using UnityEngine;
using System.Collections.Generic;

public class DamageCanvas : MonoBehaviour {
    public bool Active = false;
    void Start() {
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
