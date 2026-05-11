using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Shoot : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text leftGunAmmoCountText;
    public TMP_Text rightGunAmmoCountText;
    public Image leftGunImage;
    public Image rightGunImage;
    public List<Sprite> gunArt = new List<Sprite>();
    public GameObject leftActive;
    public GameObject rightActive;
    public Sprite laserGun;
    public Sprite sniperGun;
    public List<Image> gunList = new List<Image>();

    public bool start;
    public Transform pointer;
    public Transform leftGunTransform;
    public Transform rightGunTransform;
    public List<Gun> guns = new List<Gun>();
    public int leftGunIndex;
    public int rightGunIndex;

    public InputActionReference fire;
    public InputActionReference altFire;
    public bool wait;
    public bool wait2;

    public InputActionReference scroll;
    public InputActionReference one;
    public InputActionReference two;
    public int currentGun;

    public Focus focus;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ChangeActiveGun();
        ResolveCurrentGunSelection();
        if (guns.Count > 0)
        {
            leftGunImage.enabled = true;
            rightGunImage.enabled = true;
            if (guns.Count == 1)
            {
                leftGunImage.sprite = laserGun;
                rightGunImage.sprite = laserGun;
            }
            ChangeGuns();
            RefreshUIOnNewGunPickup();
            RefreshGunList();
            var leftGun = guns[leftGunIndex];
            var rightGun = guns[rightGunIndex];
            ChangeGunTypes(rightGun, leftGun);
            if (fire.action.ReadValue<float>() > .1f && !wait && start && guns[leftGunIndex].leftGunAmmo > 0 && guns.Count > 0)
            {
                LeftGun(leftGun);
            }
            if (altFire.action.ReadValue<float>() > .1f && !wait2 && start && guns[rightGunIndex].rightGunAmmo > 0 && guns.Count > 0)
            {
                RightGun(rightGun);
            }
            CheckAmmo();
            leftGunAmmoCountText.text = guns[leftGunIndex].leftGunAmmo.ToString();
            rightGunAmmoCountText.text = guns[rightGunIndex].rightGunAmmo.ToString();
        }
    }

    public void ChangeActiveGun()
    {
        float scrollValue = scroll.action.ReadValue<float>();
        if(scrollValue > 0)
        {
            currentGun++;
        }
        if(scrollValue < 0)
        {
            currentGun--;
        }
    }

    public void ChangeGuns()
    {
        // Change left gun
        if(currentGun == 0)
        {
            leftActive.SetActive(true);
            rightActive.SetActive(false);
            if (one.action.ReadValue<float>() == 1)
            {
                leftGunIndex = 0;
            }
            if(guns.Count > 1)
            {
                if (two.action.ReadValue<float>() == 1)
                {
                    leftGunIndex = 1;
                }
            }
        }
        // Change right gun
        if(currentGun == 1)
        {
            leftActive.SetActive(false);
            rightActive.SetActive(true);
            if (one.action.ReadValue<float>() == 1)
            {
                rightGunIndex = 0;
            }
            if(guns.Count > 1)
            {
                if (two.action.ReadValue<float>() == 1)
                {
                    rightGunIndex = 1;
                }
            }
        }
    }

    public void CheckAmmo()
    {
        if(guns[rightGunIndex].rightGunAmmo <= 0)
        {
            guns[rightGunIndex].rightGunAmmo = 0;
        }
        if(guns[leftGunIndex].leftGunAmmo <= 0)
        {
            guns[leftGunIndex].leftGunAmmo = 0;
        }
    }

    public void ResolveCurrentGunSelection()
    {
        if(currentGun > 1)
        {
            currentGun = 0;
        }
        if(currentGun < 0)
        {
            currentGun = 1;
        }
    }

    public void RefreshUIOnNewGunPickup()
    {
        leftGunImage.sprite = gunArt[leftGunIndex];
        rightGunImage.sprite = gunArt[rightGunIndex];
    }

    public void RefreshGunList()
    {
        for (int i = 0; i < guns.Count; i++)
        {
            gunList[i].gameObject.SetActive(true);
            gunList[i].sprite = gunArt[i];
        }
    }

    public void ChangeGunTypes(Gun rightGun, Gun leftGun)
    {
        if (rightGun.typeOfGun == Gun.GunType.Focus)
        {
            focus.active = true;
        }
        else
        {
            focus.active = false;
        }
        if (leftGun.typeOfGun == Gun.GunType.Focus)
        {
            focus.active = true;
        }
        else
        {
            focus.active = false;
        }
    }

    public void LeftGun(Gun leftGun)
    {
        guns[leftGunIndex].leftGunAmmo -= 1;
        GameObject leftBullet = Instantiate(leftGun.bulletPrefab, leftGunTransform);
        leftBullet.GetComponent<Bullet>().speed = leftGun.bulletSpeed;
        leftBullet.GetComponent<Bullet>().penetrate = leftGun.penetrate;
        leftBullet.GetComponent<Bullet>().direction = pointer;
        leftBullet.GetComponent<Bullet>().angle = GetComponent<PlayerLook>().angle;
        leftBullet.GetComponent<Bullet>().damage = leftGun.bulletDamage;
        leftBullet.transform.parent = null;
        StartCoroutine(Wait(leftGun.rateOfFire));
    }
    public void RightGun(Gun rightGun)
    {
        guns[rightGunIndex].rightGunAmmo -= 1;
        GameObject rightBullet = Instantiate(rightGun.bulletPrefab, rightGunTransform);
        rightBullet.GetComponent<Bullet>().speed = rightGun.bulletSpeed;
        rightBullet.GetComponent<Bullet>().penetrate = rightGun.penetrate;
        rightBullet.GetComponent<Bullet>().direction = pointer;
        rightBullet.GetComponent<Bullet>().angle = GetComponent<PlayerLook>().angle;
        rightBullet.GetComponent<Bullet>().damage = rightGun.bulletDamage;
        rightBullet.transform.parent = null;
        StartCoroutine(Wait2(rightGun.rateOfFire));
    }


    public IEnumerator Wait(float rateOfFire)
    {
        wait = true;
        yield return new WaitForSeconds(rateOfFire);
        wait = false;
    }

    public IEnumerator Wait2(float rateOfFire)
    {
        wait2 = true;
        yield return new WaitForSeconds(rateOfFire);
        wait2 = false;
    }
}
