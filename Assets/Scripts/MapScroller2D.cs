using UnityEngine;

public class MapScroller2D : MonoBehaviour
{
    [Header("Velocidad del mapa")]
    [SerializeField] private float scrollSpeed = 4f;

    [Header("Tramos del mapa (2 piezas iguales en alto)")]
    [SerializeField] private Transform chunkA;
    [SerializeField] private Transform chunkB;

    [Tooltip("Si está en 0, se calcula automáticamente con el SpriteRenderer de chunkA")]
    [SerializeField] private float chunkHeight = 0f;

    [Tooltip("Pequeño traslape (0.01 a 0.03) para evitar rayas finas por redondeo")]
    [SerializeField] private float overlapOffset = 0.01f;

    private float realHeight;

    private void Start()
    {
        if (chunkA == null || chunkB == null) return;

        if (chunkHeight > 0f)
        {
            realHeight = chunkHeight;
        }
        else
        {
            SpriteRenderer sr = chunkA.GetComponent<SpriteRenderer>();
            realHeight = sr != null ? sr.bounds.size.y : 15f;
        }

        // Alinea chunkB justo arriba de chunkA al iniciar para evitar cualquier hueco inicial
        Vector3 posA = chunkA.position;
        Vector3 posB = chunkB.position;
        posB.x = posA.x;
        posB.z = posA.z;
        posB.y = posA.y + realHeight - overlapOffset;
        chunkB.position = posB;
    }

    private void Update()
    {
        if (chunkA == null || chunkB == null) return;

        Vector3 step = Vector3.down * scrollSpeed * Time.deltaTime;
        chunkA.position += step;
        chunkB.position += step;

        RecycleChunk(chunkA);
        RecycleChunk(chunkB);
    }

    private void RecycleChunk(Transform current)
    {
        if (current.position.y <= -realHeight)
        {
            current.position += new Vector3(0f, (realHeight * 2f) - (overlapOffset * 2f), 0f);
        }
    }
}