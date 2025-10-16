using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rooms : MonoBehaviour
{
    public GameObject[] spawners;
    public GameObject angry;
    public GameObject scary;
    public GameObject happy;
    public GameObject sad;
    public int roomType;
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
        foreach (GameObject i in spawners){
          i.SetActive(true);
        }
      }
    }
    private void OnTriggerStay2D(Collider2D collider){
      if (collider.gameObject.name == "Player") {
        if (roomType == 1 && angry.GetComponent<test>().PlayerHealth < 100) {
          angry.GetComponent<test>().PlayerHealth+=1;
        }
        if (roomType == 2  && scary.GetComponent<test>().PlayerHealth < 100) {
          scary.GetComponent<test>().PlayerHealth+=1;
        }
        if (roomType == 3  && happy.GetComponent<test>().PlayerHealth < 100) {
          happy.GetComponent<test>().PlayerHealth+=1;
        }
        if (roomType == 4  && sad.GetComponent<test>().PlayerHealth < 100) {
          sad.GetComponent<test>().PlayerHealth+=1;
        }
      }
    }
    private void OnTriggerExit2D(Collider2D collider){
      if (collider.gameObject.name == "Player") {
        foreach (GameObject i in spawners){
          i.SetActive(false);
        }
      }
    }
}
