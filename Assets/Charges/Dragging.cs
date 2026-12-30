using UnityEngine;



public class Dragging : MonoBehaviour

{


    public GameObject player;
    private bool isDragging = false;

    public bool hasBeenTouched = false;



    private void Update()

    {

        if (isDragging)

        {

            transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);

        }

    }



    private void OnMouseDown()

    {
        if (!player.GetComponent<Player>().simulationStarted && player.GetComponent<Player>().GetPlace())
        {
            hasBeenTouched = true;
            isDragging = true;
        }
    }

    private void OnMouseUp()
    {
        isDragging = false;
    }

    public void SetTouched(bool b)

    {

        hasBeenTouched = b;

    }





    public bool getDragging()

    {

        return isDragging;

    }

}