using System.Collections;
using UnityEngine;

public class Test : MonoBehaviour
{
    private static readonly WaitForSeconds _waitForSeconds4 = new(4f);
    private static readonly WaitForSeconds _waitForSeconds2 = new(2f);
    private static readonly WaitForSeconds _waitForSeconds1 = new(1f);

    private void Awake()
    {
        StartCoroutine(RepeatLog());
        StartCoroutine(RepeatWarning());
        StartCoroutine(RepeatError());
    }

    private IEnumerator RepeatLog()
    {
        while(true)
        {
            yield return _waitForSeconds1;
            Debug.Log($"Test Scene: Log{Random.Range(1, 100)}");
        }
    }

    private IEnumerator RepeatWarning()
    {
        while(true)
        {
            yield return _waitForSeconds2;
            Debug.LogWarning($"Test Scene: Warning{Random.Range(1, 100)}");
        }
    }

    private IEnumerator RepeatError()
    {
        while(true)
        {
            yield return _waitForSeconds4;
            Debug.LogError($"Test Scene: Error{Random.Range(1, 100)}");
        }
    }
}
