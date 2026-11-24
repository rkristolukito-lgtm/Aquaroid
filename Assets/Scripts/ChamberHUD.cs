using UnityEngine;
using TMPro;

public class ChamberHUD : MonoBehaviour
{
    public TextMeshProUGUI chamberDisplayText;

    void Update()
    {
        if (BulletInventory.Instance == null || chamberDisplayText == null) return;

                if (BulletInventory.Instance.isReloading)
        {
            chamberDisplayText.text = "CHAMBER: [ RELOADING... ]";
            return;
        }

        string displayStr = "CHAMBER: \n[ ";
        int currentIndex = BulletInventory.Instance.CurrentShotIndex;

                for (int i = 0; i < BulletInventory.Instance.chamberSlots.Length; i++)
        {
                        string code = "STA";
            switch (BulletInventory.Instance.chamberSlots[i].type)
            {
                case BulletType.Standard: code = "STA"; break;
                case BulletType.Splitter: code = "SPL"; break;
                case BulletType.Shockwave: code = "SHO"; break;
                case BulletType.Explosive: code = "EXP"; break;
            }

                        if (i < currentIndex)
            {
                displayStr += $"<color=#777777>[{code}]</color> ";             }
                        else if (i == currentIndex)
            {
                displayStr += $"<color=#00FF00><b>>{code}<</b></color> ";             }
                        else
            {
                displayStr += $"{code} ";
            }
        }
        
        displayStr += "]";
        chamberDisplayText.text = displayStr;
    }
}