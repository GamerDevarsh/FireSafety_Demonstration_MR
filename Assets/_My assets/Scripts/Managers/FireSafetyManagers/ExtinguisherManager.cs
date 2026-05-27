using Meta.XR.MRUtilityKit;
using System.Collections.Generic;
using UnityEngine;

public class ExtinguisherManager : MonoBehaviour
{
    [SerializeField] private List<ExtinguisherTypeSO> extinguisherTypes;
    [SerializeField] private MRUK.RoomFilter spawnOnStart = MRUK.RoomFilter.CurrentRoomOnly;
    [SerializeField] private FindSpawnPositions.SpawnLocation spawnLocation = FindSpawnPositions.SpawnLocation.OnTopOfSurfaces;
    [SerializeField] private int maxIterations = 1000;
    [SerializeField] private bool checkOverlaps = true;
    [SerializeField] private float overrideBounds = -1f;
    [SerializeField] private LayerMask layerMask = -1;
    [SerializeField] private float surfaceClearanceDistance = 0.1f;
    [SerializeField] private MRUKAnchor.SceneLabels labels = ~(MRUKAnchor.SceneLabels)0;

    private GameObject currentExtinguisher;
    private ExtinguisherComponent currentExtinguisherComponent;
    private MRUKRoom currentRoom;
    private Transform cameraTransform;

    float centerOffset;
    [SerializeField] private Transform referencePoint; // Reference to the empty GameObject under OVRCameraRig
    [SerializeField] private Vector2 extinguisherOffsetFromReference = new Vector2(0f, 0f); // x, y distance to the right of ReferencePoint

    private void Awake()
    {
        cameraTransform = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor")?.transform;
        //referencePoint = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor/ReferencePoint")?.transform;

        if (cameraTransform == null)
        {
            Debug.LogError("Camera transform (OVRCameraRig/TrackingSpace/CenterEyeAnchor) not found!", this);
        }
        if (referencePoint == null)
        {
            Debug.LogError("ReferencePoint not found under OVRCameraRig!", this);
        }
    }

    private void Start()
    {
        if (MRUK.Instance && spawnOnStart != MRUK.RoomFilter.None)
        {
            MRUK.Instance.RegisterSceneLoadedCallback(() =>
            {
                if (spawnOnStart == MRUK.RoomFilter.CurrentRoomOnly)
                {
                    currentRoom = MRUK.Instance.GetCurrentRoom();
                }
            });
        }
    }

    public void SpawnExtinguisher(ExtinguisherType type)
    {
        if (currentRoom == null) return;

        ClearExtinguishers();
        var extinguisherTypeSO = extinguisherTypes.Find(et => et.Type == type);
        if (extinguisherTypeSO == null || extinguisherTypeSO.ExtinguisherPrefab == null) return;

        SpawnObject(extinguisherTypeSO.ExtinguisherPrefab, extinguisherTypeSO.spawnXOffset, extinguisherTypeSO.spawnYOffset);
        currentExtinguisherComponent = currentExtinguisher.GetComponent<ExtinguisherComponent>();
    }

