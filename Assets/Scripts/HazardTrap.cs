using System.Collections.Generic; // Hasar alan her hedefin bekleme süresini ayrı saklamak için Dictionary sağlar.
using UnityEngine; // Unity bileşenlerine, fizik tetikleyicilerine ve zaman değerlerine erişmemizi sağlar.

[RequireComponent(typeof(Collider2D))] // Tuzak nesnesinde bir 2D collider bulunmasını zorunlu kılar.
public class HazardTrap : MonoBehaviour // Temas eden hasar alabilir nesnelere periyodik hasar veren tuzağı tanımlar.
{ // Sınıfın gövdesi burada başlar.
    [SerializeField, Min(1)] private int damageAmount = 1; // Her hasar uygulamasında verilecek hasar miktarını Inspector'dan ayarlar.
    [SerializeField, Min(0.05f)] private float damageInterval = 1f; // Aynı hedefe iki hasar arasında beklenecek saniye miktarını ayarlar.

    private readonly Dictionary<Component, float> nextDamageTime = new Dictionary<Component, float>(); // Her hasar alabilir bileşen için bir sonraki hasarın zamanını tutar.

    private void Awake() // Tuzak hazırlanırken collider'ını tetikleyici olarak ayarlar.
    { // Awake metodunun gövdesi burada başlar.
        GetComponent<Collider2D>().isTrigger = true; // Temasta fiziksel itme yerine trigger olaylarının çalışmasını sağlar.
    } // Awake metodunun gövdesi burada biter.

    private void OnTriggerEnter2D(Collider2D other) // Bir collider tuzağa ilk girdiğinde hasar uygulamayı dener.
    { // OnTriggerEnter2D metodunun gövdesi burada başlar.
        TryApplyDamage(other); // Hedef uygunsa ve bekleme süresi dolmuşsa hasar verir.
    } // OnTriggerEnter2D metodunun gövdesi burada biter.

    private void OnTriggerStay2D(Collider2D other) // Bir collider tuzak üzerinde kaldığı fizik adımlarında çağrılır.
    { // OnTriggerStay2D metodunun gövdesi burada başlar.
        TryApplyDamage(other); // Cooldown dolduğunda hedefe yeniden hasar verebilir.
    } // OnTriggerStay2D metodunun gövdesi burada biter.

    private void TryApplyDamage(Collider2D other) // Hedefin hasar alabilir olup olmadığını ve cooldown durumunu denetler.
    { // TryApplyDamage metodunun gövdesi burada başlar.
        IDamageable damageable = other.GetComponentInParent<IDamageable>(); // Collider nesnesinde veya üst nesnelerinde IDamageable arar.
        if (damageable == null) return; // Hedef hasar alamıyorsa işlem yapmadan çıkar.

        Component damageableComponent = damageable as Component; // Interface'i uygulayan Unity bileşenini cooldown anahtarı olarak alır.
        if (damageableComponent == null) return; // Interface uygulaması bir Unity bileşeni değilse güvenle çıkar.

        if (nextDamageTime.TryGetValue(damageableComponent, out float allowedTime) && Time.time < allowedTime) return; // Bu hedefin beklemesi bitmediyse hasarı erteleyip çıkar.

        damageable.TakeDamage(damageAmount); // Hasar miktarını hedefin kendi hasar metoduna iletir.
        nextDamageTime[damageableComponent] = Time.time + damageInterval; // Aynı hedef için bir sonraki hasar zamanını kaydeder.
    } // TryApplyDamage metodunun gövdesi burada biter.
} // HazardTrap sınıfının gövdesi burada biter.
