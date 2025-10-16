using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OX : MonoBehaviour
{
    public GameObject OxSpawn;
    public GameObject OxBar;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D collider){
      if (collider.gameObject.name == "Player") {
        OxBar.GetComponent<oxygen>().PlayerOx = OxBar.GetComponent<oxygen>().maxOx;
        OxSpawn.GetComponent<OxSpawn>().startSpawn();
        Destroy(gameObject);
      }
    }
}
