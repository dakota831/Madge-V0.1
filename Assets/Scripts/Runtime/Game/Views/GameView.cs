using UnityEngine;

namespace Unity.Template.Multiplayer.NGO.Runtime
{
    /// <summary>
    /// Main View of the <see cref="GameApplication"></see>
    /// </summary>
    public class GameView : View<GameApplication>
    {
        internal MatchView Match => m_MatchView;

        [SerializeField]
        MatchView m_MatchView;

        internal MatchRecapView MatchRecap => m_MatchRecapView;

        [SerializeField]
        MatchRecapView m_MatchRecapView;

        [SerializeField]
        Camera gameCamera;

        void Awake()
        {
            if (App.IsDedicatedServer)
            {
                OnDedicatedServerDestroyViews();
                return;
            }

            Debug.Log("GameView Awake() called - setting up camera...");
            SetupCamera();
        }

        void SetupCamera()
        {
            // Find the camera if not assigned
            if (gameCamera == null)
            {
                gameCamera = GetComponentInChildren<Camera>();
            }

            if (gameCamera != null)
            {
                // Set camera to user's preferred position
                gameCamera.transform.position = new Vector3(1.83f, 12f, 4.71f); // User's preferred position
                gameCamera.transform.rotation = Quaternion.Euler(90, 0, 0); // Same as editor
                gameCamera.orthographic = true; // Same as editor
                gameCamera.orthographicSize = 7f; // Larger size for better view
                gameCamera.clearFlags = CameraClearFlags.SolidColor; // Clear with solid color
                gameCamera.backgroundColor = Color.gray; // Gray background
                gameCamera.nearClipPlane = 0.3f; // Same as editor
                gameCamera.farClipPlane = 1000f; // Same as editor
                gameCamera.cullingMask = ~0; // Set culling mask to render EVERYTHING!
                
                Debug.Log($"Camera set up: Pos={gameCamera.transform.position}, Rot={gameCamera.transform.rotation.eulerAngles}, Orthographic={gameCamera.orthographic}, Size={gameCamera.orthographicSize}, Near={gameCamera.nearClipPlane}, Far={gameCamera.farClipPlane}");
                Debug.Log($"Camera enabled: {gameCamera.enabled}, Camera depth: {gameCamera.depth}, Camera culling mask: {gameCamera.cullingMask}");
            }
            else
            {
                Debug.LogWarning("No camera found in GameView");
            }
        }

        void OnDedicatedServerDestroyViews()
        {
            Destroy(gameObject);
        }
    }
}
