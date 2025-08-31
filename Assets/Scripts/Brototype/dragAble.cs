using UnityEngine;

public class dragAble : MonoBehaviour
{

    private Vector2 mousePos;
    private Vector2 initialPos;
    private float deltaX, deltaY,z;

    private void Start()
    {
        initialPos = transform.position;
    }
    private void OnMouseDown()
    {
        // Store offset = gameobject world pos - mouse world pos
        deltaX = Camera.main.ScreenToWorldPoint(Input.mousePosition).x - transform.position.x;
        deltaY = Camera.main.ScreenToWorldPoint(Input.mousePosition).y - transform.position.y;
        z = transform.position.z;
        //print("Helpe me, i'm getting onMouseDown - " + gameObject.name);
    }

    private void OnMouseDrag()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(mousePos.x - deltaX, mousePos.y - deltaY,z);
        if(Input.GetKeyDown(KeyCode.Delete))
        {
            GameObject ob = transform.gameObject;
            Destroy(ob);
        }
        //print("Help me i'm getting onMouseDrag - " + gameObject.name);
    }

    private void OnMouseUp()
    {
        // nothing for now
    }
}   