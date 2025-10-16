using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class oxygen : MonoBehaviour
{
    public float PlayerOx;
    Image OxBar;
    public float maxOx;
    // Start is called before the first frame update
    void Start()
    {
      PlayerOx = maxOx;
      OxBar = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
      OxBar.fillAmount = PlayerOx / maxOx;
    }
    void FixedUpdate(){
      PlayerOx-=0.01f;
    }
}
