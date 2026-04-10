using UnityEngine;
using DG.Tweening; 

public class FoodItem : MonoBehaviour
{
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        // 
        transform.DOScale(1.2f, 0.6f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutQuad);

        // 
        sr.DOColor(Color.darkRed, 0.6f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.Linear);
    }
    
    private void OnDestroy()
    {
        transform.DOKill();
    }
}