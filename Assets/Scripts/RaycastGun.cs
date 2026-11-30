using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastGun : MonoBehaviour
{
    public LineRenderer line;
    public float lineFadeSpeed;
    public LayerMask mask;
    public float knockbackForce = 10;

    public float rayDistance = 5f;

    void Update()
    {
        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, line.startColor.a - Time.deltaTime * lineFadeSpeed);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, line.endColor.a - Time.deltaTime * lineFadeSpeed);

        if (InputManager.input.Player.Attack.WasPressedThisFrame())
        {
            line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, 1);
            line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, 1);

            line.SetPosition(0, transform.position);
            line.SetPosition(1, transform.position + transform.forward * 1000);

            LaunchRay();
        }

        Ray ray = new Ray(transform.position, transform.forward);

        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            Debug.Log($"Hit: {hit.collider.name}"); Debug.Log($"Point: {hit.point}"); Debug.Log($"Distance: {hit.distance}");
        }
    }

    public void LaunchRay()
    {
        //ray = new Ray(transform.position, transform.forward);
        //
        //Debug.DrawRay(ray.origin, ray.direction*rayDistance,Color.red);
        //
        //if (Physics.Raycast(ray, out RaycastHit hit, rayDistance)) 
        //{ 
        //    Debug.Log($"Hit: {hit.collider.name}"); Debug.Log($"Point: {hit.point}"); Debug.Log($"Distance: {hit.distance}"); 
        //}
    }
}
