using UnityEngine;
using UnityEngine.Rendering;

public class EggPushingPlayermovement : MonoBehaviour
{
    public float movementSpeed = 1f;
    private void Update()
    {
        transform.Translate(movementSpeed * Time.deltaTime * new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")));
    }
}
