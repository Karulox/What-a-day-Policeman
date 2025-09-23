using UnityEngine;
using System.Collections;

public class StreetAnimation : MonoBehaviour
{
    public float duration = 3f;
    public Vector3 targetScale = new Vector3(0.27f, 0.27f, 0.27f);
    public Vector3 targetPosition = new Vector3(10.262f, -5.28f, 0f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(ScaleObject(duration, targetScale));
    }
    private IEnumerator ScaleObject(float duration, Vector3 targetScale)
    {
        Vector3 startScale = transform.localScale;
        float timer = 0f;
        Vector3 startPosition = transform.position;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / duration); // Ensure t stays between 0 and 1
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);

            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }


        transform.localScale = targetScale; // Ensure the final scale is exact
         Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
