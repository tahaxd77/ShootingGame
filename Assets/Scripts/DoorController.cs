using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;


public class DoorController : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;  // The camera that shoots the raycast
    public Text interactionText;
    
    [Header("Raycast Settings")]
    public float raycastDistance = 3f;  // How far player can interact
    public LayerMask doorLayer;  // Only detect doors
    
    [Header("Door Animation Settings")]
    public float openAngle = 90f;
    public float animationSpeed = 2f;  
    public float doorOpenTime = 3f;  
    
    [Header("Debug")]
    public bool showDebugRay = true;
    
    private bool isOpen = false;
    private bool isAnimating = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    
    void Start()
    {
        // Store initial rotation as closed position
        closedRotation = transform.rotation;
        // Calculate open rotation (90 degrees around Y axis)
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
        
        // Hide interaction text at start
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
    
    void Update()
    {
        
        Ray ray = new Ray(playerCamera.position, playerCamera.forward);
        RaycastHit hit;
        
        
        if (showDebugRay)
            Debug.DrawRay(playerCamera.position, playerCamera.forward * raycastDistance, Color.red);
        
        // Check if raycast hits something within distance on door layer
        if (Physics.Raycast(ray, out hit, raycastDistance, doorLayer))
        {
            
            if (hit.transform == transform || hit.transform.parent == transform)
            {
                // Show interaction text
                if (interactionText != null && !isAnimating)
                    interactionText.gameObject.SetActive(true);
                
                // Check for P key press
                if (Input.GetKeyDown(KeyCode.P) && !isAnimating)
                {
                    StartCoroutine(OpenAndCloseDoor());
                }
            }
            else
            {
                // Hit something else, hide text
                if (interactionText != null)
                    interactionText.gameObject.SetActive(false);
            }
        }
        else
        {
            // Not looking at door, hide text
            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
    }
    
    IEnumerator OpenAndCloseDoor()
    {
        isAnimating = true;
        
        // Hide interaction text during animation
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        
        // Open door
        yield return StartCoroutine(AnimateDoor(closedRotation, openRotation));
        isOpen = true;
        
        // Wait while door is open
        yield return new WaitForSeconds(doorOpenTime);
        
        // Close door
        yield return StartCoroutine(AnimateDoor(openRotation, closedRotation));
        isOpen = false;
        
        isAnimating = false;
    }
    
    IEnumerator AnimateDoor(Quaternion from, Quaternion to)
    {
        float timeElapsed = 0f;
        
        while (timeElapsed < 1f)
        {
            timeElapsed += Time.deltaTime * animationSpeed;
            transform.rotation = Quaternion.Slerp(from, to, timeElapsed);
            yield return null;
        }
        
        // Ensure we end exactly at target rotation
        transform.rotation = to;
    }
}