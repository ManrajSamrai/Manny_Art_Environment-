using UnityEngine;

[CreateAssetMenu(fileName = "CoinInfo", menuName = "Scriptable Objects/CoinInfo")]
public class CoinInfo : ScriptableObject
{
    [Tooltip(" How many coins will the player get after picking this up (Unapplicable to gems)")]
    public int value;

    [Tooltip("Time until the coin reappears after being picked up (0 = don't respawn)")]
    public int respawnTime;
}