    private void SpawnObject(GameObject prefab, float xOffset, float yOffset)
    {
        var prefabBounds = Utilities.GetPrefabBounds(prefab);
        float minRadius = 0.0f;
        const float clearanceDistance = 0.01f;
        float baseOffset = -prefabBounds?.min.y ?? 0.0f;
        float centerOffset = prefabBounds?.center.y ?? 0.0f;
        Bounds adjustedBounds = new();

        if (prefabBounds.HasValue)
        {
            minRadius = Mathf.Min(-prefabBounds.Value.min.x, -prefabBounds.Value.min.z, prefabBounds.Value.max.x, prefabBounds.Value.max.z);
            if (minRadius < 0f) minRadius = 0f;

            var min = prefabBounds.Value.min;
            var max = prefabBounds.Value.max;
            min.y += clearanceDistance;
            if (max.y < min.y) max.y = min.y;

            adjustedBounds.SetMinMax(min, max);
            if (overrideBounds > 0)
            {
                Vector3 center = new Vector3(0f, clearanceDistance, 0f);
                Vector3 size = new Vector3(overrideBounds * 2f, clearanceDistance * 2f, overrideBounds * 2f);
                adjustedBounds = new Bounds(center, size);
            }
        }

        bool foundValidSpawnPosition = false;
        Vector3 spawnPosition = Vector3.zero;
        Vector3 spawnNormal = Vector3.zero;

        // Use ReferencePoint as the base position
        if (referencePoint != null)
        {
            // Position x, y distance to the right of ReferencePoint
            spawnPosition = referencePoint.position + referencePoint.right * extinguisherOffsetFromReference.x + referencePoint.forward * (extinguisherOffsetFromReference.y);
            spawnNormal = Vector3.up;
            foundValidSpawnPosition = true;
        }
        //else
        //{
        //    Debug.LogWarning("ReferencePoint not found, falling back to default position.");
        //    spawnPosition = new Vector3(0, 0.5f, 0.5f); // Fallback position
        //    spawnNormal = Vector3.up;
        //    foundValidSpawnPosition = true;
        //}

        // Comment out the original random spawning logic for testing
        /*
        for (int j = 0; j < maxIterations; ++j)
        {
            if (spawnLocation == FindSpawnPositions.SpawnLocation.Floating)
            {
                var randomPos = currentRoom.GenerateRandomPositionInRoom(minRadius, true);
                if (!randomPos.HasValue) break;
                spawnPosition = randomPos.Value;
            }
            else
            {
                MRUK.SurfaceType surfaceType = 0;
                switch (spawnLocation)
                {
                    case FindSpawnPositions.SpawnLocation.AnySurface:
                        surfaceType |= MRUK.SurfaceType.FACING_UP;
                        surfaceType |= MRUK.SurfaceType.VERTICAL;
                        surfaceType |= MRUK.SurfaceType.FACING_DOWN;
                        break;
                    case FindSpawnPositions.SpawnLocation.VerticalSurfaces:
                        surfaceType |= MRUK.SurfaceType.VERTICAL;
                        break;
                    case FindSpawnPositions.SpawnLocation.OnTopOfSurfaces:
                        surfaceType |= MRUK.SurfaceType.FACING_UP;
                        break;
                    case FindSpawnPositions.SpawnLocation.HangingDown:
                        surfaceType |= MRUK.SurfaceType.FACING_DOWN;
                        break;
                }

                if (currentRoom.GenerateRandomPositionOnSurface(surfaceType, minRadius, new LabelFilter(labels), out var pos, out var normal))
                {
                    spawnPosition = pos + normal * baseOffset;
                    spawnNormal = normal;
                    var center = spawnPosition + normal * centerOffset;
                    if (!currentRoom.IsPositionInRoom(center) || currentRoom.IsPositionInSceneVolume(center)) continue;
                    if (currentRoom.Raycast(new Ray(pos, normal), surfaceClearanceDistance, out _)) continue;
                }
            }

            Quaternion spawnRotation = Quaternion.FromToRotation(Vector3.up, spawnNormal);
            if (checkOverlaps && prefabBounds.HasValue)
            {
                if (Physics.CheckBox(spawnPosition + spawnRotation * adjustedBounds.center, adjustedBounds.extents, spawnRotation, layerMask, QueryTriggerInteraction.Ignore))
                    continue;
            }

            foundValidSpawnPosition = true;
            currentExtinguisher = Instantiate(prefab, spawnPosition, spawnRotation, transform);
            break;
        }

        if (!foundValidSpawnPosition)
        {
            Debug.LogWarning($"Failed to find valid spawn position for extinguisher after {maxIterations} iterations.");
        }
        */

        // Calculate the rotation to face the user
        Quaternion spawnRotation = Quaternion.identity;

        spawnPosition = new Vector3(spawnPosition.x, yOffset, spawnPosition.z);
        //   spawnPosition.y = 1;

        Debug.LogError($"Spawn Position: {spawnPosition}");
        if (cameraTransform != null)
        {
            Vector3 directionToCamera = cameraTransform.position - spawnPosition;
            directionToCamera.y = 0;
            if (directionToCamera.sqrMagnitude > 0.01f)
            {
                spawnRotation = Quaternion.LookRotation(directionToCamera.normalized);
            }
        }
        spawnRotation *= Quaternion.FromToRotation(Vector3.up, spawnNormal);

        // Spawn the extinguisher with the calculated position and rotation
        currentExtinguisher = Instantiate(prefab, spawnPosition, spawnRotation, transform);
    }

