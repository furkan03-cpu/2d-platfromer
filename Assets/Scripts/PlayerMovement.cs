using UnityEngine; // Unity'nin temel oyun nesnelerine ve fizik bileşenlerine erişmemizi sağlar.
using UnityEngine.InputSystem; // Yeni Input System içindeki InputAction ve cihaz bağlamalarını kullanmamızı sağlar.

[RequireComponent(typeof(Rigidbody2D))] // Bu scriptin çalışması için nesnede Rigidbody2D bulunmasını zorunlu kılar.
public class PlayerMovement : MonoBehaviour // Oyuncunun hareketini ve dash davranışını yöneten bileşeni tanımlar.
{ // Sınıfın gövdesi burada başlar.
    [Header("Hareket Ayarları")] // Inspector'da hareket ayarlarının üstüne bir başlık ekler.
    [SerializeField, Min(0f)] private float moveSpeed = 5f; // Normal hareket sırasında ulaşılacak en yüksek hızı ayarlar.
    [SerializeField, Min(0f)] private float acceleration = 20f; // Tuşa basıldığında hızın saniyede ne kadar artacağını belirler.
    [SerializeField, Min(0f)] private float deceleration = 25f; // Tuş bırakıldığında hızın saniyede ne kadar azalacağını belirler.

    [Header("Dash Ayarları")] // Inspector'da dash ayarlarını ayrı bir başlık altında gösterir.
    [SerializeField, Min(0f)] private float dashSpeed = 14f; // Dash sırasında uygulanacak hızı ayarlar.
    [SerializeField, Min(0f)] private float dashDuration = 0.18f; // Dash'in kaç saniye süreceğini belirler.
    [SerializeField, Min(0f)] private float dashCooldown = 0.6f; // Bir dash'ten sonra yeniden dash yapılabilmesi için gereken beklemeyi belirler.

    private Rigidbody2D body; // Oyuncunun fizik hareketini yöneten Rigidbody2D bileşenini saklar.
    private InputAction moveAction; // Klavye ve gamepad hareket girdisini okuyacak eylemi saklar.
    private InputAction dashAction; // Dash tuşu veya gamepad düğmesi girdisini okuyacak eylemi saklar.
    private Vector2 moveInput; // En son okunan, normalize edilmemiş oyuncu hareket girdisini saklar.
    private Vector2 lastMoveDirection = Vector2.up; // Girdi yokken dash yönü için son yönü tutar; ilk dash yukarı gider.
    private Vector2 dashDirection; // O anki dash sırasında sabit kalacak yönü saklar.
    private float dashTimeRemaining; // Devam eden dash'in bitmesine kalan süreyi tutar.
    private float dashCooldownRemaining; // Yeniden dash yapılmasına kalan bekleme süresini tutar.

    private bool IsDashing => dashTimeRemaining > 0f; // Kalan dash süresine bakarak dash'in sürüp sürmediğini bildirir.

    private void Awake() // Bileşen etkinleştirilirken gerekli bileşenleri ve giriş eylemlerini hazırlar.
    { // Awake metodunun gövdesi burada başlar.
        body = GetComponent<Rigidbody2D>(); // Aynı nesnedeki Rigidbody2D bileşenine erişim alır.
        CreateInputActions(); // Harici bir inputactions dosyası gerektirmeden girişleri kod içinde oluşturur.
    } // Awake metodunun gövdesi burada biter.

    private void OnEnable() // Bileşen etkin olduğunda giriş eylemlerini dinlemeye başlar.
    { // OnEnable metodunun gövdesi burada başlar.
        moveAction?.Enable(); // Hareket eylemi oluşturulmuşsa klavye ve gamepad girdisini etkinleştirir.
        dashAction?.Enable(); // Dash eylemi oluşturulmuşsa dash düğmelerini etkinleştirir.
    } // OnEnable metodunun gövdesi burada biter.

    private void OnDisable() // Bileşen devre dışı bırakıldığında giriş dinlemeyi durdurur.
    { // OnDisable metodunun gövdesi burada başlar.
        moveAction?.Disable(); // Hareket girdisinin okunmasını durdurur.
        dashAction?.Disable(); // Dash girdisinin okunmasını durdurur.
    } // OnDisable metodunun gövdesi burada biter.

    private void OnDestroy() // Nesne yok edilirken oluşturulan giriş eylemlerini temizler.
    { // OnDestroy metodunun gövdesi burada başlar.
        moveAction?.Dispose(); // Hareket eyleminin ayırdığı kaynakları serbest bırakır.
        dashAction?.Dispose(); // Dash eyleminin ayırdığı kaynakları serbest bırakır.
    } // OnDestroy metodunun gövdesi burada biter.

