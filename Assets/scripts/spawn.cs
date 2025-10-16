using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawn : MonoBehaviour
{
  public GameObject zombie;
  public int x;
  public bool isSpawn;
    // Start is called before the first frame update
    void Start()
    {
      x = Random.Range(17, 20);
    }

    // Update is called once per frame
    void Update()
    {
      if (isSpawn==false) {
        StartCoroutine(MyCoroutine());
      }
    }

    IEnumerator MyCoroutine(){
      isSpawn = true;
      Instantiate(zombie, transform.position, transform.rotation);
      yield return new WaitForSeconds(x);
      isSpawn = false;
    }
}
