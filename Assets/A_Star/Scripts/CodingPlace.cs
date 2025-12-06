// using System.Collections;
// using System.Collections.Generic;
// using Unity.Mathematics;
// using UnityEngine;
// using UnityEngine.InputSystem;
// using UnityEngine.Tilemaps;

// public class Node
// {
  
//     public Vector2Int cell { get; set; }
//     public Node parent { get; set; } // <-- used to trace back the path
//     public float gCost { get; set; }
//     public float hCost { get; set; }
//     public float fCost { get; set; }
//     public bool isWalkable { get; set; }
//     public Node(Vector2Int cell, Node parent, float gCost, float hCost, float fCost, bool isWalkable = true)
//     {
//         // Vector2Int cell, Node parent, float gCost, float hCost, float fCost, bool isWalkable = false
//         this.cell = cell;
//         this.parent = parent;
//         this.gCost = gCost;
//         this.hCost = hCost;
//         this.fCost = fCost;
//         this.isWalkable = isWalkable;
//     }
//     public bool Compare(Node node)
//     {
//         if (this.cell.x == node.cell.x && this.cell.y == node.cell.y)
//         {
//             return true;
//         }
//         return false;
//     }
//     public void Update(Node node)
//     {
//         this.gCost = node.gCost;
//         this.parent = node.parent;
//     }
    


// }
// public class CodingPlace : MonoBehaviour
// {
//     //  public string nameDialogfile = "Testing";
//     public Tilemap ground;
//     Coroutine main_coroutine;
//     public GameObject chare;
//     public float speed = 100f;
//     private PlayerControls clickAction;
//     bool IsMoving = false;
//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
//         //  FindAnyObjectByType<DialogManager>().StartDialog(nameDialogfile);
//     }
//     private void OnEnable()
//     {
//         clickAction = new PlayerControls();
//         clickAction.Enable();
//         clickAction.player.click.performed += OnClick;
//         clickAction.player.space.performed += OnSpace;
//     }

//     private void OnDisable()
//     {
//         clickAction.Disable();
//     }
// //     void OnDrawGizmos()
// // {

// //     for (int x = 0; x < width; x++)
// //         {
// //             for (int y = 0; y < height; y++)
// //             {
// //                 Gizmos.color = walkableGrid[x, y] ? Color.green : Color.red;
// //                 Gizmos.DrawCube(ground.CellToWorld(new Vector3Int(x, y, 0)) + new Vector3(0.5f, 0.5f, 0), Vector3.one * 0.9f);
// //             }
// //         }
// // }
//     // Update is called once per frame
//     void Update()
//     {

//     }

//     private void OnClick(InputAction.CallbackContext context)
//     {
       
//         Vector2 screenPos = Mouse.current.position.ReadValue();

//         var worldpos = Camera.main.ScreenToWorldPoint(screenPos);
//         Vector3Int tilePos = ground.WorldToCell(worldpos);
//         var start = ground.WorldToCell(chare.GetComponent<Transform>().position);
//         //  Vector3Int wfaf = ground.WorldToCell(Camera.main.ViewportToWorldPoint(new Vector3Int(1, Screen.`,0)));
//         // chare.GetComponent<Transform>().position = ground.CellToWorld(wfaf);
//         // Debug.Log(Camera.main.ViewportToWorldPoint(new Vector3Int(1, 1,1)));
//         // var paths = A_Star(start, tilePos,);
//         // Debug.Log("Clicked at: " + tilePos);
//         float cameraZ = Camera.main.transform.position.z;

//         Vector3 bottomLeft = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, -cameraZ));
//         Vector3 bottomRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, -cameraZ));
//         Vector3 topLeft = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, -cameraZ));
//         Vector3 topRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, -cameraZ));
//         Vector3Int cellBL = ground.WorldToCell(bottomLeft);
//         Vector3Int cellBR = ground.WorldToCell(bottomRight);
//         Vector3Int cellTL = ground.WorldToCell(topLeft);
//         Vector3Int cellTR = ground.WorldToCell(topRight);
//         int minX = Mathf.Min(cellBL.x, cellBR.x, cellTL.x, cellTR.x);
//         int maxX = Mathf.Max(cellBL.x, cellBR.x, cellTL.x, cellTR.x);
//         int minY = Mathf.Min(cellBL.y, cellBR.y, cellTL.y, cellTR.y);
//         int maxY = Mathf.Max(cellBL.y, cellBR.y, cellTL.y, cellTR.y);

//         var WindowMin = new Vector2Int(minX, minY);
//         var WindowMax = new Vector2Int(maxX, maxY);
//         var paths = A_Star((Vector2Int)start, (Vector2Int)tilePos, WindowMin, WindowMax);
//         // Debug.Log("paths");
//         foreach (var p in paths)
//         {
//             Debug.Log("Point" + p);
//         }


//         if (IsMoving)
//         {
//             if (main_coroutine != null)
//                 StopCoroutine(main_coroutine);
//                 main_coroutine= StartCoroutine(CharacterMovment(paths));
//         }
//         else
//         {
//             main_coroutine = StartCoroutine(CharacterMovment(paths));
//         }
//     }
//     private void OnSpace(InputAction.CallbackContext context)
//     {

