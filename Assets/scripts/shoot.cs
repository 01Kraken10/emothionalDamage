using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shoot : MonoBehaviour
{
    public GameObject bullet;
    public bool isActtack;
    public float delay;
    public  Transform shootPos;
    public bool isRifle;
    void Update()
    {
        if (Input.GetButton("Fire1")&& isActtack == false) {
          StartCoroutine(MyCoroutine());
          Instantiate(bullet, shootPos.position, transform.rotation);
        }

    }
    IEnumerator MyCoroutine(){
      isActtack = true;
      yield return new WaitForSeconds(delay);
      isActtack = false;
    }
}
