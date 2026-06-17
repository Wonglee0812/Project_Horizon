using System.Collections.Generic;
using UnityEngine;

public class PushingScript : MonoBehaviour
{
    /// <summary>
    /// Add the egg to the pushlayer
    /// </summary>
 
    public LayerMask pushLayers;
    public bool canPush = true;
    [Range(0.5f, 5f)]
    public float strength = 1f;

    private Dictionary<Rigidbody, Vector3> rigidBodiesToPush = new();

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (canPush)
        {
            if (hit.moveDirection.y < -0.3f)
            {
                return;
            }

            Rigidbody rb = hit.collider.attachedRigidbody;
            if (rb == null || rb.isKinematic)
            {
                return ;
            }

            if (rigidBodiesToPush.ContainsKey(rb) )
            {
                return;
            }

            var bodyLayerMask = 1 << hit.gameObject.layer;

            if ((bodyLayerMask & pushLayers.value) == 0) return;

            Vector3 pushDirection = new Vector3(hit.moveDirection.x, 0.0f, hit.moveDirection.z);

            rigidBodiesToPush[rb] = pushDirection;
        }
    }

    private void FixedUpdate()
    {
        foreach (var entry in rigidBodiesToPush)
        {
            PushRigidBody(entry.Key, entry.Value);
        }
        rigidBodiesToPush.Clear();
    }

    private void PushRigidBody(Rigidbody rb, Vector3 pushDir)
    {
        rb.AddForce(pushDir * strength, ForceMode.Impulse);
    }
}
