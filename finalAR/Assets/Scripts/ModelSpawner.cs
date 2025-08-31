using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class ModelSpawner : MonoBehaviour
{
    // A list of all our models (ScriptableObjects)
    [SerializeField] private List<Model> models;

    // The prefab for the UI button
    [SerializeField] private GameObject modelButtonPrefab;

    // The parent object for the UI buttons (the "Content" object)
    [SerializeField] private Transform buttonParent;

    // Reference to the AR Raycast Manager
    [SerializeField] private ARRaycastManager arRaycastManager;

    // The currently selected model prefab to place
    private GameObject selectedModelPrefab;

    void Start()
    {
        // Create a UI button for each model in our list
        foreach (var model in models)
        {
            // Instantiate the button
            // --- REPLACEMENT CODE ---
            GameObject buttonInstance = Instantiate(modelButtonPrefab);
            buttonInstance.transform.SetParent(buttonParent, false);

            // Set the button's image to the model's icon
            buttonInstance.GetComponent<Image>().sprite = model.modelIcon;

            // Add a listener to the button to handle clicks
            buttonInstance.GetComponent<Button>().onClick.AddListener(() => SelectModel(model.modelPrefab));
        }
    }

    void Update()
    {
        // If no model is selected, do nothing.
        if (selectedModelPrefab == null)
        {
            return;
        }

        // This variable will hold the screen position of our input
        Vector2 inputPosition;

        // Check if we are using the Unity Editor or a mobile device
#if UNITY_EDITOR
        // Use the mouse position for the editor
        if (Input.GetMouseButtonDown(0))
        {
            inputPosition = Input.mousePosition;
        }
        else
        {
            return; // If mouse is not clicked, do nothing
        }
#else
    // Use the touch position for mobile
    if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
    {
        inputPosition = Input.GetTouch(0).position;
    }
    else
    {
        return; // If not touched, do nothing
    }
#endif

        // Raycast from the input position to see if we hit a plane
        List<ARRaycastHit> hits = new List<ARRaycastHit>();
        if (arRaycastManager.Raycast(inputPosition, hits, UnityEngine.XR.ARSubsystems.TrackableType.PlaneWithinPolygon))
        {
            // We hit a plane! Place the object at the hit pose.
            Pose hitPose = hits[0].pose;
            Instantiate(selectedModelPrefab, hitPose.position, hitPose.rotation);
            Debug.Log("Model placed!"); // Added a log to confirm placement
        }
    }

    // This method is called when a UI button is clicked
    private void SelectModel(GameObject modelPrefab)
    {
        Debug.Log("Selected model: " + modelPrefab.name);
        selectedModelPrefab = modelPrefab;
    }
}