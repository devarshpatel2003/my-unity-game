using UnityEngine;
using System.Collections;
using TMPro;

public class PistolShooting : MonoBehaviour
{
    public Camera playerCamera;
    public float range = 100f;
    public float fireRate = 0.3f;
    public GameObject muzzleFlash;
    public MouseLook mouseLook;
    public float recoilAmount = 2f;
    public Transform weaponTransform;
    public float weaponRecoilDistance = 0.12f;
    public float maxWeaponRecoil = 0.60f;
    public float weaponRecoilRecovery = 10f;
    public CrosshairController crosshairController;
    public GameObject bulletImpactPrefab;
    public GameObject hitMarker;
    public AudioSource hitAudioSource;
    public AudioClip hitSound;
    public AudioClip reloadSound;

    private float nextFireTime = 0f;
    private Vector3 originalWeaponPosition;
    private Quaternion originalWeaponRotation;
    private float currentWeaponRecoil = 0f;
    private Vector3 currentReloadOffSet = Vector3.zero;
    private float reloadRotationSpeed = 8f;
    private float reloadSideMovement = 0.08f;

    public int magazineCapacity = 12;
    public int currentAmmo = 12;
    public int reserveAmmo = 48;

    public TMP_Text ammoText;
    public GameObject reloadText;
    public GameObject reloadOverlay;

    public float reloadTime = 2f;
    private bool isReloading = false;

    void Start()
    {
        originalWeaponPosition = weaponTransform.localPosition;
        originalWeaponRotation = weaponTransform.localRotation;

        UpdateAmmoUI();

        //if (crosshairController != null)
        //{
        //    crosshairController.OnShoot();
        //}
        //else
        //{
        //    Debug.LogError("Crosshair Controller is NULL");
        //}
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
        }
        //if (Input.GetMouseButtonDown(0))
        //{ 
        //    Shoot();
        //}
        //if(Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        //if(Input.GetMouseButton(0) && Time.time >= nextFireTime)
        if(Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }

        //currentWeaponRecoil = Mathf.Lerp(currentWeaponRecoil, 0f, 10f * Time.deltaTime);

        //weaponTransform.localPosition = originalWeaponPosition + new Vector3(0f, 0f, -currentWeaponRecoil);

        if(!Input.GetMouseButton(0))
        {
            //currentWeaponRecoil = Mathf.Lerp(currentWeaponRecoil, 0f, 10f * Time.deltaTime);
            currentWeaponRecoil = Mathf.Lerp(currentWeaponRecoil, 0f, weaponRecoilRecovery * Time.deltaTime);
        }

        //weaponTransform.localPosition = originalWeaponPosition + new Vector3(0f, 0f, -currentWeaponRecoil);
        weaponTransform.localPosition = originalWeaponPosition + new Vector3(0f, 0f, -currentWeaponRecoil) + currentReloadOffSet;

        currentReloadOffSet = Vector3.Lerp(
            currentReloadOffSet,
            //isReloading ? new Vector3(0f, -0.25f, 0f) : Vector3.zero,
            isReloading ? new Vector3(reloadSideMovement, -0.25f, 0f) :Vector3.zero,
            8f * Time.deltaTime
        );

        //weaponTransform.localRotation = Quaternion.Lerp(
        //    weaponTransform.localRotation,
        //    isReloading ? Quaternion.Euler(15f, 0f, 0f) : Quaternion.identity,
        //    8f * Time.deltaTime
        //);

        weaponTransform.localRotation = Quaternion.Lerp(
            weaponTransform.localRotation,
            isReloading ? originalWeaponRotation * Quaternion.Euler(15f, 0f, -5f) : originalWeaponRotation,
            //8f * Time.deltaTime
            reloadRotationSpeed * Time.deltaTime
        );
    }

    //void Shoot()
    //{
    //    Ray ray = playerCamera.ViewportPointToRay(
    //        new Vector3(0.5f, 0.5f, 0f));

    //    if (Physics.Raycast(ray, out RaycastHit hit, range))
    //    {
    //        Debug.Log("Hit: " + hit.collider.name);
    //    }
    //    else
    //    {
    //        Debug.Log("Miss");
    //    }
    //}
    void Shoot()
    {
        if(isReloading || currentAmmo <= 0)
        {
            return;
        }

        currentAmmo--;
        UpdateAmmoUI();

        ScoreManager.instance.AddShot();
        Debug.Log("SHOOT METHOD CALLED");

        muzzleFlash.SetActive(true);
        StartCoroutine(HideMuzzleFlash());

        mouseLook.ApplyRecoil(recoilAmount);
        //crosshairController.OnShoot();
        Debug.Log("Crosshair Controller: " + crosshairController);

        if(crosshairController != null)
        {
            crosshairController.OnShoot();
        }
        else
        {
            Debug.LogError("Crosshair Controller is NULL");
        }

        //currentWeaponRecoil += weaponRecoilDistance;
        currentWeaponRecoil = Mathf.Clamp(currentWeaponRecoil + weaponRecoilDistance, 0f, maxWeaponRecoil);
        Debug.Log("Weapon Recoil: " + currentWeaponRecoil);

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            //Instantiate(bulletImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            if(bulletImpactPrefab != null)
            {
                Instantiate(bulletImpactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            }
            else
            {
                Debug.LogError("Bullet Impact Prefab is NULL.");
            }

            Target target = hit.collider.GetComponent<Target>();

            if (target != null)
            {
                target.Hit();
                //hitAudioSource.PlayOneShot(hitAudioSource.clip);
                hitAudioSource.PlayOneShot(hitSound);
                hitMarker.SetActive(true);
                StartCoroutine(HideHitMarker());
                Debug.Log("Target destroyed: " + hit.collider.name);
            }
            else
            {
                Debug.Log("Hit: " + hit.collider.name);
            }
        }
        else
        {
            Debug.Log("Miss");
        }
    }

    void UpdateAmmoUI()
    {
        ammoText.text = "AMMO: " + currentAmmo + " / " + reserveAmmo;

        if(currentAmmo <= 3)
        {
            ammoText.color = Color.red;
        }
        else
        {
            ammoText.color = Color.white;
        }
    }

    IEnumerator Reload()
    {
        if(isReloading || currentAmmo == magazineCapacity || reserveAmmo <= 0)
        {
            yield break;
        }

        isReloading = true;
        reloadText.SetActive(true);
        reloadOverlay.SetActive(true);
        hitAudioSource.PlayOneShot(reloadSound);

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = magazineCapacity - currentAmmo;
        int ammoToLoad = Mathf.Min(ammoNeeded, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        UpdateAmmoUI();

        isReloading = false;
        reloadText.SetActive(false);
        reloadOverlay.SetActive(false);
    }

    IEnumerator HideMuzzleFlash()
    {
        yield return new WaitForSeconds(0.05f);

        muzzleFlash.SetActive(false);
    }

    IEnumerator HideHitMarker()
    {
        yield return new WaitForSeconds(0.15f);
        hitMarker.SetActive(false);
    }
}