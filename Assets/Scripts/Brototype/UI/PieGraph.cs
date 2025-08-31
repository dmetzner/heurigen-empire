using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PieGraph : MonoBehaviour
{
    public Color[] WedgeColors;
    public Image WedgePrefab;
    private float[] Values;
    private Composition composition;

    private void Start()
    {
        composition = Composition.Instance;
    }

    private void Update()
    {
        Values = new float[] { composition.VegiVal, composition.CheeseVal, composition.MeatVal };
        MakeGraph();
    }

    private void MakeGraph()
    {
        var total = Values.Sum();
        var zRotation = 0f;

        if (Mathf.Approximately(total, 0))
        {
            return;
        }

        for (var i = 0; i < Values.Length; i++)
        {
            var newWedge = Instantiate(WedgePrefab);
            newWedge.transform.SetParent(transform, false);
            newWedge.color = WedgeColors[i];
            newWedge.fillAmount = Values[i] / total;
            newWedge.transform.rotation = Quaternion.Euler(new Vector3(0, 0, zRotation));
            zRotation -= newWedge.fillAmount * 360f;
        }
    }
}