using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 100f;
    private MeshRenderer meshRenderer;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void Update()
    {
        // 1. Движение вперед/назад (W/S)
        float moveInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime);

        // 2. Вращение влево/вправо (A/D)
        float rotateInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up * rotateInput * rotateSpeed * Time.deltaTime);

        // 3. Смена цвета по нажатию 'C'
        if (Input.GetKeyDown(KeyCode.C))
        {
            Color randomColor = new Color(Random.value, Random.value, Random.value);
            meshRenderer.material.color = randomColor;
        }
    }
}
