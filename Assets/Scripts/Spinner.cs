using System;
using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] float xRotationSpeed = 0f;
    [SerializeField] float yRotationSpeed = 1f;
    [SerializeField] float zRotationSpeed = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(xRotationSpeed, yRotationSpeed, zRotationSpeed);
    }
}
