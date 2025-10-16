using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public Camera cam;

    private float xRotation = 0f;
    private float yRotation = 0f;

    public float xSensitivity = 100f;
    public float ySensitivity = 100f;

    [Header("Recoil Settings")]
    [SerializeField] private float recoilReturnSpeed = 5f;
    private float recoilX;
    private float recoilY; 

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void ProcessLook(Vector2 input)
    {
        float mouseX = input.x * xSensitivity * Time.deltaTime;
        float mouseY = input.y * ySensitivity * Time.deltaTime;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        float finalX = xRotation + recoilX;
        float finalY = yRotation + recoilY;

        cam.transform.localRotation = Quaternion.Euler(finalX, 0f, 0f);
        transform.rotation = Quaternion.Euler(0f, finalY, 0f);

        recoilX = Mathf.Lerp(recoilX, 0f, Time.deltaTime * recoilReturnSpeed);
        recoilY = Mathf.Lerp(recoilY, 0f, Time.deltaTime * recoilReturnSpeed);
    }

    public void AddRecoil(float recoilAmountX, float recoilAmountY)
    {
        recoilX += recoilAmountX;
        recoilY += recoilAmountY;
    }
}
