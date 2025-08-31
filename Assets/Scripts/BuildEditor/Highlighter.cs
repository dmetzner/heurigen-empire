using UnityEngine;

public class Highlighter : MonoBehaviour
{
    public bool KeepHighlighted;

    public bool RemoveHighlighted;

    private readonly Color highlightColor = new Color(0.8f, 0.8f, 1, 0.3f);

    private void Highlight()
    {
        var parentT = FindParent(gameObject.transform);
        if (parentT == null)
        {
            return;
        }
        TraverseHierarchy(parentT, highlightColor);
    }

    private void OnMouseEnter()
    {
        Highlight();
    }

    private void Update()
    {
        if (RemoveHighlighted)
        {
            SetColor(Color.white, gameObject.transform);
            RemoveHighlighted = false;
        }
    }

    private void OnMouseExit()
    {
        if (KeepHighlighted)
        {
            return;
        }
        RemoveHighlight();
    }

    private void RemoveHighlight()
    {
        var parentT = FindParent(gameObject.transform);
        if (parentT == null)
        {
            return;
        }
        TraverseHierarchy(parentT, Color.white);
    }

    private Transform FindParent(Transform t)
    {
        while (t.parent != null)
        {
            if (t.parent.name == "Models")
            {
                return t.parent;
            }

            t = t.parent;
        }

        return null;
    }

    private void TraverseHierarchy(Transform t, Color color)
    {
        foreach (Transform child in t)
        {
            SetColor(color, child);
            TraverseHierarchy(child, color);
        }
    }

    private void SetColor(Color color, Transform t)
    {
        var r = t.GetComponent<MeshRenderer>();
        if (r != null)
        {
            r.material.SetColor("_Color", color);
        }
    }
}