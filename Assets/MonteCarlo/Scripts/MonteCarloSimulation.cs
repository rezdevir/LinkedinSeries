using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class MonteCarloSimulation : MonoBehaviour
{

    public delegate void OnChangeVectorDelegate(Vector2 pos);
    public event  OnChangeVectorDelegate OnChangePos;
    
    [SerializeField] Color missColor;
    [SerializeField] float Radius;
    [SerializeField] float Width;
    [SerializeField] Transform Sqaure;
    [SerializeField] GameObject dot;

    [SerializeField] float delay=0.01f;

    [SerializeField] Vector2 center;
    public List<Vector2> Points=new List<Vector2>();
    [SerializeField] public int gen_node=0;
    [SerializeField]public int in_circle=0;
       [SerializeField] public double pi=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gen_node=0;
        in_circle=0;
        pi=0;
       
        Width=Sqaure.localScale.x;
        Radius=Width/2;
        center=Sqaure.position;
        Points=new List<Vector2>(GetBoundry(center,Radius));
        StartCoroutine(PlaySim());
        // for(int i=0; i<=9999; i++)
        // Sim();
    }

   public  List<Vector2> GetBoundry(Vector2 center,float Radius)
    {
        List<Vector2> Points_=new List<Vector2>();
        Points_.Add(new Vector2(center.x-Radius,center.y+Radius));
        Points_.Add(new Vector2(center.x+Radius,center.y+Radius));
        Points_.Add(new Vector2(center.x-Radius,center.y-Radius));
        Points_.Add(new Vector2(center.x+Radius,center.y-Radius));
        return Points_;
    }

    void Sim()
    {
        Vector2 tmp_p=RandomPosition();
        OnChangePos?.Invoke(tmp_p);
        GameObject temp=Instantiate(dot,tmp_p,transform.rotation,Sqaure);
        if(IsInCircle(tmp_p))
            in_circle++;
        else temp.GetComponent<SpriteRenderer>().color=missColor;
        gen_node++;
        pi=EstimatePi();
    }
    IEnumerator PlaySim()
    {
        Sim();
        yield return new WaitForSeconds(delay);
        StartCoroutine(PlaySim());
    }
    double EstimatePi()
    {
        return 4 * ((float)in_circle/(float)gen_node);
    }
    Vector2 RandomPosition()
    {
        float x=UnityEngine.Random.Range(Points[0].x,Points[1].x);
        float y=UnityEngine.Random.Range(Points[0].y,Points[2].y);
        return new Vector2(x,y);
    }

    bool IsInCircle(Vector2 point)
    {
        if(Mathf.Pow(point.x-center.x,2)+Mathf.Pow(point.y-center.y,2)<=Mathf.Pow(Radius,2))
        return true;
        return  false;
    }

}
