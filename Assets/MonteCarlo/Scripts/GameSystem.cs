using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class GameSystem : MonoBehaviour
{
    [SerializeField] Transform Spawner;
    [SerializeField] GameObject MarbelPrefab;
    [SerializeField] Transform crate;
    [SerializeField] Transform MarblePlace;
    [SerializeField] MonteCarloSimulation MonteCarlo;
    List<Vector2> Points_2D=new List<Vector2>();
    [SerializeField]List<Vector2> Points=new List<Vector2>();
    [SerializeField] Vector2 center;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MonteCarlo.OnChangePos+=GetPos;
        Points_2D=MonteCarlo.Points;
         center=new Vector2 (crate.position.x,crate.position.z);
        // float radius=1/2;
        // Points=new List<Vector2>(MonteCarlo.GetBoundry(center ,radius));
    }

    Vector2 Point2DPercentage(Vector2 pos)
    {
        float x=(pos.x-Points_2D[0].x)/(Points_2D[1].x-Points_2D[0].x);
         float y=(pos.y-Points_2D[2].y)/(Points_2D[2].y-Points_2D[0].y);
         return new Vector2(math.abs(x),math.abs(y));
    }
        Vector2 PercentageTo3D(Vector2 pos)
    {
        float x=pos.x*(Points[1].x-Points[0].x);
        float y=pos.y*(Points[1].y-Points[2].y);
         return new Vector2(x+Points[2].x,y+Points[2].y);
    }
    void GetPos(Vector2 pos)
    {
        Vector2 pp=Point2DPercentage(pos);
        Vector2 p=PercentageTo3D(pp);
      Debug.Log(pp);  
      SpawnerMover(new Vector3(p.x,Spawner.position.y,p.y));
      
      
    }

     
    void SpawnerMover(Vector3 Position)
    {
        Spawner.position=Position;
        Instantiate(MarbelPrefab,Position,Spawner.rotation,MarblePlace);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
