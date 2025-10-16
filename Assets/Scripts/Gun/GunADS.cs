using UnityEngine;

public class GunADS : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField] private Camera fpsCam;
    [SerializeField] public GameObject crosshair;
    [SerializeField] private float zoomFOV = 30f;
    [SerializeField] private float zoomSpeed = 10f;
    private float normalFOV;

    [Header("Position Settings")]
    [SerializeField] private Transform gunModel;
    private Vector3 normalPos;
    private Quaternion normalRot;
    [SerializeField] private Vector3 aimPos;
    [SerializeField] private Vector3 aimRot;
    [SerializeField] private float aimSpeed = 10f;

    private bool isAiming = false;

    // Recoil kickback
    private Vector3 recoilOffset = Vector3.zero;
    private float recoilReturnSpeed = 10f;

    void Start()
    {
        if (fpsCam == null) fpsCam = Camera.main;
        normalFOV = fpsCam.fieldOfView;

        if (gunModel != null)
        {
            normalPos = gunModel.localPosition;
            normalRot = gunModel.localRotation;
        }
    }

    void Update()
    {
        isAiming = Input.GetButton("Fire2");
        HandleADS();
    }

    void HandleADS()
    {
        if (crosshair != null)
            crosshair.SetActive(!isAiming);

        // Recoil hồi dần
        recoilOffset = Vector3.Lerp(recoilOffset, Vector3.zero, Time.deltaTime * recoilReturnSpeed);

        if (isAiming)
        {
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, zoomFOV, Time.deltaTime * zoomSpeed);

            if (gunModel != null)
            {
                gunModel.localPosition = Vector3.Lerp(gunModel.localPosition, aimPos + recoilOffset, Time.deltaTime * aimSpeed);
                gunModel.localRotation = Quaternion.Lerp(gunModel.localRotation, Quaternion.Euler(aimRot), Time.deltaTime * aimSpeed);
            }
        }
        else
        {
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, normalFOV, Time.deltaTime * zoomSpeed);

            if (gunModel != null)
            {
                gunModel.localPosition = Vector3.Lerp(gunModel.localPosition, normalPos + recoilOffset, Time.deltaTime * aimSpeed);
                gunModel.localRotation = Quaternion.Lerp(gunModel.localRotation, normalRot, Time.deltaTime * aimSpeed);
            }
        }
    }

    // Hàm để Gun.cs gọi khi bắn
    public void AddRecoilKickback(float amount)
    {
        recoilOffset -= Vector3.forward * amount;
    }

    // Hàm để Gun.cs gọi sau reload
    public void ForceUpdateADS()
    {
        if (isAiming)
        {
            fpsCam.fieldOfView = zoomFOV;
            if (gunModel != null)
            {
                gunModel.localPosition = aimPos;
                gunModel.localRotation = Quaternion.Euler(aimRot);
            }
        }
        else
        {
            fpsCam.fieldOfView = normalFOV;
            if (gunModel != null)
            {
                gunModel.localPosition = normalPos;
                gunModel.localRotation = normalRot;
            }
        }
    }
}
