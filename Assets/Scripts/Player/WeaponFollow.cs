using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponFollow : MonoBehaviour
{
    [SerializeField] private GameObject aimPivot;
    private void Update()
    {
        //Find the mouse position on the screen relative to the camera
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y));
        //Find the direction from where the aim is
        Vector3 direction = worldPosition - aimPivot.transform.position;
        //Find the angle in degrees
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        //Create the rotation towards the angle
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        //Do the rotation on the aim pivot
        aimPivot.transform.rotation = rotation;
        
    }
}
