using UnityEngine;

/// <summary>
/// Genera un terreno procedural 100x100 usando Perlin Noise con fBm (Fractional Brownian Motion).
/// Adjunta este script a un GameObject vacío en la escena.
/// Asigna los prefabs en el Inspector y presiona Play.
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class ProceduralTerrainGenerator : MonoBehaviour
{
    [Header("Dimensiones del Terreno")]
    public int width = 100;
    public int depth = 100;
    public float cellSize = 1f; // tamaño de cada celda del grid

    [Header("Perlin Noise - Altura")]
    public float heightScale = 6f;        // SUAVE: altura máxima reducida
    public float noiseScale = 0.03f;      // SUAVE: frecuencia baja = ondas largas y suaves
    public int octaves = 3;               // SUAVE: pocas capas = menos detalle rugoso
    [Range(0f, 1f)]
    public float persistence = 0.4f;      // SUAVE: amplitud baja en octaves extras
    public float lacunarity = 2f;         // frecuencia por octave
    public int seed = 0;                  // seed aleatoria (0 = aleatorio)

    [Header("Prefab - Fin de Nivel")]
    public GameObject levelEndPrefab;     // prefab que termina el nivel
    public float endPrefabHeightOffset = 1.5f; // qué tan alto flota sobre el terreno

    [Header("Prefabs - Objetos en el Suelo")]
    public GameObject[] groundPrefabs;    // prefabs que se pegan al piso
    public int groundPrefabCount = 15;    // cuántos spawnear

    [Header("Prefabs - Plataformas por Altura")]
    public GameObject platformPrefab;     // prefab de plataforma
    public int platformCount = 8;         // POCOS: entre 5 y 10
    public float platformMinHeight = 2.5f;// rango adaptado a heightScale=6
    public float platformMaxHeight = 5f;  // zona media-alta del terreno suave
    public float platformHeightOffset = 0.3f; // offset sobre el suelo

    [Header("Material del Terreno")]
    public Material terrainMaterial;      // arrastra un material aquí, o se usará el default

    // ---- Internals ----
    private Mesh mesh;
    private Vector3[] vertices;
    private float[,] heightMap;
    private float noiseOffsetX;
    private float noiseOffsetZ;

    void Start()
    {
        // Seed
        if (seed == 0) seed = Random.Range(1, 99999);
        Random.InitState(seed);
        noiseOffsetX = Random.Range(0f, 9999f);
        noiseOffsetZ = Random.Range(0f, 9999f);

        GenerateTerrain();
        PlacePlayer();
        PlaceLevelEnd();
        SpawnGroundPrefabs();
        SpawnPlatforms();
    }

    // =========================================================
    //  GENERACIÓN DEL TERRENO
    // =========================================================
    void GenerateTerrain()
    {
        mesh = new Mesh();
        mesh.name = "ProceduralTerrain";
        GetComponent<MeshFilter>().mesh = mesh;

        if (terrainMaterial != null)
            GetComponent<MeshRenderer>().material = terrainMaterial;

        BuildHeightMap();
        BuildMesh();
        GetComponent<MeshCollider>().sharedMesh = mesh;
    }

    void BuildHeightMap()
    {
        heightMap = new float[width + 1, depth + 1];

        for (int z = 0; z <= depth; z++)
        {
            for (int x = 0; x <= width; x++)
            {
                heightMap[x, z] = FBM(x, z);
            }
        }
    }

    // Fractional Brownian Motion: suma varias capas de Perlin
    float FBM(int x, int z)
    {
        float value = 0f;
        float amplitude = 1f;
        float frequency = 1f;
        float maxValue = 0f;

        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (x + noiseOffsetX) * noiseScale * frequency;
            float sampleZ = (z + noiseOffsetZ) * noiseScale * frequency;
            value += Mathf.PerlinNoise(sampleX, sampleZ) * amplitude;
            maxValue += amplitude;
            amplitude *= persistence;
            frequency *= lacunarity;
        }

        return (value / maxValue) * heightScale;
    }

    void BuildMesh()
    {
        int vertCount = (width + 1) * (depth + 1);
        vertices = new Vector3[vertCount];
        Vector2[] uvs = new Vector2[vertCount];
        int[] triangles = new int[width * depth * 6];

        int vi = 0;
        for (int z = 0; z <= depth; z++)
        {
            for (int x = 0; x <= width; x++)
            {
                vertices[vi] = new Vector3(x * cellSize, heightMap[x, z], z * cellSize);
                uvs[vi] = new Vector2((float)x / width, (float)z / depth);
                vi++;
            }
        }

        int ti = 0;
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                int a = z * (width + 1) + x;
                int b = a + 1;
                int c = a + (width + 1);
                int d = c + 1;

                triangles[ti++] = a;
                triangles[ti++] = c;
                triangles[ti++] = b;
                triangles[ti++] = b;
                triangles[ti++] = c;
                triangles[ti++] = d;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }

    // =========================================================
    //  OBTENER ALTURA EN UN PUNTO
    // =========================================================
    /// <summary>
    /// Devuelve la altura del terreno en la posición (worldX, worldZ).
    /// Usa el heightMap directamente (sin Raycast, muy rápido en generación).
    /// </summary>
    public float GetTerrainHeight(float worldX, float worldZ)
    {
        int xi = Mathf.Clamp(Mathf.RoundToInt(worldX / cellSize), 0, width);
        int zi = Mathf.Clamp(Mathf.RoundToInt(worldZ / cellSize), 0, depth);
        return heightMap[xi, zi];
    }

    // =========================================================
    //  COLOCAR JUGADOR
    // =========================================================
    void PlacePlayer()
    {
        // Busca el jugador en escena (debe tener tag "Player")
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("[Terrain] No se encontró un GameObject con tag 'Player'. " +
                             "Agrega el tag 'Player' a tu personaje.");
            return;
        }

        // Esquina (0,0) del terreno
        float h = GetTerrainHeight(0, 0);
        player.transform.position = new Vector3(1f, h + 1.5f, 1f);
        Debug.Log($"[Terrain] Jugador colocado en esquina (0,0) altura={h:F2}");
    }

    // =========================================================
    //  COLOCAR PREFAB FIN DE NIVEL
    // =========================================================
    void PlaceLevelEnd()
    {
        if (levelEndPrefab == null)
        {
            Debug.LogWarning("[Terrain] No hay prefab de fin de nivel asignado.");
            return;
        }

        // Elige una de las 3 esquinas opuestas al jugador al azar
        Vector3[] corners = new Vector3[]
        {
            new Vector3(width - 1, 0, 1),           // esquina derecha-cerca
            new Vector3(1, 0, depth - 1),            // esquina izquierda-lejos
            new Vector3(width - 1, 0, depth - 1),    // esquina derecha-lejos (más lejana)
        };

        Vector3 chosen = corners[Random.Range(0, corners.Length)];
        float h = GetTerrainHeight(chosen.x, chosen.z);
        chosen.y = h + endPrefabHeightOffset;

        GameObject go = Instantiate(levelEndPrefab, chosen, Quaternion.identity);
        go.name = "LevelEnd";
        Debug.Log($"[Terrain] LevelEnd colocado en {chosen}");
    }

    // =========================================================
    //  SPAWNEAR PREFABS EN EL SUELO (Raycast)
    // =========================================================
    void SpawnGroundPrefabs()
    {
        if (groundPrefabs == null || groundPrefabs.Length == 0)
        {
            Debug.LogWarning("[Terrain] No hay groundPrefabs asignados.");
            return;
        }

        int spawned = 0;
        int attempts = 0;
        int maxAttempts = groundPrefabCount * 10;

        while (spawned < groundPrefabCount && attempts < maxAttempts)
        {
            attempts++;
            float rx = Random.Range(5f, width - 5f) * cellSize;
            float rz = Random.Range(5f, depth - 5f) * cellSize;

            // Raycast hacia abajo para encontrar la superficie exacta
            Vector3 rayOrigin = new Vector3(rx, heightScale + 10f, rz);
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, heightScale + 20f))
            {
                GameObject prefab = groundPrefabs[Random.Range(0, groundPrefabs.Length)];
                Quaternion rot = Quaternion.FromToRotation(Vector3.up, hit.normal); // alinea a la normal
                GameObject go = Instantiate(prefab, hit.point, rot);
                go.name = $"GroundObject_{spawned}";
                spawned++;
            }
        }

        Debug.Log($"[Terrain] {spawned} objetos de suelo spawneados.");
    }

    // =========================================================
    //  SPAWNEAR PLATAFORMAS EN RANGO DE ALTURA
    // =========================================================
    void SpawnPlatforms()
    {
        if (platformPrefab == null)
        {
            Debug.LogWarning("[Terrain] No hay platformPrefab asignado.");
            return;
        }

        int spawned = 0;
        int attempts = 0;
        int maxAttempts = platformCount * 15;

        // Noise de segundo canal para distribuir plataformas naturalmente
        float platformNoiseOffset = Random.Range(0f, 9999f);

        while (spawned < platformCount && attempts < maxAttempts)
        {
            attempts++;
            int rx = Random.Range(3, width - 3);
            int rz = Random.Range(3, depth - 3);
            float terrainH = heightMap[rx, rz];

            // Filtro 1: la altura del terreno debe estar en el rango deseado
            if (terrainH < platformMinHeight || terrainH > platformMaxHeight)
                continue;

            // Filtro 2: noise como máscara de densidad (evita clusters muy densos)
            float density = Mathf.PerlinNoise(
                (rx + platformNoiseOffset) * 0.1f,
                (rz + platformNoiseOffset) * 0.1f);
            if (density < 0.55f) // threshold más alto = plataformas más espaciadas (pocas)
                continue;

            Vector3 pos = new Vector3(rx * cellSize, terrainH + platformHeightOffset, rz * cellSize);
            GameObject go = Instantiate(platformPrefab, pos, Quaternion.identity);
            go.name = $"Platform_{spawned}";
            spawned++;
        }

        Debug.Log($"[Terrain] {spawned} plataformas spawneadas (rango altura {platformMinHeight}-{platformMaxHeight}).");
    }

    // =========================================================
    //  DEBUG - Dibujar gizmos en editor
    // =========================================================
    void OnDrawGizmosSelected()
    {
        // Muestra el bounding box del terreno en el editor
        Gizmos.color = Color.green;
        Vector3 center = new Vector3(width * cellSize / 2f, heightScale / 2f, depth * cellSize / 2f);
        Gizmos.DrawWireCube(center, new Vector3(width * cellSize, heightScale, depth * cellSize));

        // Esquina del jugador
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(new Vector3(1f, 0f, 1f), 1f);

        // Esquinas posibles del fin de nivel
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(new Vector3((width - 1) * cellSize, 0f, cellSize), 1f);
        Gizmos.DrawSphere(new Vector3(cellSize, 0f, (depth - 1) * cellSize), 1f);
        Gizmos.DrawSphere(new Vector3((width - 1) * cellSize, 0f, (depth - 1) * cellSize), 1f);
    }
}
