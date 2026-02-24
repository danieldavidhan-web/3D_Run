using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    const int minLine = -2;
    const int maxLine = 2;
    const float lineWidth = 1.0f;
    CharacterController playerController;

    //Animator animator;

    const int defaultLife = 3;
    const float stunDur = 0.5f;

    int life = defaultLife;
    float recoverTime = 0.0f;

    Vector3 moveDir = Vector3.zero;

    public float gravity;
    public float speed_Z;
    public float speed_J;

    int targetLine;
    public float speed_X;
    public float acceler_Z;

    // Start is called before the first frame update
    void Start()
    {
        playerController = GetComponent<CharacterController>();
        //Animator = GetComponent<Animator>();
    }

    public int Life()
    {
        return life;
    }

    public bool isStun()
    {
        return recoverTime > 0.0f || life <= 0;
    }

    public void Move_Left()
    {
        if (playerController.isGrounded && targetLine > minLine)
        {
            EffectSound.LeftSoundPlay();
            targetLine--;
        }    
    }

    public void Move_Right()
    {
        if (playerController.isGrounded && targetLine < maxLine)
        {
            EffectSound.RightSoundPlay();
            targetLine++;
        }
    }

    public void Jump()
    {
        if (playerController.isGrounded)
        {
            EffectSound.JumpSoundPlay();
            moveDir.y = speed_J;
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (isStun())
            return;

        if (hit.gameObject.tag == "Enemy")
        {
            EffectSound.AttackedSoundPlay();
            life--;
            recoverTime = stunDur;

            Debug.Log("Life: " + life);
            Destroy(hit.gameObject);
        }

        else if (hit.gameObject.tag == "Death")
        {
            EffectSound.EvilSoundPlay();
            life = 0;
            recoverTime = stunDur;

            Debug.Log("Life: " + life);
            Destroy(hit.gameObject);
        }

        else if (hit.gameObject.tag == "Life")
        {
            if (life < 3)
            {
                EffectSound.CoinSoundPlay();
                life++;

                if (life > 3)
                {
                    EffectSound.CoinSoundPlay();
                    life = 3;
                }
            }

            Destroy(hit.gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        /*
        if (playerController.isGrounded)
        {
            if (Input.GetAxis("Vertical") > 0.0f)
            {
                moveDir.z = Input.GetAxis("Vertical") * speed_Z;
            }


            else
            {
                moveDir.z = 0;
            }

            transform.Rotate(0, Input.GetAxis("Horizontal") * 0.5f, 0);

            if (Input.GetButton("Jump"))
            {
                moveDir.y = speed_Z;

                //animator.SetTrigger("jump);
            }
        }
        */
        if (Input.GetKeyDown("left"))
        {
            if (isStun())
                return;

            Move_Left();
        }

        if (Input.GetKeyDown("right"))
        {
            if (isStun())
                return;

            Move_Right();
        }

        if (Input.GetKeyDown("space"))
        {
            if (isStun())
                return;

            Jump();
        }

        if (isStun())
        {
            moveDir.x = 0.0f;
            moveDir.z = 0.0f;
            recoverTime -= Time.deltaTime;
        }

        else
        {
            float acceleratedZ = moveDir.z + (acceler_Z * Time.deltaTime);
            moveDir.z = Mathf.Clamp(acceleratedZ, 0, speed_Z);

            float ratioX = (targetLine * lineWidth - transform.position.x) / lineWidth;
            moveDir.x = ratioX * speed_X;
        }

        moveDir.y -= gravity * Time.deltaTime;

        Vector3 globalDir = transform.TransformDirection(moveDir);
        playerController.Move(globalDir * Time.deltaTime);

        if (playerController.isGrounded)
        {
            moveDir.y = 0;
        }

        //animator.SetBool("run", moveDir.z > 0.0f);
    }
}
