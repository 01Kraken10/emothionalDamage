using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class hpBar : MonoBehaviour
{
    public float PlayerHpBar;
    Image HpBar;
    public float maxHp;
    // Start is called before the first frame update
    void Start()
    {
      PlayerHpBar = maxHp;
      HpBar = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
      HpBar.fillAmount = PlayerHpBar / maxHp;
    }
}
