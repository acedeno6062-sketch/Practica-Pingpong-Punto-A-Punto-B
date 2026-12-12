
using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    [Header("Configuracion")]
    public float velocidad = 5f;
    public float velocidadRotacion = 10f;

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 movimiento = new Vector3(
            horizontal,
            0f,
            vertical
        ).normalized;

        if (movimiento.magnitude > 0.1f)
        {
            // Mover jugador
            transform.position += movimiento * velocidad * Time.deltaTime;

            // Girar hacia donde camina
            Quaternion rotacion = Quaternion.LookRotation(movimiento);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotacion,
                velocidadRotacion * Time.deltaTime
            );
        }
    }
}
