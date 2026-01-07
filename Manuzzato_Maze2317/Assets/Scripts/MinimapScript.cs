using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinimapScript : MonoBehaviour
{
    [SerializeField] public Transform target;
    [SerializeField] public float height = 20f;

    private void Start()
    {
        
    }

    void LateUpdate()
    {
        if (!target) return;

        transform.position = new Vector3(
            target.position.x,
            height,
            target.position.z
        );
    }
}
