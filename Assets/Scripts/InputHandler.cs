using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{

    public delegate void MouseDeltaDelegate(Vector2 data);
    // public event  MouseDeltaDelegate OnMouseDrag;
     public event  MouseDeltaDelegate OnMouseDelta;
      public event  MouseDeltaDelegate OnDoubleClick;
 

    public InputSystem_Actions input;
 

    void Awake()
    {
        input = new InputSystem_Actions();
        input.Player.Look.performed+=MouseDelta;
        input.Handler.Click.performed+=m_click;
        input.Handler.Release.performed+=m_release;  
        // input.Handler.mouse.performed+=ReadPos;  
        input.Handler.double_click.performed+=((InputAction.CallbackContext e)=>
        {
            OnDoubleClick?.Invoke(input.Handler.mouse.ReadValue<Vector2>());
        });
        // input.pla
        input.Enable();
       

    }

Vector2  posclick;

bool isPressed=false;

    // void ReadPos(InputAction.CallbackContext e)
    // {
    //     if(isPressed)
    //     {
    //          Vector2 dir= Camera.main.ScreenToWorldPoint(AddNearClip(e.ReadValue<Vector2>()));
    //           OnMouseDrag?.Invoke(dir-posclick);
    //     }
       
       
      
    // }
    void m_click(InputAction.CallbackContext e)
    {
       // posclick=Camera.main.ScreenToWorldPoint(AddNearClip(input.Handler.mouse.ReadValue<Vector2>()));
        isPressed=true;
      
    }
    void m_release(InputAction.CallbackContext e)
    {
          isPressed=false;
    }


    void MouseDelta(InputAction.CallbackContext e)
    {
        if(isPressed)
        OnMouseDelta?.Invoke(e.ReadValue<Vector2>());
    }

    void OnDisable()
    {
         input.Player.Look.performed-=m_release;
    
    }

}