    private void CreateInputActions() // Klavye ve gamepad bağlamalarını kod içinde tanımlar.
    { // CreateInputActions metodunun gövdesi burada başlar.
        moveAction = new InputAction("Move", InputActionType.Value); // İki eksenli hareket değeri üretecek bir eylem oluşturur.
        moveAction.AddCompositeBinding("2DVector") // WASD tuşlarını sekiz yönlü bir klavye hareketi olarak eşler.
            .With("Up", "<Keyboard>/w") // W tuşunu yukarı yönüne bağlar.
            .With("Down", "<Keyboard>/s") // S tuşunu aşağı yönüne bağlar.
            .With("Left", "<Keyboard>/a") // A tuşunu sol yönüne bağlar.
            .With("Right", "<Keyboard>/d"); // D tuşunu sağ yönüne bağlar.
        moveAction.AddCompositeBinding("2DVector") // Ok tuşlarını da sekiz yönlü ikinci bir klavye seçeneği yapar.
            .With("Up", "<Keyboard>/upArrow") // Yukarı ok tuşunu yukarı yönüne bağlar.
            .With("Down", "<Keyboard>/downArrow") // Aşağı ok tuşunu aşağı yönüne bağlar.
            .With("Left", "<Keyboard>/leftArrow") // Sol ok tuşunu sol yönüne bağlar.
            .With("Right", "<Keyboard>/rightArrow"); // Sağ ok tuşunu sağ yönüne bağlar.
        moveAction.AddBinding("<Gamepad>/leftStick"); // Gamepad'in sol analog çubuğunu hareket girdisine bağlar.

        dashAction = new InputAction("Dash", InputActionType.Button); // Tek basımlık dash girdisi için bir eylem oluşturur.
        dashAction.AddBinding("<Keyboard>/space"); // Space tuşunu dash eylemine bağlar.
        dashAction.AddBinding("<Gamepad>/buttonSouth"); // Gamepad'in güney düğmesini (Xbox A / PlayStation Cross) dash'e bağlar.
        dashAction.performed += OnDashPerformed; // Eylem tetiklendiğinde dash başlatma metodunu çağırır.
    } // CreateInputActions metodunun gövdesi burada biter.

    private void Update() // Her görüntü karesinde girişleri okur ve oyun sayaçlarını günceller.
    { // Update metodunun gövdesi burada başlar.
        moveInput = moveAction.ReadValue<Vector2>(); // Klavye ya da gamepad'den gelen hareket yönünü okur.
        if (moveInput.sqrMagnitude > 1f) moveInput.Normalize(); // Çapraz girdi de dahil tüm hareket yönlerini birim uzunluğa indirger.

        if (moveInput.sqrMagnitude > 0.01f) lastMoveDirection = moveInput.normalized; // Oyuncu hareket ederken en son yönü dash için kaydeder.
        if (dashTimeRemaining > 0f) dashTimeRemaining = Mathf.Max(0f, dashTimeRemaining - Time.deltaTime); // Dash süresini azaltır ve sıfırın altına inmesini önler.
        if (dashCooldownRemaining > 0f) dashCooldownRemaining = Mathf.Max(0f, dashCooldownRemaining - Time.deltaTime); // Dash bekleme süresini azaltır ve sıfırın altına inmesini önler.
    } // Update metodunun gövdesi burada biter.

    private void FixedUpdate() // Fizik adımında Rigidbody2D hızını günceller.
    { // FixedUpdate metodunun gövdesi burada başlar.
        if (IsDashing) // Dash süresi devam ediyorsa normal hareket yumuşatmasını atlar.
        { // Dash koşulunun gövdesi burada başlar.
            body.linearVelocity = dashDirection * dashSpeed; // Sabit dash yönünde ve ayarlanan dash hızında hareket ettirir.
            return; // Bu fizik adımında normal hareket kodunun çalışmasını engeller.
        } // Dash koşulunun gövdesi burada biter.

        Vector2 targetVelocity = moveInput * moveSpeed; // Okunan girdi ve normal hızdan ulaşılmak istenen hızı hesaplar.
        float speedChange = moveInput.sqrMagnitude > 0.01f ? acceleration : deceleration; // Girdi varsa hızlanmayı, yoksa yavaşlamayı seçer.
        body.linearVelocity = Vector2.MoveTowards(body.linearVelocity, targetVelocity, speedChange * Time.fixedDeltaTime); // Mevcut hızı hedefe doğru kademeli olarak yaklaştırır.
    } // FixedUpdate metodunun gövdesi burada biter.

    private void OnDashPerformed(InputAction.CallbackContext context) // Dash tuşuna basıldığında dash başlatmayı dener.
    { // OnDashPerformed metodunun gövdesi burada başlar.
        if (IsDashing || dashCooldownRemaining > 0f) return; // Dash sürüyorsa veya bekleme varsa yeni dash'i reddeder.

        dashDirection = moveInput.sqrMagnitude > 0.01f ? moveInput.normalized : lastMoveDirection; // Hareket girdisi varsa o yöne, yoksa son yöne atılmayı seçer.
        dashTimeRemaining = dashDuration; // Dash zamanlayıcısını Inspector'dan ayarlanan süreye kurar.
        dashCooldownRemaining = dashCooldown; // Yeni dash için Inspector'dan ayarlanan beklemeyi başlatır.
    } // OnDashPerformed metodunun gövdesi burada biter.
} // PlayerMovement sınıfının gövdesi burada biter.
