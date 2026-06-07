using System;
using UnityEngine;

public class Dropper : MonoBehaviour
{
    [SerializeField] float timeToWait = 3f;
    MeshRenderer myMeshRenderer;
    Rigidbody myRigidBody;

    void Start()
    {
        myMeshRenderer = GetComponent<MeshRenderer>();
        myRigidBody = GetComponent<Rigidbody>();
        myMeshRenderer.enabled = false;
        myRigidBody.useGravity = false;
    }
    // Update is called once per frame
    public void ActivateDropper()
    {
        Debug.Log("Dropper activated");
        myMeshRenderer.enabled = true;
        myRigidBody.useGravity = true;
        Destroy(gameObject, timeToWait);
    }

}
