// İyileştirilebilen nesnelerin uygulaması gereken ortak sözleşmeyi tanımlar.
public interface IHealable // Bu arayüzü uygulayan sınıflar can kazanabilir.
{ // Arayüzün gövdesi burada başlar.
    void Heal(int amount); // Belirtilen miktarda iyileşmenin hedefe uygulanmasını ister.
} // IHealable arayüzünün gövdesi burada biter.
