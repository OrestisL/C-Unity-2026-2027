using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    public Transform eyeHeight;
    public LayerMask canSeeLayers;
    public LayerMask obstacleLayers;
    public float viewRadius;
    public float viewDegrees;

    [SerializeField] private bool draw;

    public void FixedUpdate()
    {
        See();
    }

    private void See()
    {
        Collider[] visibleColliders =
            Physics.OverlapSphere(eyeHeight.position, viewRadius, canSeeLayers);
        if (visibleColliders.Length == 0)
            return;

        for (int i = 0; i < visibleColliders.Length; i++)
        {
            Vector3 currentColliderPos = visibleColliders[i].transform.position;
            if (Physics.Linecast(eyeHeight.position, currentColliderPos, obstacleLayers))
            {
                //there's an obstacle between the agent and the collider
                if (draw)
                {
                    Debug.DrawLine(eyeHeight.position, currentColliderPos, Color.red);
                }
            }
            else
            {
                //there are no obstacles between the agent and the collider
                //check if visible object is in front
                if (Mathf.Abs(Vector3.Angle(eyeHeight.forward, currentColliderPos - eyeHeight.position)) <= viewDegrees)
                {
                    //in agent's field of view
                    Debug.Log($"{name} can see {visibleColliders[i].name}.");
                    if (draw)
                    {
                        Debug.DrawLine(eyeHeight.position, currentColliderPos, Color.green);
                    }
                }
                else
                {
                    if (draw)
                    {
                        Debug.DrawLine(eyeHeight.position, currentColliderPos, Color.red);
                    }
                }
            }

        }

    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(eyeHeight.position, viewRadius);
    }
}