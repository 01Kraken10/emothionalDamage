using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorVertical : MonoBehaviour
{
    public GameObject block;

    private void OnTriggerStay2D(Collider2D other){
      if (other.gameObject.tag == "Wall") {
        Instantiate(block, transform.GetChild(0).position + new Vector3(0, -0.5f, 0), Quaternion.identity);
        // Instantiate(block, transform.GetChild(1).position - new Vector3(0, -0.5f, 0), Quaternion.identity);
        Destroy(gameObject);
      }
    }
}
