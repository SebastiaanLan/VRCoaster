using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class VRPlayer : MonoBehaviour
{
    public Transform cameraTransform;
    public Transform gunHoldPosition;
    public Transform GunPlacement;
    public Transform gunSnapPosition;
    public Transform tempGun;

    public VRGun heldGun;
    public Transform[] Guns;

    public KeyCode pickupDropKey = KeyCode.F;
    public KeyCode fireGunKey = KeyCode.Mouse0;

    public KeyCode NextSwitchKey = KeyCode.Keypad1;
    public KeyCode PrevSwitchKey = KeyCode.Keypad2;

    public float mouseSensitivity = 120f;

    private float minVerticalAngle = -90f;
    private float maxVerticalAngle = 90f;

    private float xRotation = 0f;
    private float yRotation = 0f;

    private bool holdingGun = false;

    public int playerScore = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        //tempGun = Instantiate(Guns[0], GunPlacement.position, GunPlacement.rotation, GunPlacement) as Transform;
        //heldGun = tempGun.GetChild(0).GetChild(0).GetComponent<VRGun>();
    }
    
    // Update is called once per frame
    void Update()
    {
        LookController();
        HandlePickupInput();
        handleSwitchWeapon();

        if (holdingGun)
        {
            bool fireGunDown = Input.GetKeyDown(fireGunKey);
            bool fireGunUp = Input.GetKeyUp(fireGunKey);

            if (fireGunDown)
            {
                if (heldGun.isAutomatic){
                    heldGun.triggerDown();
                } else {
                    heldGun.FireBullet();
                }
            }
            if (fireGunUp) {
                heldGun.triggerUp();
            }
        }
    }

    void LookController()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        yRotation += mouseX;

        xRotation = Mathf.Clamp(xRotation, minVerticalAngle, maxVerticalAngle);
        //yRotation = Mathf.Clamp(yRotation, minVerticalAngle, maxVerticalAngle);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    void HandlePickupInput()
    {
        bool pickupKeyPressed = Input.GetKeyDown(pickupDropKey);

        if (pickupKeyPressed)
        {
            if (!holdingGun)
            {
                heldGun.transform.SetParent(gunHoldPosition);
                heldGun.transform.localPosition = Vector3.zero;
                heldGun.transform.localRotation = Quaternion.identity;

                holdingGun = true;
            } else
            {
                heldGun.transform.SetParent(gunSnapPosition);
                heldGun.transform.position = gunSnapPosition.position;
                heldGun.transform.rotation = gunSnapPosition.rotation;

                holdingGun = false;
            }
        }
    }

    void handleSwitchWeapon() {
        bool SwitchKeyPressed = Input.GetKeyDown(NextSwitchKey);

        if (SwitchKeyPressed) {

        }
    }
}
