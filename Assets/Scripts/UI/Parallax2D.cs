using UnityEngine;

///<remarks>
/// Author: AI
/// </remarks>
public class Parallax2D : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;
    
    [Header("Parallax Settings")]
    [Range(0f, 1f)] public float parallaxEffectMultiplier = 0.5f;
    public bool infiniteLoop = true;
    public float pixelsPerUnit = 100f; // For pixel-perfect rendering

    private Vector3 lastCameraPosition;
    private float textureUnitSizeX;
    private float textureUnitSizeY;

    void Start()
    {
        // Initialize camera reference if not assigned
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        lastCameraPosition = cameraTransform.position;

        // Calculate sprite dimensions for looping logic
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            Texture2D texture = sr.sprite.texture;
            if (texture != null)
            {
                textureUnitSizeX = (texture.width / sr.sprite.pixelsPerUnit) * transform.localScale.x;
                textureUnitSizeY = (texture.height / sr.sprite.pixelsPerUnit) * transform.localScale.y;
            }
        }
    }

    void LateUpdate()
    {
        // Calculate delta movement of the camera
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;

        // Move background layer based on parallax multiplier
        transform.position += new Vector3(
            deltaMovement.x * parallaxEffectMultiplier, 
            deltaMovement.y * parallaxEffectMultiplier, 
            0
        );

        // Update last position for next frame
        lastCameraPosition = cameraTransform.position;

        // Handle infinite looping
        if (infiniteLoop)
        {
            float offsetX = cameraTransform.position.x - transform.position.x;
            float offsetY = cameraTransform.position.y - transform.position.y;

            // Loop X axis
            if (Mathf.Abs(offsetX) >= textureUnitSizeX)
            {
                float moduloX = offsetX % textureUnitSizeX;
                transform.position = new Vector3(
                    cameraTransform.position.x - moduloX, 
                    transform.position.y, 
                    transform.position.z
                );
            }

            // Loop Y axis
            if (Mathf.Abs(offsetY) >= textureUnitSizeY)
            {
                float moduloY = offsetY % textureUnitSizeY;
                transform.position = new Vector3(
                    transform.position.x, 
                    cameraTransform.position.y - moduloY, 
                    transform.position.z
                );
            }
        }

        // Optional: Pixel-perfect clamping to prevent jitter
        // transform.position = PixelPerfectClamp(transform.position, pixelsPerUnit);
    }

    // Helper for pixel-perfect alignment (optional)
    private Vector3 PixelPerfectClamp(Vector3 locationVector, float pixelsPerUnit)
    {
        return new Vector3(
            Mathf.CeilToInt(locationVector.x * pixelsPerUnit) / pixelsPerUnit,
            Mathf.CeilToInt(locationVector.y * pixelsPerUnit) / pixelsPerUnit,
            Mathf.CeilToInt(locationVector.z * pixelsPerUnit) / pixelsPerUnit
        );
    }
}   