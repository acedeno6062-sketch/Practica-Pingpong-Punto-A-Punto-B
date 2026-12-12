
using UnityEngine;

public class EnemigoInteligente : MonoBehaviour
{
    [Header("Puntos de patrulla")]
    public Transform posA;
    public Transform posB;

    [Header("Jugador")]
    public Transform jugador;

    [Header("Configuracion")]
    public float velocidad = 3f;
    public float distanciaMinima = 2f;
    public float distanciaVision = 8f;
    public float anguloVision = 90f;
    public float limitePersecucion = 10f;

    private Vector3 destino;
    private Vector3 puntoRetorno;

    private enum Estado
    {
        Patrulla,
        Persecucion,
        Retorno
    }

    private Estado estado = Estado.Patrulla;

    void Start()
    {
        if (posA == null || posB == null)
        {
            Debug.LogError("Asigna los puntos A y B.");
            enabled = false;
            return;
        }

        destino = posB.position;
    }

    void Update()
    {
        switch (estado)
        {
            case Estado.Patrulla:

                if (Looking())
                {
                    // Guardar un punto valido de la ruta
                    puntoRetorno = PuntoMasCercano(
                        transform.position,
                        posA.position,
                        posB.position
                    );

                    estado = Estado.Persecucion;
                }
                else
                {
                    PingPong();
                }

                break;

            case Estado.Persecucion:

                // Si se aleja demasiado de su zona,
                // abandona la persecucion
                if (Vector3.Distance(
                    transform.position,
                    puntoRetorno) > limitePersecucion)
                {
                    estado = Estado.Retorno;
                }
                else
                {
                    Follower();
                }

                break;

            case Estado.Retorno:

                transform.position = Vector3.MoveTowards(
                    transform.position,
                    puntoRetorno,
                    velocidad * Time.deltaTime
                );

                GirarHacia(puntoRetorno);

                if (Vector3.Distance(
                    transform.position,
                    puntoRetorno) < 0.05f)
                {
                    // Elegir el extremo mas lejano
                    // como siguiente destino
                    destino = Vector3.Distance(
                        puntoRetorno, posA.position) <
                        Vector3.Distance(
                        puntoRetorno, posB.position)
                        ? posB.position
                        : posA.position;

                    estado = Estado.Patrulla;
                }

                break;
        }
    }

    // MOVIMIENTO ENTRE A Y B
    private void PingPong()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            destino,
            velocidad * Time.deltaTime
        );

        GirarHacia(destino);

        Vector3 goals = destino - transform.position;

        if (goals.sqrMagnitude < 0.001f)
        {
            destino = destino == posB.position
                ? posA.position
                : posB.position;
        }
    }

    // SEGUIR AL JUGADOR
    private void Follower()
    {
        if (jugador == null) return;

        Vector3 direction =
            jugador.position - transform.position;

        if (direction.sqrMagnitude >
            distanciaMinima * distanciaMinima)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                jugador.position,
                velocidad * Time.deltaTime
            );

            GirarHacia(jugador.position);
        }
    }

    // DETECCION VISUAL CON PRODUCTO PUNTO
    private bool Looking()
    {
        if (jugador == null) return false;

        Vector3 direction =
            jugador.position - transform.position;

        if (direction.sqrMagnitude < 0.001f)
            return true;

        if (direction.magnitude > distanciaVision)
            return false;

        direction.Normalize();

        float producto = Vector3.Dot(
            transform.forward,
            direction
        );

        float limite = Mathf.Cos(
            (anguloVision / 2f) * Mathf.Deg2Rad
        );

        return producto >= limite;
    }

    // ENCONTRAR EL PUNTO MAS CERCANO DEL SEGMENTO A-B
    private Vector3 PuntoMasCercano(
        Vector3 punto,
        Vector3 a,
        Vector3 b)
    {
        Vector3 ab = b - a;

        float t = Vector3.Dot(punto - a, ab) /
                  ab.sqrMagnitude;

        t = Mathf.Clamp01(t);

        return a + t * ab;
    }

    // ORIENTAR EL ENEMIGO HACIA SU MOVIMIENTO
    private void GirarHacia(Vector3 objetivo)
    {
        Vector3 direccion = objetivo - transform.position;
        direccion.y = 0;

        if (direccion.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(
                direccion
            );
        }
    }
}
