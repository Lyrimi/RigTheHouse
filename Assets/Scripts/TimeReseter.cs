using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TimeReseter : MonoBehaviour
{
    private DateTime timeAtLastInput;
    [SerializeField] private double timeThresholdMin;
    [SerializeField] private string sceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeAtLastInput = DateTime.UtcNow;
        InvokeRepeating("CheckIfAboveThreshold", 1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.anyKey.wasPressedThisFrame)
        {
            timeAtLastInput = DateTime.UtcNow;
        }
    }

    void CheckIfAboveThreshold()
    {
        TimeSpan difTime = DateTime.UtcNow - timeAtLastInput;
        print(difTime.TotalMinutes);
        if (difTime.TotalMinutes > timeThresholdMin)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
