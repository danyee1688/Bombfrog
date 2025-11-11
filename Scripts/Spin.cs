using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spin : MonoBehaviour
{
    public float spinSpeed = 1f;

    private void Start()
    {
        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        transform.rotation *= Quaternion.Euler(0, 0, spinSpeed);

        yield return new WaitForSeconds(0.05f);

        StartCoroutine(SpinRoutine());
    }
}
