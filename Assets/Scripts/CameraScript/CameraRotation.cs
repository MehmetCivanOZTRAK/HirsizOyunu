using UnityEngine;

public class CameraRotation : MonoBehaviour
{
   private float MouseX;
    private float MouseY;
    [SerializeField] private float _mouseSensitivity = 2f;
    [SerializeField] private Transform player;
    [SerializeField] private float minLimit;
    [SerializeField] private float maxLimit;
    private float cameraVerticalAngle = 0f;
    private Vector3 targetVector;

    private void Start() {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        
        MouseX = Input.GetAxis("Mouse X") * _mouseSensitivity;
        MouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity;

        /*transform.eulerAngles += new Vector3(0, MouseX, 0);
        transform.eulerAngles += new Vector3(MouseY, 0, 0);
       float startValue = transform.eulerAngles.y;
       if(startValue > 180 && startValue < minLimit)
       {
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, minLimit, transform.eulerAngles.z);
       }
       if(startValue < 180 && startValue > maxLimit)
       {
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, maxLimit, transform.eulerAngles.z);
       }*/
         cameraVerticalAngle -= MouseY;
        cameraVerticalAngle = Mathf.Clamp(cameraVerticalAngle, -90f, 90f);
        transform.localEulerAngles = Vector3.right * cameraVerticalAngle;

        player.Rotate(Vector3.up * MouseX);


      

    }
}
