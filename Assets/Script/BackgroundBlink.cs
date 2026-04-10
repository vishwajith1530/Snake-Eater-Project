using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(Camera))]
public class BackgroundBlink : MonoBehaviour
{
    [Header("Blink Settings")]
    public Color blinkColor = Color.red;
    public Color standardColor = Color.white;
    public float blinkDuration = 0.1f;
    public int blinkCount = 1;

    private Camera cam;
    private Color originalColor;
    private Tween blinkTween;
    
    public AudioSource audioSource;
    public AudioClip audioClip;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

   
    public void Blink()
    {
        StopBlink();
         blinkTween = cam.DOColor(standardColor, 0.1f)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutFlash);
        
                  
    }

    //
    public void StrongBlink()
    {
        StopBlink();

        blinkTween = cam.DOColor(blinkColor, blinkDuration * 0.8f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.Linear);
    }
    

    public void StopBlink()
    {
        if (blinkTween != null && blinkTween.IsActive())
        {
            blinkTween.Kill();
        }
    }
}