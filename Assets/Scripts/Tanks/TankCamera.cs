using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Camera))]
public class TankCamera : NetworkBehaviour
{
    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        
    }
}