using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

public class CameraRotation : MonoBehaviour
{
        [SerializeField]InputHandler input;
        [SerializeField]Transform Planet;
        [SerializeField]Transform VirtualCam;
        [SerializeField] float distance;
        [SerializeField] float speed=20;
        float zoom;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
  
       input.OnMouseDelta+=OnMouse;
       if(float.IsNaN(distance))
       distance=VirtualCam.position.z;
    }


        void OnMouse(Vector2 data)
    {   
      

        
             Move(data);

    }

[SerializeField]float x_rotation_tmp;
    void Move(Vector2 delta)
    {
        x_rotation_tmp-=delta.y  *Time.deltaTime *speed;
        x_rotation_tmp=math.clamp(x_rotation_tmp,-82,82);
        
                VirtualCam.RotateAround(Planet.position,Vector3.up,
                delta.x  *Time.deltaTime *speed);
                VirtualCam.RotateAround(Planet.position,VirtualCam.right,
                -delta.y  *Time.deltaTime *speed);
                Vector3 e = VirtualCam.eulerAngles;
                float next_angle=x_rotation_tmp-delta.y  *Time.deltaTime *speed;
                Debug.Log(next_angle);
                    
                
                Debug.Log(delta);
        
                
    }

    void Update()
    {
        VirtualCam.rotation=Quaternion.Euler(x_rotation_tmp,VirtualCam.eulerAngles.y,0);
    }

}
