using UnityEngine; 
using UnityEngine.InputSystem; 
using TMPro;
 
public class cubecontroller : MonoBehaviour 
{ 
    [SerializeField] private float rotationspeed; 
    [SerializeField] private float movespeed; 
    [SerializeField] private float scalespeed; 
    private int score=0; 
    private int health=3; 
    public TextMeshProUGUI scoretextObject, healthtextObject;
 
    void Start() 
    { 
        //Debug.Log(transform.position); 
        scoretextObject.text = "Score: " + score;
        healthtextObject.text = "Health: " + health;
    } 
 
    // Update is called once per frame 
    void Update() 
    { 
        //Debug.Log("Updating the game"); 
        //transform.position += (speed * new Vector3(1, 0, 0)); 

        if(Keyboard.current.rightArrowKey.isPressed) 
        { 
            transform.Translate(movespeed * Time.deltaTime * Vector3.right); 
        } 
        if(Keyboard.current.leftArrowKey.isPressed) 
        { 
            transform.Translate(movespeed * Time.deltaTime * Vector3.left); 
        } 
        if(Keyboard.current.upArrowKey.isPressed) 
        { 
            transform.Translate(movespeed * Time.deltaTime * Vector3.up); 
        } 
        if(Keyboard.current.downArrowKey.isPressed) 
        { 
            transform.Translate(movespeed * Time.deltaTime * Vector3.down); 
        } 
        if (Keyboard.current.fKey.isPressed) 
        { 
            transform.Translate(movespeed * Time.deltaTime * Vector3.forward); 
        } 
        if(Keyboard.current.sKey.isPressed) 
        { 
            transform.Translate(movespeed * Time.deltaTime * Vector3.back); 
        } 

        // Coin Rotation

        //transform.Translate(movespeed * Time.deltaTime * Vector3.forward); 
        //transform.Rotate(rotationspeed * Time.deltaTime * Vector3.up); 
    } 

    private void OnCollisionEnter(Collision collision) 
    { 
        if(collision.gameObject.CompareTag("obstacles")) 
        { 
            health--; 
            healthtextObject.text = "Health: " + health;
            Debug.Log("Health: " + health); 
            if (health <= 0) 
            { 
                Debug.Log("Game Over"); 
                Destroy(gameObject); 
            } 
        } 
    } 

    private void OnTriggerEnter(Collider other) 
    { 
        //Debug.Log("Collision detected"); 
        if (other.gameObject.tag == "coins") 
        { 
            score++; 
            Destroy(other.gameObject); 
            //other.gameObject.SetActive(false); 
            scoretextObject.text = "Score: " + score;
            Debug.Log("Score: " + score); 
        } 
    } 
}