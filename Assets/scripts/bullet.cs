using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bullet : MonoBehaviour
{
    public float BullSpeed;
    public int BulForce = 1;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * BullSpeed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D collider){
      if (collider.gameObject.tag == "Wall") {
        Destroy(gameObject);
      }
      if (collider.gameObject.tag == "Enemy") {
        collider.GetComponent<Enemy>().TakeDamageEnemy(BulForce);
        Destroy(gameObject);
      }
      if (collider.gameObject.tag == "box") {
        Destroy(gameObject);
      }
    }
}
