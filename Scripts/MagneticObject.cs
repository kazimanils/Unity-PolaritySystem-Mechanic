using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(MeshRenderer))]
public class MagneticObject : MonoBehaviour
{
    public enum Polarity { Neutral, Positive, Negative }

    [Header("Manyetik Ayarlar")]
    public Polarity currentPolarity = Polarity.Neutral;
    public float magneticForce = 50f;
    public float effectRadius = 15f;

    [Header("Görsel Ayarlar (Materyaller)")]
    public Material neutralMat;
    public Material positiveMat;
    public Material negativeMat;

    private Rigidbody rb;
    private MeshRenderer meshRenderer;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
        UpdateVisuals();
    }

    private void FixedUpdate()
    {
        if (currentPolarity == Polarity.Neutral) return;

        // Etraftaki diðer objeleri tara
        Collider[] colliders = Physics.OverlapSphere(transform.position, effectRadius);
        foreach (Collider col in colliders)
        {
            if (col.gameObject == this.gameObject) continue;

            MagneticObject otherMag = col.GetComponent<MagneticObject>();
            if (otherMag != null && otherMag.currentPolarity != Polarity.Neutral)
            {
                ApplyMagneticForce(otherMag);
            }
        }
    }

    private void ApplyMagneticForce(MagneticObject other)
    {
        Vector3 direction = transform.position - other.transform.position;
        float distance = direction.magnitude;
        direction.Normalize();

        float forceMagnitude = magneticForce / Mathf.Max(distance, 1f);

        if (this.currentPolarity == other.currentPolarity)
        {
            // Ayný Kutuplar Ýter
            rb.AddForce(direction * forceMagnitude, ForceMode.Force);
        }
        else
        {
            // Zýt Kutuplar Çeker
            rb.AddForce(-direction * forceMagnitude, ForceMode.Force);
        }
    }

    // Dýþarýdan kutbu deðiþtirmek için kullanacaðýmýz fonksiyon
    public void ChangePolarity(Polarity newPolarity)
    {
        currentPolarity = newPolarity;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (meshRenderer == null) return;

        switch (currentPolarity)
        {
            case Polarity.Neutral: meshRenderer.material = neutralMat; break;
            case Polarity.Positive: meshRenderer.material = positiveMat; break;
            case Polarity.Negative: meshRenderer.material = negativeMat; break;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, effectRadius);
    }
}