using UnityEngine;

public class playermoviment : MonoBehaviour
{
   [SerializeField] private float moveSpeed = 1f;
    private Playercontrol PlayerControls; 
    private Vector2 movement; 
    private Rigidbody2D rb; 
    private Animator myAnimator;
    
    private void Awake() 
    {
         PlayerControls = new Playercontrol();
          rb = GetComponent<Rigidbody2D>(); 
          myAnimator = GetComponent<Animator>(); 
    }
    private void OnEnable()
    {
          PlayerControls.Enable();
    }

    void Start()
    {
        
    }

    
    void Update()
    {
        PlayerInput(); 
    }
   private void FixedUpdate()
    {
         Move(); 
    }

    private void PlayerInput() 
    {
         movement = playerControls.moviment.move.ReadValue<Vector2>(); 
         
         myAnimator.SetFloat("moveX",movement.x);
         myAnimator.SetFloat("moveY",movement.y);
    }

    private void Move()
    {
         rb.MovePosition(rb.position + moviment * (moveSpeed * Time.fixedDeltaTime)); 
    }

}
