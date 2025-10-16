using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class player : MonoBehaviour
{
    public float speed;
    float speedX, speedY;
    public Rigidbody2D rb;
    public float PlayerHealth;
    public Vector3 m_transform;
    private Transform cannonTransform;
    public Camera sceneCamera;
    public GameObject[] invent;
    public float offset;
    public GameObject OxBar;
    public GameObject HpBar;
    // Start is called before the first frame update
    void Start()
    {
      cannonTransform = GetComponent<Transform>();
      rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
      if (Input.GetKey("1") && invent[2].GetComponent<sword>().isActtack == false) {
        closeAll();
        invent[0].SetActive(true);
        invent[0].GetComponent<sword>().isActtack = false;
      }
      if (Input.GetKey("2") && invent[2].GetComponent<sword>().isActtack == false) {
        closeAll();
        invent[1].SetActive(true);
        invent[1].GetComponent<sword>().isActtack = false;
      }
      if (Input.GetKey("3") && invent[2].GetComponent<sword>().isActtack == false) {
        closeAll();
        invent[2].SetActive(true);
        invent[2].GetComponent<shoot>().isActtack = false;
      }
      if (Input.GetKey("4")) {
        closeAll();
        invent[3].SetActive(true);
        invent[3].GetComponent<shoot>().isActtack = false;
      }
      if (PlayerHealth<=0) {
        SceneManager.LoadScene(0);
      }
      if (OxBar.GetComponent<oxygen>().PlayerOx <= 0f) {
        SceneManager.LoadScene(1);
      }
      HpBar.GetComponent<hpBar>().PlayerHpBar = PlayerHealth;
      m_transform = sceneCamera.ScreenToWorldPoint(Input.mousePosition);

      float angle = Mathf.Atan2(m_transform.y - cannonTransform.position.y, m_transform.x - cannonTransform.position.x) * Mathf.Rad2Deg + offset;
      cannonTransform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
    void FixedUpdate(){
      speedX = Input.GetAxisRaw("Horizontal");
      speedY = Input.GetAxisRaw("Vertical");

      rb.velocity = new Vector2(speedX, speedY) * speed;
    }
    public void TakeDamagePlayer(int damage){
      PlayerHealth -= damage;
    }
    public void closeAll(){
      foreach (GameObject i in invent) {
        i.SetActive(false);
      }
    }
}
