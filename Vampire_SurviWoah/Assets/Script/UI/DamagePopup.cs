using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    [Header("Pop up setting")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float lifetime = 0.5f;

    private float disappearTimer;
    private TextMeshPro textMesh;
    private Color textColor;

    private void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
        textColor = textMesh.color;
    }

    private void OnEnable()
    {
        // Reset time
        disappearTimer = lifetime;

        textColor.a = 1f;
        if (textMesh != null) textMesh.color = textColor;
    }

    public void Setup(int damageAmount, Color color)
    {
        textMesh.text = damageAmount.ToString();
        textColor = color;
        textMesh.color = textColor;
    }

    private void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;
        disappearTimer -= Time.deltaTime;

        if (disappearTimer < 0.25f)
        {
            textColor.a -= 4f * Time.deltaTime;
            textMesh.color = textColor;

            if (textColor.a <= 0)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
