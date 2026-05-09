using UnityEngine;
public class HurtBox : MonoBehaviour
{
    public float Health;
    public string Tag;
    public Collider2D[] collider2Ds;
    public void Init(float health, string tag)
    {
        Health = health;
        Tag = tag;
    }
    void Start()
    {
      foreach (var col in collider2Ds)
        {
            col.isTrigger = true;
            col.enabled = true;
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Tag))
        {
            Health -= other.GetComponent<HitBox>().attackDamage;
            Debug.Log("Player hit! Remaining health: " + Health);
        }
    }
}
