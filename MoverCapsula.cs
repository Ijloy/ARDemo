using UnityEngine;

public class MoverCapsula : MonoBehaviour
{
    public Joystick joystick;
    public float velocidad = 0.1f;

    void Update()
    {
        Vector3 direccion = new Vector3(joystick.Horizontal, 0f, joystick.Vertical);
        transform.Translate(direccion * velocidad * Time.deltaTime, transform.parent);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Moneda"))
        {
            Destroy(other.gameObject);
        }
    }
}