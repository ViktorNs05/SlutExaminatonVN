using UnityEngine;

public class Animationcycle : MonoBehaviour
{
   
    Animator _cycleAnimator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _cycleAnimator = GetComponent<Animator>();
        _cycleAnimator.SetBool("is.Running", false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            _cycleAnimator.SetBool("is.Running", true);
        }
        if (Input.GetKeyUp(KeyCode.D))
        {
            _cycleAnimator.SetBool("is.Running", false);
        }
        
        
        
        if (Input.GetKeyDown(KeyCode.A))
        {
            _cycleAnimator.SetBool("is.Running", true);
            
        }
        if (Input.GetKeyUp(KeyCode.A))
        {
            _cycleAnimator.SetBool("is.Running", false);
        }
    }
}