using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public float moveSpeed = 5f;          // Kuşun hareket hızı
    public float turnSpeed = 200f;        // Kuşun dönüş hızı (derece/saniye)
    public float directionChangeInterval = 3f;  // Yön değiştirme aralığı
    public Transform headTransform;       // Kuşun başını temsil eden Transform
    public Sprite originalBirdSprite;     // Kuşun orijinal görünümü
    public Sprite carryingBirdSprite;     // Kuşun kertenkeleyi taşıdığı görünüm
    public Transform nestTransform;       // Yuvanın Transform'u

    private SpriteRenderer spriteRenderer; // Kuşun SpriteRenderer bileşeni
    private float timeSinceLastChange = 0f;     // Son yön değiştirmeden beri geçen süre
    private float targetAngle = 0f;             // Hedef açı
    private Vector2 targetPosition;             // Hedef pozisyon
    private bool hasTarget = false;             // Hedef var mı
    private bool carryingLizard = false;        // Kertenkele taşıyor mu

    private BirdFieldOfView fov;                // Görüş alanı scripti

    [SerializeField] float CloseRange = 2f;

    void Start()
    {
        fov = GetComponent<BirdFieldOfView>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetNewRandomTargetAngle();
    }

    void Update()
    {
        if (carryingLizard)
        {
            MoveTowardsNest();
        }
        else if (fov.CanSeeTarget)
        {
            MoveTowardsTarget();
        }
        else
        {
            RandomMovement();
        }

        AdjustHeadDirection();
    }

    public void SetTarget(Vector2 newTargetPosition)
    {
        targetPosition = newTargetPosition;
        hasTarget = true;
    }

    private void MoveTowardsTarget()
    {
        if (!hasTarget) return;

        // Hedefe doğru yönel
        Vector2 directionToTarget = (targetPosition - (Vector2)transform.position).normalized;
        float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;

        // Kuşu döndür
        float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle, turnSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Kuşu hareket ettir
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    private void MoveTowardsNest()
    {
        // Yuvaya doğru yönel
        Vector2 directionToNest = (nestTransform.position - transform.position).normalized;
        float nestAngle = Mathf.Atan2(directionToNest.y, directionToNest.x) * Mathf.Rad2Deg;

        // Kuşu döndür
        float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, nestAngle, turnSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Kuşu hareket ettir
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);

        // Yuvaya ulaşıldı mı kontrol et
        if (Vector2.Distance(transform.position, nestTransform.position) < CloseRange)
        {
            DropLizard();
        }
    }

    private void DropLizard()
    {
        carryingLizard = false;
        spriteRenderer.sprite = originalBirdSprite;
        SetNewRandomTargetAngle();
    }

    private void RandomMovement()
    {
        // Kuşun ileriye doğru hareket etmesi
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);

        // Yön değiştirme aralığını kontrol et
        timeSinceLastChange += Time.deltaTime;
        if (timeSinceLastChange >= directionChangeInterval)
        {
            SetNewRandomTargetAngle();
            timeSinceLastChange = 0f;
        }

        // Kuşu döndür
        float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle, turnSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void SetNewRandomTargetAngle()
    {
        targetAngle = Random.Range(0f, 360f);
    }

    private void AdjustHeadDirection()
    {
        if (headTransform != null)
        {
            // Hedefe doğru yönel
            Vector2 directionToTarget = (targetPosition - (Vector2)transform.position).normalized;
            float headAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;

            // Kuşun başını döndür
            headTransform.rotation = Quaternion.Euler(0, 0, headAngle);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Lizard")) // Kertenkeleyi belirten tag
        {
            Destroy(collision.gameObject); // Kertenkeleyi yok et
            spriteRenderer.sprite = carryingBirdSprite; // Kuşun görünümünü değiştir
            carryingLizard = true; // Kertenkeleyi taşıyor
            hasTarget = false; // Mevcut hedefi iptal et
        }
    }
}
