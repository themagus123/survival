using UnityEngine;

public class CameraPlayer : MonoBehaviour
{
    public Transform objetivo;
    public Vector3 offset = new Vector3(0, 8, -8);
    public float suavizado = 5f;

    void LateUpdate()
    {
        Vector3 posicionDeseada = objetivo.position + offset;
        transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);
    }
}
