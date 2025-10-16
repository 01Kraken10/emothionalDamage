using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OxSpawn : MonoBehaviour
{
    public float MaxX;
    public float MaxY;
    public float MinX;
    public float MinY;
    public float XX, YY;
    public int delay;
    public GameObject Ox;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void startSpawn(){
      StartCoroutine(MyCoroutine());
    }

    IEnumerator MyCoroutine(){
      yield return new WaitForSeconds(delay);
      XX = Random.Range(MinX, MaxX);
      YY = Random.Range(MinY, MaxY);
      transform.position = new Vector2(XX, YY);
      Instantiate(Ox, transform.position, transform.rotation);
    }
}
