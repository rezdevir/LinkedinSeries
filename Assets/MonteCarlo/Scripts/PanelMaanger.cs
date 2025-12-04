using TMPro;
using UnityEngine;

public class PanelMaanger : MonoBehaviour
{
    [SerializeField] TMP_Text All;
    [SerializeField] TMP_Text InCircle;
    [SerializeField] TMP_Text Pi;
    [SerializeField] MonteCarloSimulation carlo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        SetUi();
    }

    void SetUi()
    {
        Pi.text=carlo.pi.ToString();
        InCircle.text=carlo.in_circle.ToString();
        All.text=carlo.gen_node.ToString();
    }
}
