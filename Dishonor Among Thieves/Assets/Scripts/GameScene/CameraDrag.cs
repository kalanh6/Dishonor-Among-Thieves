using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraDrag : MonoBehaviour
{

    Vector3 startDragPosition;
    Vector3 currentMousePosition;
    Vector3 newCameraPosition;
    Vector3 finalNewPosition;

    [SerializeField]
    float speed = 100;

    [SerializeField]
    float leftBound = 0.5f;

    [SerializeField]
    float rightbound = 5.7f;

    [SerializeField]
    float upperbound = 5;

    [SerializeField]
    float lowerbound = 1;


    [SerializeField]
    PlayerManager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        finalNewPosition.z = -10;
    }

    // Update is called once per frame
    void Update()
    {
        currentMousePosition.x = Mouse.current.position.x.ReadValue();
        currentMousePosition.y = Mouse.current.position.y.ReadValue();

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            startDragPosition.x = Mouse.current.position.x.ReadValue();
            startDragPosition.y = Mouse.current.position.y.ReadValue();
        }

        if (Mouse.current.rightButton.isPressed)
        {
            manager.moveCamera = false;

            currentMousePosition.z = 0;
            startDragPosition.z = 0;

            newCameraPosition.x = transform.position.x + ((currentMousePosition.x - startDragPosition.x) / speed);
            newCameraPosition.y = transform.position.y + ((currentMousePosition.y - startDragPosition.y) / speed);
            newCameraPosition.z = -10;



            if (newCameraPosition.x > leftBound && newCameraPosition.x < rightbound)
            {
                finalNewPosition.x = newCameraPosition.x;


            }
            if (newCameraPosition.y > lowerbound && newCameraPosition.y < upperbound)
            {
                finalNewPosition.y = newCameraPosition.y;
            }

            transform.position = finalNewPosition;
            newCameraPosition = Vector3.zero;
        }
    }


}
