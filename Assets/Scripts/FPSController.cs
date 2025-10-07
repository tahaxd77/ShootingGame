using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPSController : MonoBehaviour
{
    public CharacterController cc;
    public float walkSpeed = 5f;
    public float jumpPower = 5f;
    public float runSpeed = 10f;
    public float gravity = 10f;
    public GameObject camera;
    public float lookSpeed = 2f;
    public float LookXLimit = 45f;
    public bool canMove = true;
    Vector3 moveDirection = Vector3.zero;
    float rotationX = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //waliking
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float moveX = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Horizontal") : 0;
        float moveY = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Vertical") : 0; 
        float movementDirectionY = moveDirection.y;
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);
        moveDirection = (forward * moveY) + (right * moveX);

        //Jumping
        if (Input.GetButton("Jump") && canMove && cc.isGrounded){
            moveDirection.y = jumpPower;
        }else{
            moveDirection.y = movementDirectionY;
        }
        if(!cc.isGrounded){
            moveDirection.y = moveDirection.y - (gravity * Time.deltaTime);
        }
        cc.Move(moveDirection * Time.deltaTime);
        if (canMove){
            //camera rotation
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -LookXLimit, LookXLimit);
            camera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }

    }
}
