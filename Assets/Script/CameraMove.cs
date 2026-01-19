using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public GameObject Target;


    private void Update()
    {
        gameObject.transform.position = Target.transform.position;
    }
}