    public void ClearExtinguishers()
    {
        if (currentExtinguisher != null)
        {
            Destroy(currentExtinguisher);
            currentExtinguisher = null;
            currentExtinguisherComponent = null;
        }
    }

    public void SetTutorialUIVisibility(bool isVisible)
    {
        if (currentExtinguisherComponent != null)
        {
            currentExtinguisherComponent.SetTutorialUIVisibility(isVisible);
        }
    }
    //private void Awake()
    //{
    //    cameraTransform = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor")?.transform;
    //    //referencePoint = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor/ReferencePoint")?.transform;

    //    if (cameraTransform == null)
    //    {
    //        Debug.LogError("Camera transform (OVRCameraRig/TrackingSpace/CenterEyeAnchor) not found!", this);
    //    }
    //    if (referencePoint == null)
    //    {
    //        Debug.LogError("ReferencePoint not found under OVRCameraRig!", this);
    //    }
    //}

    //private void Start()
    //{
    //    if (MRUK.Instance && spawnOnStart != MRUK.RoomFilter.None)
    //    {
    //        MRUK.Instance.RegisterSceneLoadedCallback(() =>
    //        {
    //            if (spawnOnStart == MRUK.RoomFilter.CurrentRoomOnly)
    //            {
    //                currentRoom = MRUK.Instance.GetCurrentRoom();
    //            }
    //        });
    //    }
    //}

    //public void SpawnExtinguisher(ExtinguisherType type)
    //{
    //    if (currentRoom == null) return;

    //    ClearExtinguishers();
    //    var extinguisherTypeSO = extinguisherTypes.Find(et => et.Type == type);
    //    if (extinguisherTypeSO == null || extinguisherTypeSO.ExtinguisherPrefab == null) return;

    //    SpawnObject(extinguisherTypeSO.ExtinguisherPrefab);
    //    currentExtinguisherComponent = currentExtinguisher.GetComponent<ExtinguisherComponent>();
    //}

    //private void SpawnObject(GameObject prefab)
    //{
    //    var prefabBounds = Utilities.GetPrefabBounds(prefab);
    //    float minRadius = 0.0f;
    //    const float clearanceDistance = 0.01f;
    //    float baseOffset = -prefabBounds?.min.y ?? 0.0f;
    //    float centerOffset = prefabBounds?.center.y ?? 0.0f;
    //    Bounds adjustedBounds = new();

    //    if (prefabBounds.HasValue)
    //    {
    //        minRadius = Mathf.Min(-prefabBounds.Value.min.x, -prefabBounds.Value.min.z, prefabBounds.Value.max.x, prefabBounds.Value.max.z);
    //        if (minRadius < 0f) minRadius = 0f;

    //        var min = prefabBounds.Value.min;
    //        var max = prefabBounds.Value.max;
    //        min.y += clearanceDistance;
    //        if (max.y < min.y) max.y = min.y;

    //        adjustedBounds.SetMinMax(min, max);
    //        if (overrideBounds > 0)
    //        {
    //            Vector3 center = new Vector3(0f, clearanceDistance, 0f);
    //            Vector3 size = new Vector3(overrideBounds * 2f, clearanceDistance * 2f, overrideBounds * 2f);
    //            adjustedBounds = new Bounds(center, size);
    //        }
    //    }

    //    bool foundValidSpawnPosition = false;
    //    Vector3 spawnPosition = Vector3.zero;
    //    Vector3 spawnNormal = Vector3.zero;

