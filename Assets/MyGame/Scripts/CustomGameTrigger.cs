using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
 
public class CustomEventTrigger : MonoBehaviour
{
    // The tag that should trigger the custom event.
    public string triggerTag = "Player";
 
    public UnityEvent onTriggerEnterEvent;
    public UnityEvent onTriggerStayEvent;
    public UnityEvent onTriggerExitEvent;
 
    // Draw Gizmos and Handles into the Scene view for debugging, tools etcetera.
    void OnDrawGizmos()
    {
        // Set the color of all drawn Gizmos to a newly created Color (turquoise)
        Gizmos.color = new Color(0,1,1);
         
        // Draw a turqoise wire frame cube in the Scene view at this transform's position
        Gizmos.DrawWireCube(transform.position, transform.localScale);
    }
 
    // Start is called before the first frame update
    void Start()
    {
         
    }
 
    // Update is called once per frame
    void Update()
    {
         
    }
 
    // OnTriggerEnter is called when the Collider 'collider' has started touching the trigger.
    public IEnumerator OnTriggerEnter(Collider collider)
    {
        // Check if there are any functions subscribed to the onTriggerEnterEvent 
        // 'and' (&&) if the tag on the collider is equal to the triggerTag.
        if(onTriggerEnterEvent != null && collider.gameObject.tag == triggerTag)
        {
            // Invoke (call) the functions subscribed to the onTriggerEnterEvent.
            onTriggerEnterEvent.Invoke();
        }
 
        yield return null;
    }
 
    // OnTriggerStay is called while the Collider 'collider' is touching the trigger.
    public IEnumerator OnTriggerStay(Collider collider)
    {
        // Check if there are any functions subscribed to the onTriggerStayEvent 
        // 'and' (&&) if the tag on the collider is equal to the triggerTag.
        if(onTriggerStayEvent != null && collider.gameObject.tag == triggerTag)
        {
            // Invoke (call) the functions subscribed to the onTriggerStayEvent.
            onTriggerStayEvent.Invoke();
        }
 
        yield return null;
    }
 
    // OnTriggerExit is called when the Collider 'collider' has stopped touching the trigger.
    public IEnumerator OnTriggerExit(Collider collider)
    {
        // Check if there are any functions subscribed to the onTriggerExitEvent 
        // 'and' (&&) if the tag on the collider is equal to the triggerTag.        
        if(onTriggerExitEvent != null && collider.gameObject.tag == triggerTag)
        {
            // Invoke (call) the functions subscribed to the onTriggerExitEvent.
            onTriggerExitEvent.Invoke();
        }
 
        yield return null;
    }
}