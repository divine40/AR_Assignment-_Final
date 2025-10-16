using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(ARRaycastManager))]
[RequireComponent(typeof(ARPlaneManager))]
public class ARPlacementController : MonoBehaviour
{
    public GameObject objectToPlacePrefab;

    [Header("UI")]
    public GameObject colorSelectorUI;
    public GraphicRaycaster graphicRaycaster;
    public TextMeshProUGUI instructionalText;

    private ARRaycastManager arRaycastManager;
    private ARPlaneManager arPlaneManager;

    private GameObject spawnedObject;
    private bool isObjectPlaced = false;
    private Renderer spawnedObjectRenderer;

    void Awake()
    {
        arRaycastManager = GetComponent<ARRaycastManager>();
        arPlaneManager = GetComponent<ARPlaneManager>();
    }

    void OnEnable()
    {
        arPlaneManager.planesChanged += OnPlanesChanged;
    }

    void OnDisable()
    {
        arPlaneManager.planesChanged -= OnPlanesChanged;
    }

    void Start()
    {
        if (colorSelectorUI != null) colorSelectorUI.SetActive(false);
        if (graphicRaycaster != null) graphicRaycaster.enabled = false;
        if (instructionalText != null) instructionalText.gameObject.SetActive(true);
    }

    private void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        if (args.added.Count > 0 && instructionalText != null && instructionalText.gameObject.activeSelf)
        {
            instructionalText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!isObjectPlaced && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId)) return;
            PlaceObject(Input.GetTouch(0).position);
        }
    }

    private void PlaceObject(Vector2 touchPosition)
    {
        List<ARRaycastHit> hits = new List<ARRaycastHit>();
        if (arRaycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            var hitPose = hits[0].pose;
            spawnedObject = Instantiate(objectToPlacePrefab, hitPose.position + (hitPose.up * 0.05f), hitPose.rotation);
            spawnedObjectRenderer = spawnedObject.GetComponent<Renderer>();
            isObjectPlaced = true;

            if (colorSelectorUI != null)
            {
                colorSelectorUI.SetActive(true);
                if (graphicRaycaster != null) graphicRaycaster.enabled = true;
            }

            // Turn off plane detection.
            SetPlaneDetection(false);
        }
    }

    /// <summary>
    /// This is the new function for the Reset button.
    /// </summary>
    public void ResetExperience()
    {
        // Destroy the spawned object if it exists.
        if (spawnedObject != null)
        {
            Destroy(spawnedObject);
            spawnedObject = null; // Clear the reference
        }

        // Reset the placement flag.
        isObjectPlaced = false;

        // Hide the color/reset UI.
        if (colorSelectorUI != null)
        {
            colorSelectorUI.SetActive(false);
        }

        // Disable the UI raycaster so it doesn't block AR taps.
        if (graphicRaycaster != null)
        {
            graphicRaycaster.enabled = false;
        }

        // Re-enable plane detection so the user can scan again.
        SetPlaneDetection(true);
    }

    // This helper function now controls both showing and hiding planes.
    private void SetPlaneDetection(bool enabled)
    {
        arPlaneManager.enabled = enabled;
        foreach (var plane in arPlaneManager.trackables)
        {
            plane.gameObject.SetActive(enabled);
        }
    }

    // --- Color Functions (Unchanged) ---
    private void ChangeObjectColor(Color color) { if (spawnedObjectRenderer != null) spawnedObjectRenderer.material.color = color; }
    public void SetColorRed() { ChangeObjectColor(Color.red); }
    public void SetColorGreen() { ChangeObjectColor(Color.green); }
    public void SetColorBlue() { ChangeObjectColor(Color.blue); }
}