    //    // Use ReferencePoint as the base position
    //    if (referencePoint != null)
    //    {
    //        // Position x, y distance to the right of ReferencePoint
    //        spawnPosition = referencePoint.position + referencePoint.right * extinguisherOffsetFromReference.x + referencePoint.forward * extinguisherOffsetFromReference.y;
    //        spawnNormal = Vector3.up;
    //        foundValidSpawnPosition = true;
    //    }
    //    else
    //    {
    //        Debug.LogWarning("ReferencePoint not found, falling back to default position.");
    //        spawnPosition = new Vector3(0, 0.5f, 0.5f); // Fallback position
    //        spawnNormal = Vector3.up;
    //        foundValidSpawnPosition = true;
    //    }

    //    // Comment out the original random spawning logic for testing
    //    /*
    //    for (int j = 0; j < maxIterations; ++j)
    //    {
    //        if (spawnLocation == FindSpawnPositions.SpawnLocation.Floating)
    //        {
    //            var randomPos = currentRoom.GenerateRandomPositionInRoom(minRadius, true);
    //            if (!randomPos.HasValue) break;
    //            spawnPosition = randomPos.Value;
    //        }
    //        else
    //        {
    //            MRUK.SurfaceType surfaceType = 0;
    //            switch (spawnLocation)
    //            {
    //                case FindSpawnPositions.SpawnLocation.AnySurface:
    //                    surfaceType |= MRUK.SurfaceType.FACING_UP;
    //                    surfaceType |= MRUK.SurfaceType.VERTICAL;
    //                    surfaceType |= MRUK.SurfaceType.FACING_DOWN;
    //                    break;
    //                case FindSpawnPositions.SpawnLocation.VerticalSurfaces:
    //                    surfaceType |= MRUK.SurfaceType.VERTICAL;
    //                    break;
    //                case FindSpawnPositions.SpawnLocation.OnTopOfSurfaces:
    //                    surfaceType |= MRUK.SurfaceType.FACING_UP;
    //                    break;
    //                case FindSpawnPositions.SpawnLocation.HangingDown:
    //                    surfaceType |= MRUK.SurfaceType.FACING_DOWN;
    //                    break;
    //            }

    //            if (currentRoom.GenerateRandomPositionOnSurface(surfaceType, minRadius, new LabelFilter(labels), out var pos, out var normal))
    //            {
    //                spawnPosition = pos + normal * baseOffset;
    //                spawnNormal = normal;
    //                var center = spawnPosition + normal * centerOffset;
    //                if (!currentRoom.IsPositionInRoom(center) || currentRoom.IsPositionInSceneVolume(center)) continue;
    //                if (currentRoom.Raycast(new Ray(pos, normal), surfaceClearanceDistance, out _)) continue;
    //            }
    //        }

    //        Quaternion spawnRotation = Quaternion.FromToRotation(Vector3.up, spawnNormal);
    //        if (checkOverlaps && prefabBounds.HasValue)
    //        {
    //            if (Physics.CheckBox(spawnPosition + spawnRotation * adjustedBounds.center, adjustedBounds.extents, spawnRotation, layerMask, QueryTriggerInteraction.Ignore))
    //                continue;
    //        }

    //        foundValidSpawnPosition = true;
    //        currentExtinguisher = Instantiate(prefab, spawnPosition, spawnRotation, transform);
    //        break;
    //    }

    //    if (!foundValidSpawnPosition)
    //    {
    //        Debug.LogWarning($"Failed to find valid spawn position for extinguisher after {maxIterations} iterations.");
    //    }
    //    */

    //    // Calculate the rotation to face the user
    //    Quaternion spawnRotation = Quaternion.identity;
    //    if (cameraTransform != null)
    //    {
    //        Vector3 directionToCamera = cameraTransform.position - spawnPosition;
    //        directionToCamera.y = 0;
    //        if (directionToCamera.sqrMagnitude > 0.01f)
    //        {
    //            spawnRotation = Quaternion.LookRotation(directionToCamera.normalized);
    //        }
    //    }
    //    spawnRotation *= Quaternion.FromToRotation(Vector3.up, spawnNormal);

