using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private GameObject bombGO;
    [SerializeField]
    private ColorTransition colorTransition;
    [SerializeField]
    private Animator animator;

    public int inputX;
    public int inputY;
    public bool moveSuccess;
    public bool moveEnabled = true;
    public ContactFilter2D contactFilter;
    public int castCount;

    public Vector2 moveInput;
    private float collisionOffset = 0.01f;
    private List<RaycastHit2D> castCollisions = new List<RaycastHit2D>();
    private float moveSpeed = 1.5f;
    private int health = 100;
    private Coroutine hurtRoutine = null;

    public int Health
    {
        get
        {
            return health;
        }
        set
        {
            if (value <= 0)
            {
                StartCoroutine(UIHelper.Instance.SetEndingPanel(true, true));
            }

            if (value < health)
            {
                if (hurtRoutine != null)
                {
                    StopCoroutine(hurtRoutine);
                }

                hurtRoutine = StartCoroutine(HurtVisual());
            }

            UIHelper.Instance.SetHealthBar(health, value);

            health = value;
        }
    }

    private void Update()
    {
        ChangePlayerDirection();
        OnMove();
        OnUse();
    }

    public void FixedUpdate()
    {
        if (moveInput != Vector2.zero)
        {
            moveSuccess = TryMove(moveInput);

            if (!moveSuccess)
            {
                moveSuccess = TryMove(new Vector2(moveInput.x, 0));

                if (!moveSuccess)
                {
                    moveSuccess = TryMove(new Vector2(0, moveInput.y));
                }
            }
        }
    }

    //Event that happens when moving with WASD
    //Captures input on the x-axis and y-axis
    public void OnMove()
    {
        if (Input.GetKey(KeyCode.W))
        {
            inputY = 1;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            inputY = -1;
        }
        else
        {
            inputY = 0;
        }

        if (Input.GetKey(KeyCode.A))
        {
            inputX = -1;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            inputX = 1;
        }
        else
        {
            inputX = 0;
        }

        moveInput = new Vector2(inputX, inputY).normalized;
    }

    //Checks if movement is possible in a specified direction
    private bool TryMove(Vector2 direction)
    {
        //Casts a ray in direction of movement
        castCount = rb.Cast(direction, contactFilter, castCollisions, moveSpeed * Time.fixedDeltaTime + collisionOffset);

        //If the ray does not hit anything (no collisions) then move 
        if (castCount == 0 && moveEnabled)
        {
            if (!UIHelper.Instance.PanelActive)
            {
                rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    private void ClearAnimatorBooleans()
    {
        animator.SetBool("FacingUp", false);
        animator.SetBool("FacingDown", false);
        animator.SetBool("FacingLeft", false);
        animator.SetBool("FacingRight", false);
    }

    private void ChangePlayerDirection()
    {
        if (moveEnabled)
        {
            if (inputY >= 1)
            {
                ClearAnimatorBooleans();
                animator.SetBool("FacingUp", true);
                animator.StartPlayback();
            }
            else if (inputY <= -1)
            {
                ClearAnimatorBooleans();
                animator.SetBool("FacingDown", true);
                animator.StartPlayback();
            }
            else if (inputX >= 1)
            {
                ClearAnimatorBooleans();
                animator.SetBool("FacingRight", true);
                animator.StartPlayback();
            }
            else if (inputX <= -1)
            {
                ClearAnimatorBooleans();
                animator.SetBool("FacingLeft", true);
                animator.StartPlayback();
            }
        }
    }

    public void OnUse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            InventoryController.Instance.TryUseItem(InventoryController.Instance.IndexSelected, transform.position);
        }
    }

    public Vector2 ConvertWorldToGridPos(Vector2 worldPos)
    {
        return new Vector2(worldPos.x / 0.32f + 20, worldPos.y / 0.32f + 15);
    }

    public Vector2 ConvertGridToWorldPos(Vector2 gridPos)
    {
        return new Vector2((gridPos.x - 20) * 0.32f, (gridPos.y - 15) * 0.32f);
    }

    private IEnumerator HurtVisual()
    {
        colorTransition.StartTransition(ColorTransition.TransitionDirection.startToEnd);

        yield return new WaitUntil(() => colorTransition.transitionDone);

        colorTransition.StartTransition(ColorTransition.TransitionDirection.endToStart);

        yield return new WaitUntil(() => colorTransition.transitionDone);

        colorTransition.StartTransition(ColorTransition.TransitionDirection.startToEnd);

        yield return new WaitUntil(() => colorTransition.transitionDone);

        colorTransition.StartTransition(ColorTransition.TransitionDirection.endToStart);
    }
}
