using UnityEngine;
using UnityEngine.UI;

public class HudResourceView : MonoBehaviour
{
    public Text energyText;
    public Text bonesText;

    private void Update()
    {
        var sys = DeathEnergySystem.Instance;
        if (!sys) return;

        if (energyText) energyText.text = sys.GetEnergy().ToString();
        if (bonesText)  bonesText.text  = sys.GetBones().ToString();
    }
    
}
