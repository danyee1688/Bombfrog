using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ExplosionLightController : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem ps;
    [SerializeField]
    private Light2D light2D;

    ParticleSystem.MainModule mainModule;
    private float timer;

    private float Timer
    {
        get
        {
            return timer;
        }
        set
        {
            timer = value;

            light2D.intensity = timer / mainModule.duration;
        }
    }

    private void Awake()
    {
        mainModule = ps.main;
    }

    private void Start()
    {
        Timer = mainModule.duration;
    }

    private void Update()
    {
        Timer -= Time.deltaTime;
    }
}
