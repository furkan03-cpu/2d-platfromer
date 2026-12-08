// Hasar alabilen nesnelerin uygulaması gereken ortak sözleşmeyi tanımlar.
public interface IDamageable // Bu arayüzü uygulayan sınıflar hasar alabilir.
{ // Arayüzün gövdesi burada başlar.
    void TakeDamage(int amount); // Belirtilen miktarda hasarın hedefe uygulanmasını ister.
} // IDamageable arayüzünün gövdesi burada biter.
