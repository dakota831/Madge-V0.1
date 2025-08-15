using UnityEngine;

namespace Unity.Template.Multiplayer.NGO.Runtime
{
    public class BoardGridGenerator : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private int gridSize = 10;
        [SerializeField] private float tileSize = 1f;
        [SerializeField] private float tileSpacing = 0.1f;
        
        [Header("Section Settings")]
        [SerializeField] private Transform topLeftSection;
        [SerializeField] private Transform topRightSection;
        [SerializeField] private Transform bottomLeftSection;
        [SerializeField] private Transform bottomRightSection;
        
        private GameObject[,] gridTiles;
        
        void Start()
        {
            Debug.Log("BoardGridGenerator Start() called!");
            
            if (tilePrefab == null)
            {
                Debug.LogError("Tile prefab not assigned!");
                return;
            }
            
            if (topLeftSection == null || topRightSection == null || bottomLeftSection == null || bottomRightSection == null)
            {
                Debug.LogError("One or more sections not assigned!");
                return;
            }
            
            Debug.Log("All components assigned, generating grid...");
            GenerateGrid();
        }


        
        void GenerateGrid()
        {
            gridTiles = new GameObject[gridSize, gridSize];
            
            for (int x = 0; x < gridSize; x++)
            {
                for (int z = 0; z < gridSize; z++)
                {
                    // Calculate position
                    float xPos = x * (tileSize + tileSpacing);
                    float zPos = z * (tileSize + tileSpacing);
                    
                    // Create tile
                    GameObject tile = Instantiate(tilePrefab, new Vector3(xPos, 0, zPos), Quaternion.identity);
                    tile.name = $"Tile_{x}_{z}";
                    
                    // Determine which section this tile belongs to
                    Transform parentSection = GetSectionForPosition(x, z);
                    tile.transform.SetParent(parentSection);
                    
                    // Store reference
                    gridTiles[x, z] = tile;
                }
            }
            
            Debug.Log($"Generated {gridSize}x{gridSize} grid with {gridSize * gridSize} tiles");
            
            // Debug: Check first few tile positions
            if (gridTiles[0, 0] != null)
            {
                Debug.Log($"First tile position: {gridTiles[0, 0].transform.position}");
                Debug.Log($"Last tile position: {gridTiles[gridSize-1, gridSize-1].transform.position}");
                
                // Check if tiles have renderers and materials
                Renderer firstTileRenderer = gridTiles[0, 0].GetComponentInChildren<Renderer>();
                if (firstTileRenderer != null)
                {
                    Debug.Log($"First tile has renderer: {firstTileRenderer.enabled}");
                    Debug.Log($"First tile material: {firstTileRenderer.material.name}");
                    Debug.Log($"First tile is visible: {firstTileRenderer.isVisible}");
                    Debug.Log($"First tile GameObject active: {gridTiles[0, 0].activeInHierarchy}");
                    Debug.Log($"First tile renderer GameObject active: {firstTileRenderer.gameObject.activeInHierarchy}");
                    Debug.Log($"First tile world position: {gridTiles[0, 0].transform.position}");
                    Debug.Log($"First tile local position: {gridTiles[0, 0].transform.localPosition}");
                    Debug.Log($"First tile scale: {gridTiles[0, 0].transform.localScale}");
                }
                else
                {
                    Debug.LogError("First tile has no renderer component!");
                    // Let's check what components the tile actually has
                    Component[] components = gridTiles[0, 0].GetComponents<Component>();
                    Debug.Log($"First tile components: {components.Length}");
                    foreach (Component comp in components)
                    {
                        Debug.Log($"  - {comp.GetType().Name}");
                    }
                    
                    // Check children
                    Transform[] children = gridTiles[0, 0].GetComponentsInChildren<Transform>();
                    Debug.Log($"First tile children: {children.Length}");
                    foreach (Transform child in children)
                    {
                        Debug.Log($"  - {child.name}");
                        Renderer childRenderer = child.GetComponent<Renderer>();
                        if (childRenderer != null)
                        {
                            Debug.Log($"    Has renderer: {childRenderer.enabled}");
                        }
                    }
                }
            }
        }
        
        Transform GetSectionForPosition(int x, int z)
        {
            int sectionSize = gridSize / 2; // 5 for 10x10 grid
            
            if (x < sectionSize && z < sectionSize)
                return topLeftSection;
            else if (x >= sectionSize && z < sectionSize)
                return topRightSection;
            else if (x < sectionSize && z >= sectionSize)
                return bottomLeftSection;
            else
                return bottomRightSection;
        }
        
        // Public methods for board manipulation
        public void RotateSection(Transform section, int degrees)
        {
            section.Rotate(0, degrees, 0);
        }
        
        public void SwapSections(Transform section1, Transform section2)
        {
            Vector3 tempPosition = section1.position;
            Quaternion tempRotation = section1.rotation;
            
            section1.position = section2.position;
            section1.rotation = section2.rotation;
            
            section2.position = tempPosition;
            section2.rotation = tempRotation;
        }
        
        public GameObject GetTile(int x, int z)
        {
            if (x >= 0 && x < gridSize && z >= 0 && z < gridSize)
                return gridTiles[x, z];
            return null;
        }
    }
}
