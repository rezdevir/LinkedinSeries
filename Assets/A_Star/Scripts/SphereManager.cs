using UnityEditor.Timeline.Actions;
using UnityEngine;


public class SphereManager : MonoBehaviour
{
    [SerializeField] Transform Cell_T;
    [SerializeField] Transform Planet_T;

    [SerializeField] InputHandler input;
    
    Vector3 ClickPlace;
    

    public LayerMask layer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input.OnDoubleClick+=click;
  
         Debug.Log(layer);
    }
Ray ray;
   void click(Vector2 e)
    {
        
         ray=Camera.main.ScreenPointToRay(e);
     
        RaycastHit hit;
        // Debug.DrawLine(ray.origin,ray.direction*200);

        if(Physics.Raycast(ray.origin,ray.direction,out hit,35,layer))
        {
            Vector3 pp=new Vector3(hit.point.x,hit.point.y,hit.point.z);
                Transform g=Instantiate(Cell_T,pp,transform.rotation);
        
        g.LookAt(Planet_T);
        }
       
    } 

    // Update is called once per frame
    void Update()
    {
        Align2Surface();
        // Cell_T.RotateAround(Planet_T.position,Vector3.up,1);
    }

    void Align2Surface()
    {
        Cell_T.LookAt(Planet_T);
    }
    void OnDrawGizmos()
    {
        // Gizmos.DrawSphere(ClickPlace,1);
        Gizmos.DrawRay(ray);
    }
}
