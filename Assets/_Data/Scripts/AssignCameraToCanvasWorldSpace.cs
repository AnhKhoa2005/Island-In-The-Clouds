using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssignCameraToCanvasWorldSpace : MonoBehaviour
{
    [SerializeField] private Canvas worldSpaceCanvas;

    void Awake()
    {
        if (worldSpaceCanvas == null)
            worldSpaceCanvas = GetComponent<Canvas>();

        if (worldSpaceCanvas != null && worldSpaceCanvas.renderMode == RenderMode.WorldSpace)
            worldSpaceCanvas.worldCamera = Camera.main;
    }
}