    //    // Spawn the extinguisher with the calculated position and rotation
    //    currentExtinguisher = Instantiate(prefab, spawnPosition, spawnRotation, transform);
    //}

    //public void ClearExtinguishers()
    //{
    //    if (currentExtinguisher != null)
    //    {
    //        Destroy(currentExtinguisher);
    //        currentExtinguisher = null;
    //        currentExtinguisherComponent = null;
    //    }
    //}

    //public void SetTutorialUIVisibility(bool isVisible)
    //{
    //    if (currentExtinguisherComponent != null)
    //    {
    //        currentExtinguisherComponent.SetTutorialUIVisibility(isVisible);
    //    }
    //}
}
//{
//    [SerializeField] private List<ExtinguisherTypeSO> extinguisherTypes;
//    [SerializeField] private MRUK.RoomFilter spawnOnStart = MRUK.RoomFilter.CurrentRoomOnly;
//    [SerializeField] private FindSpawnPositions.SpawnLocation spawnLocation = FindSpawnPositions.SpawnLocation.OnTopOfSurfaces;
//    [SerializeField] private int maxIterations = 1000;
//    [SerializeField] private bool checkOverlaps = true;
//    [SerializeField] private float overrideBounds = -1f;
//    [SerializeField] private LayerMask layerMask = -1;
//    [SerializeField] private float surfaceClearanceDistance = 0.1f;
//    [SerializeField] private MRUKAnchor.SceneLabels labels = ~(MRUKAnchor.SceneLabels)0;

//    private GameObject currentExtinguisher;
//    private ExtinguisherComponent currentExtinguisherComponent;
//    private MRUKRoom currentRoom;
//    private Transform cameraTransform; // Added to track the user's camera position

//    private void Awake()
//    {
//        // Find the camera transform (OVRCameraRig/TrackingSpace/CenterEyeAnchor)
//        cameraTransform = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor")?.transform;
//        if (cameraTransform == null)
//        {
//            Debug.LogError("Camera transform (OVRCameraRig/TrackingSpace/CenterEyeAnchor) not found!", this);
//        }
//    }

//    private void Start()
//    {
//        if (MRUK.Instance && spawnOnStart != MRUK.RoomFilter.None)
//        {
//            MRUK.Instance.RegisterSceneLoadedCallback(() =>
//            {
//                if (spawnOnStart == MRUK.RoomFilter.CurrentRoomOnly)
//                {
//                    currentRoom = MRUK.Instance.GetCurrentRoom();
//                }
//            });
//        }
//    }

//    public void SpawnExtinguisher(ExtinguisherType type)
//    {
//        if (currentRoom == null) return;

//        ClearExtinguishers();
//        var extinguisherTypeSO = extinguisherTypes.Find(et => et.Type == type);
//        if (extinguisherTypeSO == null || extinguisherTypeSO.ExtinguisherPrefab == null) return;

//        SpawnObject(extinguisherTypeSO.ExtinguisherPrefab);
//        currentExtinguisherComponent = currentExtinguisher.GetComponent<ExtinguisherComponent>();
//    }

//    private void SpawnObject(GameObject prefab)
//    {
//        var prefabBounds = Utilities.GetPrefabBounds(prefab);
//        float minRadius = 0.0f;
//        const float clearanceDistance = 0.01f;
//        float baseOffset = -prefabBounds?.min.y ?? 0.0f;
//        float centerOffset = prefabBounds?.center.y ?? 0.0f;
//        Bounds adjustedBounds = new();

//        if (prefabBounds.HasValue)
//        {
//            minRadius = Mathf.Min(-prefabBounds.Value.min.x, -prefabBounds.Value.min.z, prefabBounds.Value.max.x, prefabBounds.Value.max.z);
//            if (minRadius < 0f) minRadius = 0f;

//            var min = prefabBounds.Value.min;
//            var max = prefabBounds.Value.max;
//            min.y += clearanceDistance;
//            if (max.y < min.y) max.y = min.y;

