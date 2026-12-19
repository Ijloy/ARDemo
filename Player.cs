using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Player : MonoBehaviour
{
    public float speed;
    public FixedJoystick fixedJoystick;
    public Rigidbody rb;

    public void FixedUpdate()
    {
        Vector3 newPosition = rb.position + new Vector3(fixedJoystick.Horizontal, 0.0f, fixedJoystick.Vertical) * speed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }

}