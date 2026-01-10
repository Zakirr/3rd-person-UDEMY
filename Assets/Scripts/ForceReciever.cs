using UnityEngine;

public class ForceReciever : MonoBehaviour
{
    [field: SerializeField] CharacterController characterController;
    public float verticalVelocity;
    [SerializeField] private float gravity = -35;

    private void Update()
    {
        if(verticalVelocity <= 0 && characterController.isGrounded)
        {
            verticalVelocity = -2;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;

        }

    }

}
