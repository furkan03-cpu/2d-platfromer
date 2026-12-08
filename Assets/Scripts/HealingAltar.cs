using System.Collections.Generic; // E ile etkileşim modunda yakındaki oyuncu collider'larını saklamak için HashSet sağlar.
using UnityEngine; // Unity nesnelerine, trigger alanına ve görsel bileşenlere erişmemizi sağlar.
using UnityEngine.InputSystem; // E etkileşimini harici inputactions dosyası olmadan tanımlamamızı sağlar.

[RequireComponent(typeof(Collider2D))] // Sunak etkileşim alanının collider bileşenine sahip olmasını zorunlu kılar.
public class HealingAltar : MonoBehaviour // Tek kullanımlık iyileştirme sunağının etkileşimini ve görünümünü yönetir.
{ // Sınıfın gövdesi burada başlar.
    private enum ActivationMode // Inspector'dan seçilebilecek kullanım biçimlerini listeler.
    { // Enum değerlerinin gövdesi burada başlar.
        OnTriggerEnter, // Oyuncu alana girer girmez sunağı kullanır.
        PressE // Oyuncu alanın içindeyken E tuşuna basınca sunağı kullanır.
    } // ActivationMode enum'unun gövdesi burada biter.

    [Header("Sunak Ayarları")] // Inspector'da sunakla ilgili değerleri bir arada gösterir.
    [SerializeField] private ActivationMode activationMode = ActivationMode.OnTriggerEnter; // Sunak kullanımının alana girişte mi E ile mi olacağını seçtirir.
    [SerializeField, Min(1)] private int healAmount = 1; // Oyuncuya verilecek iyileştirme miktarını belirler.
    [SerializeField] private SpriteRenderer altarRenderer; // Kullanımdan sonra soldurulacak sunak görselini saklar.
    [SerializeField, Range(0f, 1f)] private float usedAlpha = 0.35f; // Kullanılmış sunak görselinin saydamlığını belirler.

    private readonly HashSet<Collider2D> playersInRange = new HashSet<Collider2D>(); // Trigger alanındaki oyuncu collider'larını tekrar eklemeden saklar.
    private Collider2D altarTrigger; // Sunak etkileşim alanının collider'ını saklar.
    private InputAction interactAction; // E tuşuna basılmasını algılayacak yeni Input System eylemini saklar.
    private Color originalColor; // Sunak görselinin kullanım öncesi rengini saklar.
    private bool hasOriginalColor; // Görselin başlangıç renginin kaydedilip kaydedilmediğini belirtir.
    private bool isUsed; // Sunağın daha önce kullanılıp kullanılmadığını takip eder.

    private void Awake() // Sunak hazırlanırken collider, görsel ve giriş eylemini ayarlar.
    { // Awake metodunun gövdesi burada başlar.
        altarTrigger = GetComponent<Collider2D>(); // Aynı nesnedeki collider'ı etkileşim alanı olarak alır.
        if (altarTrigger != null) altarTrigger.isTrigger = true; // Collider'ı fiziksel engel yerine trigger alanı yapar.

        if (altarRenderer == null) altarRenderer = GetComponentInChildren<SpriteRenderer>(); // Inspector'da görsel verilmemişse çocuk nesnelerde arar.
        if (altarRenderer != null) // Görsel bulunduğunda başlangıç rengini kaydetmeye hazırlanır.
        { // Görsel koşulunun gövdesi burada başlar.
            originalColor = altarRenderer.color; // Kullanılmamış sunak rengini saklar.
            hasOriginalColor = true; // Başlangıç renginin kaydedildiğini işaretler.
        } // Görsel koşulunun gövdesi burada biter.

        interactAction = new InputAction("Interact", InputActionType.Button); // Tek basımlık bir etkileşim eylemi oluşturur.
        interactAction.AddBinding("<Keyboard>/e"); // E tuşunu sunakla etkileşim eylemine bağlar.
        interactAction.performed += OnInteractPerformed; // Eylem gerçekleştiğinde yakındaki oyuncuyla etkileşimi dener.
    } // Awake metodunun gövdesi burada biter.

    private void OnEnable() // Sunak etkinleştiğinde E tuşu eylemini dinlemeye başlar.
    { // OnEnable metodunun gövdesi burada başlar.
        interactAction?.Enable(); // Eylem oluşturulmuşsa etkileşimi etkinleştirir.
    } // OnEnable metodunun gövdesi burada biter.

    private void OnDisable() // Sunak devre dışı kaldığında E tuşunu dinlemeyi durdurur.
    { // OnDisable metodunun gövdesi burada başlar.
        interactAction?.Disable(); // Etkileşim eylemini devre dışı bırakır.
    } // OnDisable metodunun gövdesi burada biter.

    private void OnDestroy() // Sunak yok edilirken giriş eyleminin kaynaklarını temizler.
    { // OnDestroy metodunun gövdesi burada başlar.
        interactAction?.Dispose(); // InputAction tarafından kullanılan kaynakları serbest bırakır.
    } // OnDestroy metodunun gövdesi burada biter.