//         Debug.Log("Dalam");

//     }

//     IEnumerator CharacterMovment(List<Vector2Int> PathsList)
//     {
//         IsMoving = true;
//         foreach (var path in PathsList)
//         {
//             Vector3 target = ground.CellToWorld((Vector3Int)path);
//             target.z = chare.transform.position.z; // Keep Z same if you're in 2D

//         while (Vector3.Distance(chare.transform.position, target) > 0.01f)
//             {
//                 chare.transform.position = Vector3.MoveTowards(
//                     chare.transform.position,
//                     target,
//                     speed * Time.deltaTime
//                 );
            
//                 yield return null; // Wait a frame
//             }

//             chare.transform.position = target; // Snap to final position
//         }
//          IsMoving = false;
//     }

//     public List<Vector2Int> Recunstruct(Node node)
//     {
//         var path_list1 = new List<Vector2Int>();
//         var path_list = new List<Vector2Int>();
//         while (node.parent != null)
//         {
//             path_list1.Add(node.cell);
//             node = node.parent;
//         }
//         for (int i = path_list1.Count-1; i > 0; i--)
//         {
//             path_list.Add(path_list1[i]);
//         }
//         return path_list;
//     }
//     bool IsInsideWindow(int x, int y,Vector2Int WindowMin, Vector2Int WindowMax)
//     {
//         return x >= WindowMin.x && x <= WindowMax.x &&
//             y >= WindowMin.y && y <= WindowMax.y;
//     }

//     public List<Vector2Int> A_Star(Vector2Int start, Vector2Int goal, Vector2Int WindowMin, Vector2Int WindowMax)
//     {
//         var open_list = new List<Node>();
//         var closed_list = new List<Node>();
//         var path_list = new List<Vector2Int>();
//         var hcost = manhatan(start, goal);
//         var node_start = new Node(start, null, 0, hcost, hcost);
//         open_list.Add(node_start);

//         while (open_list.Count > 0)
//         {

//             var current_node = MinFn_Open(open_list);
//             if (current_node.cell == goal)
//             {
//                 //Reach Goal
//                 return  Recunstruct(current_node);
//             }
//             closed_list.Add(current_node);
//             open_list.Remove(current_node);
//             var neighbours = FindingNeighbour(current_node, goal);
//             foreach (var n in neighbours)
//             {
//                 if (!IsInsideWindow(n.cell.x, n.cell.y,WindowMin,WindowMax) )
//                 {
//                     // Debug.LogWarning("Start or goal is outside the camera window!");
//                     continue;
//                 }
//                 if (!n.isWalkable)
//                 {
//                     continue;
//                 }
//                 if (FindNode(closed_list, n) != -1)
//                 {
//                     continue;
//                 }
//                 var res = FindNode(open_list, n);
//                 if (res != -1)
//                 {
//                     if (open_list[res].fCost > n.fCost)
//                     {
//                         open_list[res].Update(n);
//                     }
//                 }
//                 else
//                 {
//                     open_list.Add(n);
//                 }
//             }
//         }
//         return path_list;

//     }
//     int FindNode(List<Node> list, Node node)
//     {
//         for (int i = 0; i < list.Count; i++)
//         {
//             if (node.Compare(list[i]))
//             {
//                 return i;
//             }
//         }
//         return -1;
//     }
//     Node MinFn_Open(List<Node> open_list)
//     {
//         float minFn = open_list[0].fCost;
//         int IndexMin = 0;
//         for (int i = 0; i < open_list.Count; i++)
//         {
//             if (minFn > open_list[i].fCost)
//             {
//                 minFn = open_list[i].fCost;
//                 IndexMin = i;
//             }
//         }
//         return open_list[IndexMin];

//     }

//     List<Node> FindingNeighbour(Node current,Vector2Int goal)
//     {
//         List<Node> list = new List<Node>();
//         //nTop
//         var cell = new Vector2Int(current.cell.x, current.cell.y + 1);
//         var hn = manhatan(cell, goal);
//         var nTop = new Node(cell, current, current.gCost + 1, hn, hn + (current.gCost + 1));
//         list.Add(nTop);
//         //nBotom
//          cell = new Vector2Int(current.cell.x, current.cell.y - 1);
//          hn = manhatan(cell, goal);
//         var nBotom = new Node(cell, current, current.gCost + 1, hn, hn + (current.gCost + 1));
//         list.Add(nBotom);
//         //nRight
//          cell = new Vector2Int(current.cell.x+1, current.cell.y);
//          hn = manhatan(cell, goal);
//         var nRight = new Node(cell, current, current.gCost + 1, hn, hn + (current.gCost + 1));
//         list.Add(nRight);
//                 //nLeft
//          cell = new Vector2Int(current.cell.x-1, current.cell.y );
//          hn = manhatan(cell, goal);
//         var nLeft = new Node(cell, current, current.gCost + 1, hn, hn + (current.gCost + 1));
//         list.Add(nLeft);
//         return list;

//     }
//     public int manhatan(Vector2Int current, Vector2Int goal)
//     {
//         return math.abs(current.x - goal.x) + math.abs(current.y - goal.y);
//     }
// }
