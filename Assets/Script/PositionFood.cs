using System;
using UnityEngine;

public class PositionFood : MonoBehaviour
{
    public BackgroundBlink blink;
    public float effectDuration = 5f; // How long the blink lasts
    private float stopTime;           // When to stop
    private bool blinkON;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check for the "Head" tag
        if (other.CompareTag("Head"))
        {
            blink.Blink();
            blinkON = true;
            stopTime = Time.time + effectDuration; // Set future timestamp
            
            // Move it off-screen or disable visuals so snake doesn't hit it again
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;
        }
    }

    private void Update()
    {
        if (blinkON)
        {
            if (Time.time >= stopTime)
            {
                blink.StopBlink();
                Destroy(gameObject);
            }
        }
    }
}
