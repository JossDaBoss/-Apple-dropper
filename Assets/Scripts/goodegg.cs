using Unity.VisualScripting;
using UnityEngine;

public class goodegg : MonoBehaviour
{
    public integers num;
  public float speed;

  public GameManager game;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      game = GameObject.Find("GameManager").GetComponent<GameManager>();
      
    GetComponent<Rigidbody2D>().linearVelocityY = -3 * game.speedmult;
    }

  // Update is called once per frame
  void Update()
  {

    Vector3 viewportPosition = Camera.main.WorldToViewportPoint(transform.position);

    Vector3 moveAdjustment = Vector3.zero;
    moveAdjustment.x -= 1;
    if (viewportPosition.y < -0.5f)
    {
      game.lifecount--;
      Destroy(gameObject);
    }
  }
    
   void OnTriggerEnter2D(Collider2D col)
  {
    Debug.Log("collision");
        if (col.gameObject.CompareTag("player"))
        {
          game.score++;
          Destroy(gameObject);

        }
    }
}
