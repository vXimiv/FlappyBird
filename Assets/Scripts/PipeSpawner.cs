using Unity.VisualScripting;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    private Camera mainCamera;
    private float spawnXPosition = 10f;
    private float spawnOffset = 1f;
    private float despawnXPosition = -10f;
    private bool isSpawning;
    private float spawnTimer;
    private float spawnInterval = 2f;
    [SerializeField] private GameObject pipePrefab;
    private float minYPosition = -2f;
    private float maxYPosition = 2f;
    private float gapSize = 3f;
    private float pipeSpeed = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void StartSpawning()
    {
        isSpawning = true;
        spawnTimer = 0f;
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    public void ClearPipes()
    {
        // Destroy all existing pipes
        var pipes = GameObject.FindGameObjectsWithTag("Pipe");
        foreach (var pipe in pipes) {
            Destroy(pipe);
        }
    }

    public void ClearScoreZones() {
        var scoreZones = GameObject.FindGameObjectsWithTag("ScoreZone");
        foreach (var scoreZone in scoreZones) {
            Destroy(scoreZone);
        }
    }
    
    void Start()
    {
        mainCamera = Camera.main;
        CalculateSpawnPositions();
    }

    private void CalculateSpawnPositions()
    {
        if (mainCamera == null) return;

        // Get camera's orthographic size and aspect ratio
        var orthographicSize = mainCamera.orthographicSize;
        var aspectRatio = (float)Screen.width / Screen.height;

        // Calculate visible world width and height
        var visibleHeight = orthographicSize * 2f;
        var visibleWidth = visibleHeight * aspectRatio;

        // Calculate spawn position (just off the right edge of screen)
        spawnXPosition = visibleWidth / 2f + spawnOffset;

        // Calculate despawn position (just off the left edge of screen)
        despawnXPosition = -visibleWidth / 2f - spawnOffset;

        Debug.Log($"Auto-calculated spawn positions: Spawn X = {spawnXPosition}, Despawn X = {despawnXPosition}");
    }

    // Update is called once per frame
    void Update()
    {
        if (isSpawning)
        {
            Debug.LogWarning("is spawning");
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                Debug.LogWarning("spawn pipe");
                SpawnPipe();
                spawnTimer = 0f;
            }
        }
    }

    private void SpawnPipe()
    {
        if (pipePrefab == null) return;
        
        Debug.LogWarning("spawn pipe 2");
 
        // Random Y position for the gap center
        var gapYPosition = Random.Range(minYPosition, maxYPosition);

        // Get pipe height from prefab (using SpriteRenderer or Collider2D bounds)
        var prefabPipeHeight = GetPipeHeight(pipePrefab);

        // Calculate required pipe height to extend off screen
        var requiredPipeHeight = GetRequiredPipeHeight();

        // Calculate scale factor to make pipes tall enough
        var scaleY = requiredPipeHeight / prefabPipeHeight;
        var pipeHeight = requiredPipeHeight; // Use scaled height for positioning

        // Calculate positions so there's a gap between pipe edges
        // Top pipe: position so its bottom edge is at gapYPosition + gapSize/2
        var topPipeY = gapYPosition + gapSize / 2f + pipeHeight / 2f;

        // Bottom pipe: position so its top edge is at gapYPosition - gapSize/2
        var bottomPipeY = gapYPosition - gapSize / 2f - pipeHeight / 2f;

        // Spawn top pipe
        var topPipe = Instantiate(pipePrefab, new Vector3(spawnXPosition, topPipeY, 0), Quaternion.identity);
        topPipe.transform.localScale = new Vector3(1, -scaleY, 1); // Flip and scale top pipe
        topPipe.tag = PipeTag;
        topPipe.GetComponent<SpriteRenderer>().sortingLayerName = PipeLayer;

        // Spawn bottom pipe
        var bottomPipe = Instantiate(pipePrefab, new Vector3(spawnXPosition, bottomPipeY, 0), Quaternion.identity);
        bottomPipe.transform.localScale = new Vector3(1, scaleY, 1); // Scale bottom pipe
        bottomPipe.tag = PipeTag;
        bottomPipe.GetComponent<SpriteRenderer>().sortingLayerName = PipeLayer;

        // Add pipe movement component (or use existing if already attached to prefab)
        var topMovement = topPipe.GetComponent<PipeMovement>();
        if (topMovement == null)
        {
            topMovement = topPipe.AddComponent<PipeMovement>();
        }

        topMovement.Initialize(pipeSpeed, despawnXPosition);

        var bottomMovement = bottomPipe.GetComponent<PipeMovement>();
        if (bottomMovement == null)
        {
            bottomMovement = bottomPipe.AddComponent<PipeMovement>();
        }

        bottomMovement.Initialize(pipeSpeed, despawnXPosition);

        // Create score zone between pipes
        CreateScoreZone(gapYPosition);
    }

    private const string PipeLayer = "Ground";
    private const string PipeTag = "Pipe";

    private void CreateScoreZone(float yPosition)
    {
        var scoreZone = new GameObject("ScoreZone");
        // Position score zone slightly ahead of pipes
        // This ensures scoring happens when bird's center is between the pipes
        // Adjust this offset to fine-tune when scoring triggers
        scoreZone.transform.position = new Vector3(spawnXPosition + 0.3f, yPosition, 0);
        scoreZone.tag = "ScoreZone";

        var collider = scoreZone.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        // Make score zone narrow - triggers when bird's center enters
        // Narrower zone = more precise timing (triggers closer to when center passes through)
        collider.size = new Vector2(0.5f, gapSize);
    
        // Add movement to score zone
        var scoreMovement = scoreZone.AddComponent<PipeMovement>();
        scoreMovement.Initialize(pipeSpeed, despawnXPosition);
    }

    private float GetRequiredPipeHeight() {
        if (mainCamera == null) return 10f; // Default fallback

        // Get camera's orthographic size
        var orthographicSize = mainCamera.orthographicSize;
    
        // Calculate visible world height
        var visibleHeight = orthographicSize * 2f;

        // Pipes need to extend from top/bottom of screen plus some extra for safety
        // Each pipe needs to be at least half the screen height + gap/2 + some extra
        var minPipeHeight = visibleHeight / 2f + gapSize / 2f + 1f; // Extra 1 unit for safety

        return minPipeHeight;
    }

    private float GetPipeHeight(GameObject pipe) {
        // Try to get height from SpriteRenderer
        var spriteRenderer = pipe.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && spriteRenderer.sprite != null) {
            return spriteRenderer.bounds.size.y;
        }

        // Try to get height from Collider2D
        var collider = pipe.GetComponent<Collider2D>();
        return collider != null ? collider.bounds.size.y : 5f;
    }
}