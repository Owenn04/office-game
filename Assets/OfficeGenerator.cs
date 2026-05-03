using System.Collections.Generic;
using UnityEngine;

public class OfficeGenerator : MonoBehaviour
{
    [SerializeField] GameObject[] roomPrefabs;
    [SerializeField] int targetRoomCount = 8;
    [SerializeField] int maxAttempts = 200;
    [SerializeField] float roomCheckRadius = 2.5f; // for overlap detection

    List<GameObject> placedRooms = new();
    List<DoorMarker> openDoors = new();

    void Start() { Generate(); }

    public void Generate()
    {
        // clean up if regenerating
        foreach (var r in placedRooms) if (r) DestroyImmediate(r);
        placedRooms.Clear();
        openDoors.Clear();

        // place first room at origin
        var first = Instantiate(roomPrefabs[0], Vector3.zero, Quaternion.identity, transform);
        placedRooms.Add(first);
        CollectDoors(first);

        int attempts = 0;
        while (placedRooms.Count < targetRoomCount && attempts < maxAttempts && openDoors.Count > 0)
        {
            attempts++;

            // pick a random open door
            int doorIdx = Random.Range(0, openDoors.Count);
            DoorMarker existingDoor = openDoors[doorIdx];

            // pick a random room prefab to attach
            GameObject prefab = roomPrefabs[Random.Range(0, roomPrefabs.Length)];

            // pick one of the new room's doors to use as the entry point
            DoorMarker[] prefabDoors = prefab.GetComponentsInChildren<DoorMarker>();
            if (prefabDoors.Length == 0) continue;
            DoorMarker entryDoor = prefabDoors[Random.Range(0, prefabDoors.Length)];

            // calculate placement: align entry door to existing door, but facing opposite
            Quaternion targetRot = existingDoor.transform.rotation * Quaternion.Euler(0, 180, 0)
                                   * Quaternion.Inverse(entryDoor.transform.localRotation);

            // we need a temp instance to figure out the offset
            GameObject candidate = Instantiate(prefab, Vector3.zero, targetRot);
            DoorMarker[] candidateDoors = candidate.GetComponentsInChildren<DoorMarker>();
            DoorMarker candidateEntry = candidateDoors[System.Array.IndexOf(prefabDoors, entryDoor)];

            Vector3 offset = existingDoor.transform.position - candidateEntry.transform.position;
            candidate.transform.position += offset;

            // overlap check: does this candidate's bounds intersect any placed room?
            if (OverlapsExisting(candidate))
            {
                DestroyImmediate(candidate);
                continue;
            }

            // success: parent it, mark doors as used, add to lists
            candidate.transform.SetParent(transform);
            placedRooms.Add(candidate);

            existingDoor.used = true;
            openDoors.RemoveAt(doorIdx);

            candidateEntry.used = true;
            foreach (var d in candidateDoors) if (!d.used) openDoors.Add(d);
        }

        Debug.Log($"Placed {placedRooms.Count} rooms in {attempts} attempts");
    }

    void CollectDoors(GameObject room)
    {
        foreach (var d in room.GetComponentsInChildren<DoorMarker>())
            if (!d.used) openDoors.Add(d);
    }

    bool OverlapsExisting(GameObject candidate)
    {
        // get the candidate's floor as a bounds proxy
        Bounds candBounds = GetRoomBounds(candidate);
        candBounds.Expand(-0.2f); // shrink slightly so adjacent rooms touching at doors don't count as overlap

        foreach (var r in placedRooms)
        {
            Bounds existing = GetRoomBounds(r);
            existing.Expand(-0.2f);
            if (candBounds.Intersects(existing)) return true;
        }
        return false;
    }

    Bounds GetRoomBounds(GameObject room)
    {
        Renderer[] rends = room.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return new Bounds(room.transform.position, Vector3.one);
        Bounds b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        return b;
    }
}