//            adjustedBounds.SetMinMax(min, max);
//            if (overrideBounds > 0)
//            {
//                Vector3 center = new Vector3(0f, clearanceDistance, 0f);
//                Vector3 size = new Vector3(overrideBounds * 2f, clearanceDistance * 2f, overrideBounds * 2f);
//                adjustedBounds = new Bounds(center, size);
//            }
//        }

//        bool foundValidSpawnPosition = false;
//        Vector3 spawnPosition = Vector3.zero;
//        Vector3 spawnNormal = Vector3.zero;

//        // Use fixed spawn position for testing
//        spawnPosition = new Vector3(0, 0.5f, 0.5f); // Fixed position for extinguisher
//        spawnNormal = Vector3.up;
//        foundValidSpawnPosition = true;

//        // Comment out the original random spawning logic for testing
//        /*
//        for (int j = 0; j < maxIterations; ++j)
//        {
//            if (spawnLocation == FindSpawnPositions.SpawnLocation.Floating)
//            {
//                var randomPos = currentRoom.GenerateRandomPositionInRoom(minRadius, true);
//                if (!randomPos.HasValue) break;
//                spawnPosition = randomPos.Value;
//            }
//            else
//            {
//                MRUK.SurfaceType surfaceType = 0;
//                switch (spawnLocation)
//                {
//                    case FindSpawnPositions.SpawnLocation.AnySurface:
//                        surfaceType |= MRUK.SurfaceType.FACING_UP;
//                        surfaceType |= MRUK.SurfaceType.VERTICAL;
//                        surfaceType |= MRUK.SurfaceType.FACING_DOWN;
//                        break;
//                    case FindSpawnPositions.SpawnLocation.VerticalSurfaces:
//                        surfaceType |= MRUK.SurfaceType.VERTICAL;
//                        break;
//                    case FindSpawnPositions.SpawnLocation.OnTopOfSurfaces:
//                        surfaceType |= MRUK.SurfaceType.FACING_UP;
//                        break;
//                    case FindSpawnPositions.SpawnLocation.HangingDown:
//                        surfaceType |= MRUK.SurfaceType.FACING_DOWN;
//                        break;
//                }

//                if (currentRoom.GenerateRandomPositionOnSurface(surfaceType, minRadius, new LabelFilter(labels), out var pos, out var normal))
//                {
//                    spawnPosition = pos + normal * baseOffset;
//                    spawnNormal = normal;
//                    var center = spawnPosition + normal * centerOffset;
//                    if (!currentRoom.IsPositionInRoom(center) || currentRoom.IsPositionInSceneVolume(center)) continue;
//                    if (currentRoom.Raycast(new Ray(pos, normal), surfaceClearanceDistance, out _)) continue;
//                }
//            }

//            Quaternion spawnRotation = Quaternion.FromToRotation(Vector3.up, spawnNormal);
//            if (checkOverlaps && prefabBounds.HasValue)
//            {
//                if (Physics.CheckBox(spawnPosition + spawnRotation * adjustedBounds.center, adjustedBounds.extents, spawnRotation, layerMask, QueryTriggerInteraction.Ignore))
//                    continue;
//            }

//            foundValidSpawnPosition = true;
//            currentExtinguisher = Instantiate(prefab, spawnPosition, spawnRotation, transform);
//            break;
//        }

//        if (!foundValidSpawnPosition)
//        {
//            Debug.LogWarning($"Failed to find valid spawn position for extinguisher after {maxIterations} iterations.");
//        }
//        */

//        // Calculate the rotation to face the user
//        Quaternion spawnRotation = Quaternion.identity;
//        if (cameraTransform != null)
//        {
//            // Calculate the direction from the extinguisher to the camera, ignoring the Y component to keep it upright
//            Vector3 directionToCamera = cameraTransform.position - spawnPosition;
//            directionToCamera.y = 0; // Keep the extinguisher upright
//            if (directionToCamera.sqrMagnitude > 0.01f) // Avoid small jitter when direction is near zero
//            {
//                spawnRotation = Quaternion.LookRotation(directionToCamera.normalized);
//            }
//        }

