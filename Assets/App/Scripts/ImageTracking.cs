using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class ImageTracking : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager = default;
    //public GameObject TogleButton;
    //public GameObject TogleButton_2;


    private void Awake()
    {
        if (trackedImageManager)
            return;
            
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    private void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnImageChanged;
        //TogleButton.SetActive(true);
    }

    private void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnImageChanged;
        //TogleButton.SetActive(false);
    }

    private void Start()
    {
        ObjectLibrary.instance.GenerateLibrary();
    }

    private void OnImageChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var added in eventArgs.added)
        {
            AddObject(added.referenceImage.name);
        }

        foreach (var updated in eventArgs.updated)
        {
            UpdateObject(updated);
        }

        foreach (var removed in eventArgs.removed)
        {
            Destroy(removed.gameObject);
        }
    }

    private void AddObject(string id)
    {
        ObjectLibrary.instance.objects[id].SetActive(true);
    }

    private void UpdateObject(ARTrackedImage trackedImage)
    {
        if (trackedImage.trackingState == TrackingState.Tracking)
        {
            //TogleButton.SetActive(true);
            //TogleButton_2.SetActive(true);
            ObjectLibrary.instance.objects[trackedImage.referenceImage.name].SetActive(true);
            ObjectLibrary.instance.objects[trackedImage.referenceImage.name].transform.position = trackedImage.transform.position;
            ObjectLibrary.instance.objects[trackedImage.referenceImage.name].transform.rotation = trackedImage.transform.rotation;
        }
        else
        {
            //TogleButton.SetActive(false);
            //TogleButton_2.SetActive(false);
            ObjectLibrary.instance.objects[trackedImage.referenceImage.name].SetActive(false);
        }
    }
}