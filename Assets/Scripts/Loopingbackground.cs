using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Loopingbackground : MonoBehaviour
{
    public float backgroundspeed;
    public Renderer backgroundrenderer;

    // Update is called once per frame
    void Update()
    {
        backgroundrenderer.material.mainTextureOffset += new Vector2(backgroundspeed * Time.deltaTime, 0);
    }
}
