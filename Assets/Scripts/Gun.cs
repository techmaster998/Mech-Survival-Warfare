using UnityEngine;

[CreateAssetMenu(fileName = "Gun", menuName = "Scriptable Objects/Gun")]
public class Gun : ScriptableObject
{
    [Header("Bullet Object")]
    public GameObject bulletPrefab;
    [Header("How fast the bullet moves")]
    public float bulletSpeed;
    [Header("How often bullets fire")]
    public float rateOfFire;
    [Header("Gun Damage per bullet")]
    public int bulletDamage;
    [Header("Amount of ammunition:")]
    public int leftGunAmmo;
    public int rightGunAmmo;
    public bool penetrate;
    public enum GunType
    {
        Normal,
        Focus,
        Tracking
    }
    [Header("Gun Type")]
    public GunType typeOfGun;
}
