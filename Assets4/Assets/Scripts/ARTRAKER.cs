using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTRAKER : MonoBehaviour
{
    public ARTrackedImageManager imageManager;
    public GameObject contentPrefab;

    private void OnEnable()
    {
        imageManager.trackedImagesChanged += OnChanged;
    }

    private void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnChanged;
    }

    void OnChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var image in args.added)
        {
            Instantiate(contentPrefab, image.transform);
        }

        foreach (var image in args.updated)
        {
            if (image.transform.childCount > 0)
            {
                var obj = image.transform.GetChild(0).gameObject;
                obj.SetActive(image.trackingState == TrackingState.Tracking);
            }
        }

        foreach (var image in args.removed)
        {
            // Optional: handle removed images
        }
    }
}