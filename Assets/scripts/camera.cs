using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camera : MonoBehaviour
{
    // public Transform player;
    // public float Speed;
    // Animator anim;
    // // Start is called before the first frame update
    // void Start()
    // {
    //   anim = GetComponent<Animator>();
    // }
    //
    // // Update is called once per frame
    // void Update()
    // {
    //     Vector3 targetPos = new Vector3(player.position.x, player.position.y, -10f);
    //     transform.position = Vector3.Slerp(transform.position, targetPos, Speed*Time.deltaTime);
    // }
    // public void Shake(){
    //   anim.SetTrigger("isShake");
    // }


    // переменные для настройки тряски камеры
    public float shakeDuration = 0.5f; // длительность тряски в секундах
    public float shakeIntensity = 0.1f; // интенсивность тряски
    public float shakeSpeed = 50f; // скорость тряски

    // переменные для хранения исходной позиции камеры
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    // вызывается при старте скрипта
    void Start()
    {
      // сохраняем исходную позицию камеры
      initialPosition = transform.position;
      initialRotation = transform.rotation;
    }

    public void Shake(){
      StartCoroutine(ShakeCoroutine());
    }

    public IEnumerator ShakeCoroutine(){
      float startTime = Time.time;
      while (Time.time < startTime + shakeDuration)
      {
        float offsetX = Random.Range(-shakeIntensity, shakeIntensity);
        float offsetY = Random.Range(-shakeIntensity, shakeIntensity);

        float angle = Mathf.Sin(Time.time * shakeSpeed) * shakeIntensity;

        transform.position = initialPosition + new Vector3(offsetX, offsetY, 0f);
        transform.rotation = Quaternion.Euler(0f, 0f, initialRotation.eulerAngles.z + angle);

        yield return null;
      }
      transform.position = initialPosition;
      transform.rotation = initialRotation;
    }
}
