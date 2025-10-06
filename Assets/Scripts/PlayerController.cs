using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour {
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.1f;
    CharacterController cc;
    Vector3 velocity;
    public Transform cameraPivot;

    void Start(){ cc = GetComponent<CharacterController>(); }
    void Update(){
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 forward = cameraPivot.forward; forward.y = 0; forward.Normalize();
        Vector3 right = cameraPivot.right; right.y = 0; right.Normalize();
        Vector3 move = (forward * v + right * h).normalized;
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
        cc.Move(move * speed * Time.deltaTime);
        if(cc.isGrounded && velocity.y < 0) velocity.y = -2f;
        if(Input.GetButtonDown("Jump") && cc.isGrounded) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);
    }
}
