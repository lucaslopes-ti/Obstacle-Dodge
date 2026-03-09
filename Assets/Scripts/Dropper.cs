using System;
using UnityEngine;

public class Dropper : MonoBehaviour
{
    MeshRenderer myMeshRenderer;
    Rigidbody myRigidBody;

    // Start é chamado uma vez antes da primeira execução do Update após o MonoBehaviour ser criado
    void Start()
    {
        myMeshRenderer = GetComponent<MeshRenderer>();
        myRigidBody = GetComponent<Rigidbody>();

        myMeshRenderer.enabled = false;
        myRigidBody.useGravity = false;
        InvokeRepeating("DropObject", 2, 2);
    }

    // Update é chamado uma vez por frame
    void Update()
    {
        Debug.Log(Time.time);
    }

    void DropObject()
    {
        myMeshRenderer.enabled = true;
        myRigidBody.useGravity = true;
    }
}
