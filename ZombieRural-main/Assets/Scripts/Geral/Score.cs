using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public TMP_Text Kills;
    private int AmountOfKills = 0;


    public void AddKill()
    {
        AmountOfKills++;
        Kills.text = "Zumbis mortos:" + AmountOfKills.ToString();
    }
}
