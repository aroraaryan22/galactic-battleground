//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using System;

//public class CameraFlow : MonoBehaviour
//{
//    public float cameraspeed;

//    private bool isCameraFlowing = true;

//    // Start is called before the first frame update
//    void Start()
//    {
        
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (isCameraFlowing)
//        {
//            transform.position += new Vector3(cameraspeed * Time.deltaTime, 0, 0);
//        }
//    }

//    public void StopCamera()
//    {
//        isCameraFlowing = false;
//    }

//    public void RestartCamera()
//    {
//        isCameraFlowing = true;
//    }
//}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFlow : MonoBehaviour
{
    public float initialCameraSpeed = 5f; // Initial speed of the camera
    public float accelerationRate = 1f;   // Rate at which the camera speed increases
    public float intervalToIncreaseSpeed = 10f; // Time interval to increase the camera speed

    public bool isCameraFlowing = true;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(IncreaseSpeedCoroutine());
    }

    // Update is called once per frame
    void Update()
    {
        if (isCameraFlowing)
        {
            transform.position += new Vector3(initialCameraSpeed * Time.deltaTime, 0, 0);
        }
    }

    IEnumerator IncreaseSpeedCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervalToIncreaseSpeed);
            initialCameraSpeed += accelerationRate;
        }
    }

    public void StopCamera()
    {
        isCameraFlowing = false;
    }

    public void RestartCamera()
    {
        isCameraFlowing = true;
    }
}