//        // Apply the rotation while keeping the extinguisher upright (aligned with spawnNormal)
//        spawnRotation *= Quaternion.FromToRotation(Vector3.up, spawnNormal);

//        // Spawn the extinguisher with the calculated position and rotation
//        currentExtinguisher = Instantiate(prefab, spawnPosition, spawnRotation, transform);
//    }

//    public void ClearExtinguishers()
//    {
//        if (currentExtinguisher != null)
//        {
//            Destroy(currentExtinguisher);
//            currentExtinguisher = null;
//            currentExtinguisherComponent = null;
//        }
//    }

//    public void SetTutorialUIVisibility(bool isVisible)
//    {
//        if (currentExtinguisherComponent != null)
//        {
//            currentExtinguisherComponent.SetTutorialUIVisibility(isVisible);
//        }
//    }
//}









//using Meta.XR.MRUtilityKit;
//using System.Collections.Generic;
//using UnityEngine;

//public class ExtinguisherManager : MonoBehaviour
//{
//    [SerializeField] private List<ExtinguisherTypeSO> extinguisherTypes;
//    [SerializeField] private MRUK.RoomFilter spawnOnStart = MRUK.RoomFilter.CurrentRoomOnly;
//    [SerializeField] private FindSpawnPositions.SpawnLocation spawnLocation = FindSpawnPositions.SpawnLocation.OnTopOfSurfaces;
//    [SerializeField] private int maxIterations = 1000;
//    [SerializeField] private bool checkOverlaps = true;
//    [SerializeField] private float overrideBounds = -1f;
//    [SerializeField] private LayerMask layerMask = -1;
//    [SerializeField] private float surfaceClearanceDistance = 0.1f;
//    [SerializeField] private MRUKAnchor.SceneLabels labels = ~(MRUKAnchor.SceneLabels)0;

//    private GameObject currentExtinguisher;
//    private ExtinguisherComponent currentExtinguisherComponent;
//    private MRUKRoom currentRoom;

//    private void Start()
//    {
//        if (MRUK.Instance && spawnOnStart != MRUK.RoomFilter.None)
//        {
//            MRUK.Instance.RegisterSceneLoadedCallback(() =>
//            {
//                if (spawnOnStart == MRUK.RoomFilter.CurrentRoomOnly)
//                {
//                    currentRoom = MRUK.Instance.GetCurrentRoom();
//                }
//            });
//        }
//    }

//    public void SpawnExtinguisher(ExtinguisherType type)
//    {
//        if (currentRoom == null) return;

//        ClearExtinguishers();
//        var extinguisherTypeSO = extinguisherTypes.Find(et => et.Type == type);
//        if (extinguisherTypeSO == null || extinguisherTypeSO.ExtinguisherPrefab == null) return;

//        SpawnObject(extinguisherTypeSO.ExtinguisherPrefab);
//        currentExtinguisherComponent = currentExtinguisher.GetComponent<ExtinguisherComponent>();
//    }

//    private void SpawnObject(GameObject prefab)
//    {
//        var prefabBounds = Utilities.GetPrefabBounds(prefab);
//        float minRadius = 0.0f;
//        const float clearanceDistance = 0.01f;
//        float baseOffset = -prefabBounds?.min.y ?? 0.0f;
//        float centerOffset = prefabBounds?.center.y ?? 0.0f;
//        Bounds adjustedBounds = new();

//        if (prefabBounds.HasValue)
//        {
//            minRadius = Mathf.Min(-prefabBounds.Value.min.x, -prefabBounds.Value.min.z, prefabBounds.Value.max.x, prefabBounds.Value.max.z);
//            if (minRadius < 0f) minRadius = 0f;

//            var min = prefabBounds.Value.min;
//            var max = prefabBounds.Value.max;
//            min.y += clearanceDistance;
//            if (max.y < min.y) max.y = min.y;

