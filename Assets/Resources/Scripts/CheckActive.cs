using UnityEngine;
using System.Collections.Generic;

public class CheckActive : MonoBehaviour {
    public bool Active = false;
    void Start() {
        if (Active) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}
