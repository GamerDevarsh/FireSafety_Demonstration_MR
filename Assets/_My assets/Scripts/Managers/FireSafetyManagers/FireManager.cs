using Meta.XR.MRUtilityKit;
using System.Collections.Generic;
using UnityEngine;

public class FireManager : MonoBehaviour
{
    [SerializeField] private List<FireTypeSO> fireTypes;
    [SerializeField] private MRUK.RoomFilter spawnOnStart = MRUK.RoomFilter.CurrentRoomOnly;
    [SerializeField] private FindSpawnPositions.SpawnLocation spawnLocation = FindSpawnPositions.SpawnLocation.OnTopOfSurfaces;
    [SerializeField] private int maxIterations = 1000;
    [SerializeField] private bool checkOverlaps = true;
    [SerializeField] private float overrideBounds = -1f;
    [SerializeField] private LayerMask layerMask = -1;
    [SerializeField] private float surfaceClearanceDistance = 0.1f;
    [SerializeField] private MRUKAnchor.SceneLabels labels = ~(MRUKAnchor.SceneLabels)0;

    private GameObject currentFire;
    private MRUKRoom currentRoom;

    private Transform cameraTransform;

    [SerializeField] private Transform referencePoint; // Reference to the empty GameObject under OVRCameraRig

    [SerializeField] private Vector2 fireOffsetFromReference = new Vector2(0.5f, 0.5f); // x, y distance from ReferencePoint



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
        EventManager.OnFireExtinguished += OnFireExtinguished;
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

    private void OnDestroy()
    {
        EventManager.OnFireExtinguished -= OnFireExtinguished;
    }

    public void SpawnFire(FireType fireType)
    {
        if (currentRoom == null) return;

        ClearFires();
        var fireTypeSO = fireTypes.Find(ft => ft.Type == fireType);
        if (fireTypeSO == null || fireTypeSO.FirePrefab == null) return;

        SpawnObject(fireTypeSO.FirePrefab, fireTypeSO.spawnXOffset, fireTypeSO.spawnYOffset, fireTypeSO.spawnZOffset);
    }

    private void SpawnObject(GameObject prefab, float offsetX, float offsetY, float offsetZ)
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

        // Use fixed spawn position for testing (as previously modified)
        //spawnPosition = new Vector3(0.5f, 0.65f, -1f); // Fixed position for fire
        //spawnNormal = Vector3.up;
        //foundValidSpawnPosition = true;


        // Use ReferencePoint as the base position
        if (referencePoint != null)
        {
            // Position x, y distance from ReferencePoint
            spawnPosition = referencePoint.position + referencePoint.right * fireOffsetFromReference.x + referencePoint.forward * (fireOffsetFromReference.y);

            spawnPosition = new Vector3(spawnPosition.x, offsetY, spawnPosition.z); // Adjust height

            spawnNormal = Vector3.up;
            foundValidSpawnPosition = true;

        }
        else
        {
            Debug.LogWarning("ReferencePoint not found, falling back to default position.");
            spawnPosition = new Vector3(0, 1, 2); // Fallback position
            spawnNormal = Vector3.up;
            foundValidSpawnPosition = true;
        }

        #region "MRUK LOGIC"
        // Comment out the original random spawning logic for now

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
            currentFire = Instantiate(prefab, spawnPosition, spawnRotation, transform);
            break;
        }

        if (!foundValidSpawnPosition)
        {
            Debug.LogWarning($"Failed to find valid spawn position for fire after {maxIterations} iterations.");
        }
        */
        #endregion

        Quaternion spawnRotation = Quaternion.identity;//Quaternion.FromToRotation(Vector3.up, spawnNormal);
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
        currentFire = Instantiate(prefab, spawnPosition, spawnRotation, transform);
    }

    public void ClearFires()
    {
        if (currentFire != null)
        {
            Destroy(currentFire);
            currentFire = null;
        }
    }

    private void OnFireExtinguished(IFire fire)
    {
        ClearFires();
        //FireGameManager.Instance.OnScenarioCompleted();
    }
}

public class FindSpawnPositions : MonoBehaviour
{
    public enum SpawnLocation
    {
        Floating,
        AnySurface,
        VerticalSurfaces,
        OnTopOfSurfaces,
        HangingDown
    }
}