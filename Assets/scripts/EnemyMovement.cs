using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;
    public float raycastDistance = 0.8f;      // Distancia para detectar obstáculos
    public float turnCooldown = 0.5f;          // Tiempo mínimo entre giros

    private Vector2 direction;
    private Rigidbody2D rb;
    private float lastTurnTime;

    // Estados de la máquina
    private enum State { Moving, Turning }
    private State currentState = State.Moving;

    // Para evitar rebotes
    private Vector2 lastDirection;
    private float stuckTimer = 0f;
    private float stuckThreshold = 2f;          // Si no se mueve en 2 segundos, fuerza giro
    private Vector2 lastPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        RandomDirection();
        lastDirection = direction;
        lastPosition = transform.position;
    }

    void Update()
    {
        if (Time.timeScale == 0) return; // no ejecutar movimiento
        // Detectar si está atascado (posición casi igual)
        if (Vector2.Distance(transform.position, lastPosition) < 0.01f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer >= stuckThreshold)
            {
                // Forzar giro
                ForceTurn();
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
        lastPosition = transform.position;

        // Máquina de estados
        switch (currentState)
        {
            case State.Moving:
                // Avanzar
                rb.linearVelocity = direction * speed;

                // Detectar obstáculo delante
                RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, raycastDistance, LayerMask.GetMask("Wall"));
                if (hit.collider != null)
                {
                    // Obstáculo detectado, cambiar a estado Turning
                    currentState = State.Turning;
                    lastTurnTime = Time.time;
                }
                break;

            case State.Turning:
                // Detener un momento (opcional) o mantener velocidad 0
                rb.linearVelocity = Vector2.zero;

                // Elegir nueva dirección que no choque
                ChooseNewDirection();

                // Volver a Moving después de un pequeño retardo (para que no gire instantáneo)
                if (Time.time - lastTurnTime > 0.2f)
                {
                    currentState = State.Moving;
                }
                break;
        }

        // Guardar la última dirección para evitar giros bruscos innecesarios
        lastDirection = direction;
    }

    // Elige una dirección aleatoria pero evita chocar inmediatamente
    private void ChooseNewDirection()
    {
        Vector2[] possibleDirections = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        // Evitar la dirección contraria (no dar la vuelta) y la actual
        System.Collections.Generic.List<Vector2> candidates = new System.Collections.Generic.List<Vector2>();
        foreach (Vector2 dir in possibleDirections)
        {
            if (dir != -direction && dir != direction) // no dar marcha atrás ni seguir igual
            {
                candidates.Add(dir);
            }
        }
        // Si no hay candidatos (por ejemplo, solo dos direcciones), permitir todas menos la contraria
        if (candidates.Count == 0)
        {
            foreach (Vector2 dir in possibleDirections)
            {
                if (dir != -direction)
                    candidates.Add(dir);
            }
        }

        // Ordenar aleatoriamente y probar cuál no tiene obstáculo
        Shuffle(candidates);
        foreach (Vector2 dir in candidates)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, raycastDistance, LayerMask.GetMask("Wall"));
            if (hit.collider == null)
            {
                direction = dir;
                return;
            }
        }

        // Si todas tienen obstáculo, forzar una dirección aleatoria (puede que choque, pero luego cambiará)
        direction = candidates[Random.Range(0, candidates.Count)];
    }

    // Método para barajar lista (Fisher-Yates)
    private void Shuffle(System.Collections.Generic.List<Vector2> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Vector2 temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    // Fuerza un giro (usado cuando está atascado)
    private void ForceTurn()
    {
        // Elegir una dirección aleatoria que no sea la actual
        Vector2[] dirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        Vector2 newDir = direction;
        while (newDir == direction)
        {
            newDir = dirs[Random.Range(0, dirs.Length)];
        }
        direction = newDir;
        currentState = State.Moving;
    }

    // Dirección aleatoria inicial
    private void RandomDirection()
    {
        int random = Random.Range(0, 4);
        switch (random)
        {
            case 0: direction = Vector2.up; break;
            case 1: direction = Vector2.down; break;
            case 2: direction = Vector2.left; break;
            case 3: direction = Vector2.right; break;
        }
    }

    // Para que EnemyCombat sepa la dirección actual
    public Vector2 GetDirection()
    {
        return direction;
    }
}