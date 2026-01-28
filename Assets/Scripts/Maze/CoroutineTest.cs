using System.Collections;
using UnityEngine;

public class CoroutineTest : MonoBehaviour
{

    Renderer _renderer;
    void Start()
    {
        _renderer = GetComponent<Renderer>();

        StartCoroutine(FadeOut());
    }

    void Update()
    {

    }

    public void OnAttack()
    {
        Debug.Log("Interact called");
        StopAllCoroutines();
        ResetColor();
    }

    public void OnCrouch()
    {
        Debug.Log("Crouch called");
        StartCoroutine(FadeOut());
    }


    void ResetColor()
    {
        Color c = _renderer.material.color;
        c.a = 1f;
        _renderer.material.color = c;
    }

    IEnumerator FadeOut()
    {
        Color c = _renderer.material.color;

        for(float alpha = 1f; alpha >= 0f; alpha -= 0.1f)
        {
            c.a = alpha;
            _renderer.material.color = c;
            yield return new WaitForSeconds(0.1f);
        }

        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        Color c = _renderer.material.color;
        for (float alpha = 0f; alpha <= 1f; alpha += 0.1f)
        {
            c.a = alpha;
            _renderer.material.color = c;
            yield return new WaitForSeconds(0.1f);
        }

        StartCoroutine(FadeOut());
    }
}
