using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;


public class Player : MonoBehaviour
{
    float horizontalVal;
    private Rigidbody2D pan;
    public Vector2 mousePos;
    public float moveSpeed = 15;
    
    // Start is called on
    // ce before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pan = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        pan.linearVelocity = new Vector2(moveInput * moveSpeed, pan.linearVelocity.y);
    }

    void OnMouseclick(InputValue val)
    {
        //Debug.Log(Camera.main.ScreenToWorldPoint(mousePos));
        Vector2 tempmouse = Camera.main.ScreenToWorldPoint(mousePos);

        GameObject[] egglist = GameObject.FindGameObjectsWithTag("shelledegg");
        foreach (GameObject g in egglist)
        {
            //Debug.Log(g.name);
            Collider2D col = g.GetComponent<Collider2D>();
            //Debug.Log(col.bounds);
            if (col.bounds.Contains(tempmouse))
            {
                g.GetComponent<egg>().EggClicked();
            }
        }

    }
    void OnMousemove(InputValue val)
    {
        mousePos = val.Get<Vector2>();
    }
}
