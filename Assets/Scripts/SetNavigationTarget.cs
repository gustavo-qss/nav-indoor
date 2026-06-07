using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SetNavigationTarget : MonoBehaviour
{
    [SerializeField] private Camera topDownCamera;

    [SerializeField] private GameObject navTargetObject; 

    private NavMeshPath path;
    private LineRenderer line;

    private bool lineToggle = false;

    private void Start()
    {
        path = new NavMeshPath();
        line = transform.GetComponent<LineRenderer>();
    }

    private void Update()
    {
        if((Input.touchCount > 0) && (Input.GetTouch(0).phase == TouchPhase.Began))
        {
            lineToggle = !lineToggle;
        }

        if (lineToggle)
        {
            if (line == null)
            {
                Debug.LogError("[Nav] LineRenderer é null — adicione o componente LineRenderer no mesmo GameObject que este script.");
                return;
            }

            NavMeshHit hitStart, hitEnd;
            bool foundStart = NavMesh.SamplePosition(transform.position, out hitStart, 5f, NavMesh.AllAreas);
            bool foundEnd = NavMesh.SamplePosition(navTargetObject.transform.position, out hitEnd, 5f, NavMesh.AllAreas);
            Debug.Log($"[Nav] SamplePosition — Start: {foundStart} {hitStart.position} | End: {foundEnd} {hitEnd.position}");

            if (!foundStart || !foundEnd) return;

            bool success = NavMesh.CalculatePath(hitStart.position, hitEnd.position, NavMesh.AllAreas, path);
            Debug.Log($"[Nav] CalculatePath: {success} | Status: {path.status} | Corners: {path.corners.Length}");

            for (int i = 0; i < path.corners.Length; i++)
                Debug.Log($"[Nav] Corner[{i}]: {path.corners[i]}");

            line.positionCount = path.corners.Length;
            line.SetPositions(path.corners);
            line.enabled = true;

            Debug.Log($"[Nav] LineRenderer enabled: {line.enabled} | Width: {line.startWidth}/{line.endWidth} | Material: {line.material?.name}");
        }
    }
}