    private void OnTriggerEnter2D(Collider2D other) // Bir collider sunak alanına girdiğinde oyuncu olup olmadığını kontrol eder.
    { // OnTriggerEnter2D metodunun gövdesi burada başlar.
        if (!IsPlayer(other)) return; // Player tag'i olmayan bir nesnenin sunak kullanmasını engeller.
        playersInRange.Add(other); // Oyuncuyu E ile etkileşebilmesi için yakındaki oyunculara ekler.

        if (activationMode == ActivationMode.OnTriggerEnter) UseAltar(other); // Giriş modu seçiliyse sunağı hemen kullanır.
    } // OnTriggerEnter2D metodunun gövdesi burada biter.

    private void OnTriggerExit2D(Collider2D other) // Bir collider sunak alanından çıktığında oyuncu listesini günceller.
    { // OnTriggerExit2D metodunun gövdesi burada başlar.
        playersInRange.Remove(other); // Alandan çıkan collider'ı E ile etkileşim listesinden çıkarır.
    } // OnTriggerExit2D metodunun gövdesi burada biter.

    private void OnInteractPerformed(InputAction.CallbackContext context) // E tuşuna basıldığında sunakla etkileşimi dener.
    { // OnInteractPerformed metodunun gövdesi burada başlar.
        if (isUsed || activationMode != ActivationMode.PressE) return; // Sunak kullanılmışsa veya E modu seçili değilse çıkar.

        foreach (Collider2D playerCollider in playersInRange) // Trigger alanındaki oyuncu collider'larını sırayla kontrol eder.
        { // foreach döngüsünün gövdesi burada başlar.
            if (playerCollider == null) continue; // Yok edilmiş bir collider varsa onu atlayıp sıradakine geçer.
            UseAltar(playerCollider); // Yakındaki oyuncunun sunağı kullanmasını sağlar.
            return; // Bir oyuncu yeterli olduğu için döngüden çıkar.
        } // foreach döngüsünün gövdesi burada biter.
    } // OnInteractPerformed metodunun gövdesi burada biter.

    private bool IsPlayer(Collider2D other) // Collider'ın kendisi veya kökü Player tag'ine sahip mi diye bakar.
    { // IsPlayer metodunun gövdesi burada başlar.
        Transform current = other.transform; // Tag kontrolüne collider'ın kendi nesnesinden başlar.
        while (current != null) // Hiyerarşideki tüm üst nesneleri sırayla kontrol eder.
        { // while döngüsünün gövdesi burada başlar.
            if (current.CompareTag("Player")) return true; // Herhangi bir üst nesne Player ise oyuncu olduğunu bildirir.
            current = current.parent; // Bir üst nesneye çıkar.
        } // while döngüsünün gövdesi burada biter.
        return false; // Hiyerarşide Player tag'i yoksa collider oyuncuya ait değildir.
    } // IsPlayer metodunun gövdesi burada biter.

    private void UseAltar(Collider2D playerCollider) // Oyuncuyu iyileştirir ve sunağı bir daha kullanılamayacak hale getirir.
    { // UseAltar metodunun gövdesi burada başlar.
        if (isUsed) return; // Trigger olayı birden fazla kez geldiyse ikinci kullanımı engeller.
        isUsed = true; // İyileştirmeyi uygulamadan önce sunağı kullanılmış olarak işaretler.

        IHealable healable = playerCollider.GetComponentInParent<IHealable>(); // Oyuncuda veya üst nesnelerinde IHealable arar.
        if (healable != null) // İyileştirme arayüzü bulunduysa oyuncunun kendi metodunu çağırır.
        { // İyileştirme koşulunun gövdesi burada başlar.
            healable.Heal(healAmount); // Ayarlanan can miktarını oyuncuya iletir.
        } // İyileştirme koşulunun gövdesi burada biter.
        else // Oyuncu henüz IHealable uygulamıyorsa test için bilgi yazar.
        { // else koşulunun gövdesi burada başlar.
            Debug.Log($"{name}: Player bulundu; {healAmount} can iyileştirmesi test edildi, ancak IHealable bileşeni bulunamadı.", this); // İyileştirme çağrısı yerine test bilgisini Console'a yazar.
        } // else koşulunun gövdesi burada biter.

        if (altarRenderer != null && hasOriginalColor) // Sunak görseli mevcutsa kullanılmış görünümünü uygular.
        { // Görsel koşulunun gövdesi burada başlar.
            Color fadedColor = Color.Lerp(originalColor, Color.gray, 0.65f); // Başlangıç rengini griye yaklaştırarak soluk bir renk üretir.
            fadedColor.a = usedAlpha; // Üretilen rengin saydamlığını Inspector ayarına göre düşürür.
            altarRenderer.color = fadedColor; // Soluk rengi sunak görseline uygular.
        } // Görsel koşulunun gövdesi burada biter.

        if (altarTrigger != null) altarTrigger.enabled = false; // Sunak alanını kapatarak tekrar etkileşimi engeller.
    } // UseAltar metodunun gövdesi burada biter.
} // HealingAltar sınıfının gövdesi burada biter.
