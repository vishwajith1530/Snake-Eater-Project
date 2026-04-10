using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.Collections;

public class SnakeController : MonoBehaviour
{
    public GameObject body;
    public float moveInterval = 0.15f;
    public Color headColor = Color.green;
    public Color bodyColor = Color.cyan;
    //
    public FoodSpawner spawner;
    //
    private List<Transform> segments = new List<Transform>();
    private Transform lastAddSegment;
    private Vector2 direction = Vector2.right;
    private Vector2 inputDirection = Vector2.right;
    //
    [SerializeField] GameObject textMesh;
    public bool isDead = false;
    public BackgroundBlink blinkEffect;
    //
    private AudioSource audioSource;
    public AudioClip gameOverAudioClip;
    public bool trigger;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        //
        segments.Add(this.transform);
        GetComponent<SpriteRenderer>().color = headColor;
        //
        InvokeRepeating(nameof(Move), moveInterval, moveInterval);
        //
        if (audioSource.isPlaying)
            audioSource.Pause();
    }

    void Update()
    {
        // Input Handling
        if (Input.GetKeyDown(KeyCode.W) && direction != Vector2.down) inputDirection = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.S) && direction != Vector2.up) inputDirection = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.A) && direction != Vector2.right) inputDirection = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.D) && direction != Vector2.left) inputDirection = Vector2.right;
    }

    void Move()
    {
        if (isDead) return;
        //
        //blinkEffect.Blink();
        direction = inputDirection;

        // 
        for (int i = segments.Count - 1; i > 0; i--)
        {
            segments[i].position = segments[i - 1].position;
        }

        // 
        Vector3 nextPos = transform.position + (Vector3)direction;
        transform.position = nextPos;

        // 
        transform.DOPunchScale(Vector3.one * 0.2f, moveInterval, 1, 0.5f);
    }

    public void Grow()
    {
        GameObject segment = Instantiate(body);
        segment.transform.position = segments[segments.Count - 1].position;
        //
        
        lastAddSegment = segment.transform;
        //
        SpriteRenderer sr = segment.GetComponent<SpriteRenderer>();
        sr.color = Color.white;
        sr.DOColor(bodyColor, 0.5f);
        segment.transform.DOScale(5f, 0).OnComplete(() => segment.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack));

        segments.Add(segment.transform);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Food"))
        {
            trigger = !trigger;
        
            if (trigger)
            {
                blinkEffect.Blink();

                // If the music hasn't started yet (time is 0 and not playing)
                if (audioSource.time == 0 && !audioSource.isPlaying) 
                {
                    audioSource.Play(); 
                }
                else 
                {
                    audioSource.UnPause(); 
                }
            }
            else
            {
                blinkEffect.StopBlink();
                audioSource.Pause(); 
            }

            Grow();
            Destroy(other.gameObject);
            spawner.SpawnFood(); 
        }

        if (other.CompareTag("Body"))
        {
            if (lastAddSegment == other.transform)
                return;
            //
            isDead = true;
            textMesh.SetActive(true);
            StartCoroutine(Delay());
        }
        else if (other.CompareTag("Wall"))
        {
         
            audioSource.Stop();
            //
            audioSource.PlayOneShot(gameOverAudioClip);
            isDead = true;
            textMesh.SetActive(true);
            StartCoroutine(Delay());
        }
    }
    //
    
    IEnumerator Delay()
    {
        blinkEffect.StrongBlink();
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}