using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sword : MonoBehaviour
{
    public int DiamondSwordDamage = 1;
    public bool isActtack;
    public float delay;
    public float hitForce;
    Animator anim;
    public bool sss = false;
    // Start is called before the first frame update
    void Start()
    {
      anim = GetComponent<Animator>();
    }
    void Update(){
      if (Input.GetButtonDown("Fire1") && isActtack == false) {
        // collider.GetComponent<Enemy>().TakeDamageEnemy(DiamondSwordDamage);
        StartCoroutine(MyCoroutine());
      }
    }
    private void OnTriggerStay2D(Collider2D collider){
      // if (Input.GetButtonDown("Fire1") && isActtack == false) {
      //   StartCoroutine(MyCoroutine());
      // }
      if (collider.gameObject.tag == "Enemy" && sss) {
        collider.GetComponent<Enemy>().TakeDamageEnemy(DiamondSwordDamage);
        sss=false;
      }
    }
    IEnumerator MyCoroutine(){
      isActtack = true;
      anim.SetTrigger("knifeSlash");
      sss=true;
      yield return new WaitForSeconds(delay);
      isActtack = false;
    }
}