//            adjustedBounds.SetMinMax(min, max);
//            if (overrideBounds > 0)
//            {
//                Vector3 center = new Vector3(0f, clearanceDistance, 0f);
//                Vector3 size = new Vector3(overrideBounds * 2f, clearanceDistance * 2f, overrideBounds * 2f);
//                adjustedBounds = new Bounds(center, size);
//            }
//        }

//        bool foundValidSpawnPosition = false;
//        Vector3 spawnPosition = Vector3.zero;
//        Vector3 spawnNormal = Vector3.zero;

//        //Use fixed spawn position for testing
//        spawnPosition = new Vector3(0, 0.5f, 0.5f); // Fixed position for extinguisher
//        spawnNormal = Vector3.up;
//        foundValidSpawnPosition = true;

//        // Comment out the original random spawning logic for testing

//        /*
//        for (int j = 0; j < maxIterations; ++j)
//        {
//            if (spawnLocation == FindSpawnPositions.SpawnLocation.Floating)
//            {
//                var randomPos = currentRoom.GenerateRandomPositionInRoom(minRadius, true);
//                if (!randomPos.HasValue) break;
//                spawnPosition = randomPos.Value;
//            }
//            else
//            {
//                MRUK.SurfaceType surfaceType = 0;
//                switch (spawnLocation)
//                {
//                    case FindSpawnPositions.SpawnLocation.AnySurface:
//                        surfaceType |= MRUK.SurfaceType.FACING_UP;
//                        surfaceType |= MRUK.SurfaceType.VERTICAL;
//                        surfaceType |= MRUK.SurfaceType.FACING_DOWN;
//                        break;
//                    case FindSpawnPositions.SpawnLocation.VerticalSurfaces:
//                        surfaceType |= MRUK.SurfaceType.VERTICAL;
//                        break;
//                    case FindSpawnPositions.SpawnLocation.OnTopOfSurfaces:
//                        surfaceType |= MRUK.SurfaceType.FACING_UP;
//                        break;
//                    case FindSpawnPositions.SpawnLocation.HangingDown:
//                        surfaceType |= MRUK.SurfaceType.FACING_DOWN;
//                        break;
//                }

//                if (currentRoom.GenerateRandomPositionOnSurface(surfaceType, minRadius, new LabelFilter(labels), out var pos, out var normal))
//                {
//                    spawnPosition = pos + normal * baseOffset;
//                    spawnNormal = normal;
//                    var center = spawnPosition + normal * centerOffset;
//                    if (!currentRoom.IsPositionInRoom(center) || currentRoom.IsPositionInSceneVolume(center)) continue;
//                    if (currentRoom.Raycast(new Ray(pos, normal), surfaceClearanceDistance, out _)) continue;
//                }
//            }

//            Quaternion spawnRotation = Quaternion.FromToRotation(Vector3.up, spawnNormal);
//            if (checkOverlaps && prefabBounds.HasValue)
//            {
//                if (Physics.CheckBox(spawnPosition + spawnRotation * adjustedBounds.center, adjustedBounds.extents, spawnRotation, layerMask, QueryTriggerInteraction.Ignore))
//                    continue;
//            }

//            foundValidSpawnPosition = true;
//            currentExtinguisher = Instantiate(prefab, spawnPosition, spawnRotation, transform);
//            break;
//        }

//        if (!foundValidSpawnPosition)
//        {
//            Debug.LogWarning($"Failed to find valid spawn position for extinguisher after {maxIterations} iterations.");
//        }
//        */

//        Quaternion spawnRotation = Quaternion.identity;//Quaternion.FromToRotation(Vector3.up, spawnNormal);
//        currentExtinguisher = Instantiate(prefab, spawnPosition, spawnRotation, transform);
//    }

//    public void ClearExtinguishers()
//    {
//        if (currentExtinguisher != null)
//        {
//            Destroy(currentExtinguisher);
//            currentExtinguisher = null;
//            currentExtinguisherComponent = null;
//        }
//    }

//    public void SetTutorialUIVisibility(bool isVisible)
//    {
//        if (currentExtinguisherComponent != null)
//        {
//            currentExtinguisherComponent.SetTutorialUIVisibility(isVisible);
//        }
//    }
//}