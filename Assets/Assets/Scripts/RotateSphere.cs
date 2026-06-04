using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateSphere : MonoBehaviour
{
    public float rotateSpeedX = 0f;
    public float rotateSpeedY = 30f;
    public float rotateSpeedZ = 0f;
    Vector3 rotate;
    void Start()
    {
        rotate = new Vector3(rotateSpeedX, rotateSpeedY, rotateSpeedZ);
    }

    void Update()
    {
        transform.Rotate(rotate * Time.deltaTime);
    }
}
