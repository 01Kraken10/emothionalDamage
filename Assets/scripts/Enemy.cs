using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class Enemy : MonoBehaviour
{
    public int hp;
    public int EnemyDamage;
    public bool View = false;
    public Camera sceneCamera;
    GameObject[] player;
    public float CD;
    public bool aaa;
    Rigidbody2D rb;
    AIDestinationSetter aiDestinationSetter;
    private Transform cannonTransform;
    Animator anim;
    // Start is called before the first frame update
    void Start()
    {
      player = GameObject.FindGameObjectsWithTag("Player");
      rb = GetComponent<Rigidbody2D>();
      aiDestinationSetter = GetComponent<AIDestinationSetter>();
      cannonTransform = GetComponent<Transform>();
      anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
      if (View) {
        aiDestinationSetter.enabled = true;
      }else{
        aiDestinationSetter.enabled = false;
      }

      if(hp<=0){
        Destroy(gameObject);
      }

      float angle = Mathf.Atan2(player[0].transform.position.y - cannonTransform.position.y, player[0].transform.position.x - cannonTransform.position.x) * Mathf.Rad2Deg;
      cannonTransform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
    private void OnCollisionEnter2D(Collision2D collider){
      if (collider.gameObject.name == "Player" && aaa == false) {
        player[0].GetComponent<player>().TakeDamagePlayer(EnemyDamage);
      }
    }
    private void OnCollisionStay2D(Collision2D collider){
      if (collider.gameObject.name == "Player" && aaa == false) {
        StartCoroutine(MyCoroutine());
      }
    }
    public void TakeDamageEnemy(int damage){
      View = true;
      hp -= damage;
    }
    public void IsVeiw(){
      View = true;
    }
    IEnumerator MyCoroutine(){
      aaa = true;
      player[0].GetComponent<player>().TakeDamagePlayer(EnemyDamage);
      // anim.SetTrigger("zombieAttack");
      // sceneCamera.GetComponent<camera>().Shake();
      yield return new WaitForSeconds(CD);
      aaa = false;
    }
}
