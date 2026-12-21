using System.Collections;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim=GetComponent<Animator>();
        float durasi=anim.runtimeAnimatorController.animationClips[0].length;

        Destroy(gameObject, durasi);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
