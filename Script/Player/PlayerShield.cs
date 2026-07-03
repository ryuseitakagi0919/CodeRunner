using System;
using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    [SerializeField] int maxCharges = 1;

    public int Charges { get; private set; }
    public int MaxCharges => maxCharges;

    public event Action<int, int> OnShieldChanged; // (current, max)

    void Start()
    {
        OnShieldChanged?.Invoke(Charges, maxCharges);
    }

    public bool AddCharge(int amount = 1)
    {
        if (amount <= 0) return false;

        int before = Charges;
        Charges = Mathf.Clamp(Charges + amount, 0, maxCharges);

        if (Charges != before)
        {
            OnShieldChanged?.Invoke(Charges, maxCharges);
            return true;
        }
        return false;
    }

    /// <summary>シールドがあれば消費してtrue。無ければfalse。</summary>
    public bool ConsumeOne()
    {
        if (Charges <= 0) return false;

        Charges--;
        OnShieldChanged?.Invoke(Charges, maxCharges);
        return true;
    }

    public void Clear()
    {
        Charges = 0;
        OnShieldChanged?.Invoke(Charges, maxCharges);
    }
}
