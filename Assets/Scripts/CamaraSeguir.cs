
using UnityEngine;

public class CamaraSeguir : MonoBehaviour
{
    [Header("Jugador")]
    public Transform jugador;

    [Header("Camara")]
    public float distancia = 8f;
    public float altura = 3f;
    public float sensibilidadMouse = 3f;
    public float suavidad = 10f;

    private float rotacionX = 0f;
    private float rotacionY = 20f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (jugador == null) return;

        // Movimiento del mouse
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadMouse;

        rotacionX += mouseX;
        rotacionY -= mouseY;

        // Limitar inclinacion vertical
        rotacionY = Mathf.Clamp(rotacionY, -20f, 70f);

        // Calcular rotacion
        Quaternion rotacion = Quaternion.Euler(
            rotacionY,
            rotacionX,
            0f
        );

        // Posicion de la camara
        Vector3 posicionDeseada = jugador.position -
            (rotacion * Vector3.forward * distancia);

        posicionDeseada.y += altura;

        // Movimiento suave
        transform.position = Vector3.Lerp(
            transform.position,
            posicionDeseada,
            suavidad * Time.deltaTime
        );

        transform.LookAt(jugador.position + Vector3.up * 1.5f);
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
