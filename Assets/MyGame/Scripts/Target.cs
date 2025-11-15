using System.Collections;
using System.Collections.Generic;
using UnityEditor.XR.Management;
using UnityEngine;
using UnityEngine.Events;

public class Target : MonoBehaviour {
    public ParticleSystem targetParticleSystem;
    public AudioSource targetAudioSource;
    public UnityEvent onTargetHitEvent;

    public Material Health1Material;
    public Material Health2Material;
    public Material Health3Material;

    public int targetHealth = 1;

    public int targetPointsValue = 100;
    private GameManager gameManager;

    void Start() 
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update() 
    {
        if (targetHealth == 1)
        {
            gameObject.GetComponent<MeshRenderer>().material = Health1Material;
        }
        else if (targetHealth == 2)
        {
            gameObject.GetComponent<MeshRenderer>().material = Health2Material;
        }
        else if (targetHealth == 3)
        {
            gameObject.GetComponent<MeshRenderer>().material = Health3Material;
        }
    }

    // OnCollisionEnter is called when this collider/rigidbody 
    // has begun touching another rigidbody/collider.
    public void OnCollisionEnter(Collision collider) 
    {
        Debug.Log("Target was hit by: " + collider.gameObject.name);

        if (gameManager != null)
        {
            gameManager.IncreasePlayerScore(targetPointsValue);
        }
 
        targetHealth--;

        if (targetHealth <= 0)
        {
            targetAudioSource.Play();
            targetParticleSystem.Play();

            // Disable the target's MeshCollider so it can not be hit multiple times.
            GetComponent<MeshCollider>().enabled = false;
            // Disable the target's MeshRenderer to turn it invisible
            GetComponent<MeshRenderer>().enabled = false;
            
            if (onTargetHitEvent != null)
            {
                // If there are functions subscribed to the onTargetHitEvent invoke (call) them.
                onTargetHitEvent.Invoke();
            }
        }
    }
}
