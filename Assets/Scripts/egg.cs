using UnityEngine;

public class egg : MonoBehaviour
{
  [SerializeField] private GameObject newegg;
    [SerializeField] private GameObject explosion;


  public integers num;
  public float speed;
  public GameManager game;
  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Start()
  {
    game = GameObject.Find("GameManager").GetComponent<GameManager>();

    GetComponent<Rigidbody2D>().linearVelocityY = (-1 * game.speedmult);
    
    
  }

  // Update is called once per frame
  void Update()
  {
    Vector3 viewportPosition = Camera.main.WorldToViewportPoint(transform.position);

    // If it's moved out of the viewport wrap to opposite side.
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

  public void EggClicked()
  {
    //Vector3 pos = Camera.main.WorldToViewportPoint(transform.position);
    GameObject asr = Instantiate(newegg, transform.position, Quaternion.identity);
    GameObject exp = Instantiate(explosion, transform.position, Quaternion.identity);
    num.eggAmount--;
    Destroy(gameObject);

  }

  void OnTriggerEnter2D(Collider2D col)
  {
        if (col.gameObject.CompareTag("player"))
        {
          game.lifecount--;
          num.eggAmount--;
          Destroy(gameObject);

        }
    }

}
