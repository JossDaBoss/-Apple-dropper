using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class trash : MonoBehaviour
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
    // Convert world point to Viewport so it's in 0->1 range.
    Vector3 viewportPosition = Camera.main.WorldToViewportPoint(transform.position);

    // If it's moved out of the viewport wrap IT IS DESTROYED.
    Vector3 moveAdjustment = Vector3.zero;
    moveAdjustment.x -= 1;
    /*if (viewportPosition.y < 0) {
           Destroy(gameObject);
   } */
    if (viewportPosition.y < -0.5f)
    {
            num.eggAmount--;
            Destroy(gameObject);
      
    }

  }
  void OnTriggerEnter2D(Collider2D col)
  {
        if (col.gameObject.CompareTag("player"))
        {
          game.lifecount--;
          game.score = game.score - 2;
          num.eggAmount--;

          Destroy(gameObject);
        }
    }

}
