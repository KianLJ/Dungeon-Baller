using System;
using UnityEngine;

public class RoomSwitch : MonoBehaviour
{
    //Not using anymore
    public Vector3 targetPosition;
    private Vector3 _cameraPosition;

    private void Update()
    {
        SwitchRoom(targetPosition);
    }

    public void SwitchRoom(Vector3 roomLocation)
    { 
        transform.position = Vector3.Lerp(transform.position, roomLocation, 0.03f);;
    }
}
