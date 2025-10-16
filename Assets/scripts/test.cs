using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class test : MonoBehaviour
{
    public float PlayerHealth;
    Image healthBar;
    public float maxHp;
    public int emotion;
    public GameObject handgunBullet;
    public GameObject shootgunBullet;
    public GameObject knife;
    public GameObject player;
    public GameObject OxBar;
    // Start is called before the first frame update
    void Start()
    {
      PlayerHealth = 0f;
      healthBar = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
      healthBar.fillAmount = PlayerHealth / maxHp;
      if (PlayerHealth >= 90f) {
        if (emotion==1) {
          handgunBullet.GetComponent<bullet>().BulForce = 15;
          shootgunBullet.GetComponent<bullet>().BulForce = 7;
          knife.GetComponent<sword>().DiamondSwordDamage = 20;
          player.GetComponent<player>().PlayerHealth-=0.005f;
        }
        if (emotion==2) {
          player.GetComponent<player>().speed = 3f;
        }
        if (emotion==3) {
          handgunBullet.GetComponent<bullet>().BulForce = 5;
          shootgunBullet.GetComponent<bullet>().BulForce = 2;
          knife.GetComponent<sword>().DiamondSwordDamage = 10;
          player.GetComponent<player>().speed = 5f;
          player.GetComponent<player>().PlayerHealth+=0.1f;
        }
        if (emotion==4) {
          handgunBullet.GetComponent<bullet>().BulForce = 5;
          shootgunBullet.GetComponent<bullet>().BulForce = 2;
          knife.GetComponent<sword>().DiamondSwordDamage = 10;
          player.GetComponent<player>().speed = 3f;
          OxBar.GetComponent<oxygen>().PlayerOx+=0.05f;
        }
      }



      if (PlayerHealth < 90f) {
        if (emotion==1) {
          handgunBullet.GetComponent<bullet>().BulForce = 10;
          shootgunBullet.GetComponent<bullet>().BulForce = 5;
          knife.GetComponent<sword>().DiamondSwordDamage = 15;
        }
        if (emotion==2) {
          player.GetComponent<player>().speed = 4f;
        }
        if (emotion==3) {
          handgunBullet.GetComponent<bullet>().BulForce = 10;
          shootgunBullet.GetComponent<bullet>().BulForce = 5;
          knife.GetComponent<sword>().DiamondSwordDamage = 15;
          player.GetComponent<player>().speed = 4f;
        }
      }
    }
    void FixedUpdate(){
      if (PlayerHealth>=0) {
        PlayerHealth-=0.1f;
      }
    }
}
