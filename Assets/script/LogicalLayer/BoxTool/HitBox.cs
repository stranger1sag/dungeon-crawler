using UnityEngine;

public class HitBox : MonoBehaviour
{
    public float attackDamage;
    public string Tag;
    public Collider2D[] collider2Ds;
    public void Init(float damage, string tag)
    {
        attackDamage = damage;
        Tag = tag;
    }
    void Start()
    {
        foreach (var col in collider2Ds)
        {
            col.isTrigger = true;
            col.enabled = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Tag))
        {
            Debug.Log("Hit " + other.name + " for " + attackDamage + " damage!");
        }
    }

}
