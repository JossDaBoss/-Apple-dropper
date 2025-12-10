using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Scripting.APIUpdating;

public class destroy : MonoBehaviour
{
  // Start is called once before the first execution of Update after the MonoBehaviour is created
  // Update is called once per frame
  public integers num;
  private void Update()
  {
    // Convert world point to Viewport so it's in 0->1 range.
    Vector3 viewportPosition = Camera.main.WorldToViewportPoint(transform.position);

    // If it's moved out of the viewport wrap to opposite side.
    Vector3 moveAdjustment = Vector3.zero;
    moveAdjustment.x -= 1;
    /*if (viewportPosition.y < 0) {
           Destroy(gameObject);
   } */
    if (viewportPosition.y < -1)
    {
      Destroy(gameObject);
      num.eggAmount--;
    }

  }
    
    
}
