using UnityEngine;
using System.Collections;

public class PolarityGun : MonoBehaviour
{
    [Header("Silah Ayarlarý")]
    public float range = 100f;
    public Camera playerCamera;

    [Tooltip("Lazerin çýkacaðý namlu ucu objesi")]
    public Transform firePoint;

    [Header("Görsel Efektler (Lazer)")]
    public LineRenderer lineRenderer;
    public float laserDuration = 0.05f;

    [Header("Ses Efektleri")]
    public AudioSource audioSource;
    public AudioClip zapSound;
    public float minPitch = 0.85f;
    public float maxPitch = 1.15f;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) ShootRay(MagneticObject.Polarity.Positive, Color.red);
        if (Input.GetMouseButtonDown(1)) ShootRay(MagneticObject.Polarity.Negative, Color.cyan);
        if (Input.GetMouseButtonDown(2)) ShootRay(MagneticObject.Polarity.Neutral, Color.gray);
    }

    private void ShootRay(MagneticObject.Polarity newPolarity, Color laserColor)
    {
        // 1. SÝLAH PATLADIÐINDA HER TÜRLÜ SES ÇIKSIN (Gökyüzüne sýksan bile)
        if (audioSource != null && zapSound != null)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch);
            audioSource.PlayOneShot(zapSound);
        }

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // 2. LAZER ÇÝZÝMÝ (Line Renderer ve Fire Point atandýysa çalýþýr)
        if (lineRenderer != null && firePoint != null)
        {
            lineRenderer.SetPosition(0, firePoint.position);
            lineRenderer.startColor = laserColor;
            lineRenderer.endColor = laserColor;

            if (Physics.Raycast(ray, out hit, range))
            {
                lineRenderer.SetPosition(1, hit.point);
            }
            else
            {
                lineRenderer.SetPosition(1, ray.GetPoint(range));
            }

            StartCoroutine(ShootLaserRoutine());
        }

        // 3. KÜPÜN KUTBUNU DEÐÝÞTÝRME MANTIÐI
        if (Physics.Raycast(ray, out hit, range))
        {
            MagneticObject magObj = hit.collider.GetComponent<MagneticObject>();
            if (magObj != null)
            {
                magObj.ChangePolarity(newPolarity);
            }
        }
    }

    private IEnumerator ShootLaserRoutine()
    {
        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
            yield return new WaitForSeconds(laserDuration);
            lineRenderer.enabled = false;
        }
    }
}